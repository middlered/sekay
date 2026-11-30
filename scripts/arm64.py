"""Decode method bodies into a C#-style control-flow summary."""

import collections
from capstone import Cs, CS_ARCH_ARM64, CS_MODE_LITTLE_ENDIAN

PREFIX = "Sekai"

DECODER = Cs(CS_ARCH_ARM64, CS_MODE_LITTLE_ENDIAN)
DECODER.skipdata = True


def call(name):
    if not name:
        return "UnresolvedCall();"
    owner, method = name.split("$$", 1)
    owner = owner.removeprefix("Sekai.")
    if method.startswith("get_") and method != "get_Item":
        return "_ = " + owner + "." + method[4:] + ";"
    if method == ".ctor":
        return f"CallConstructor<{owner}>(/* … */);"
    return f"{owner}.{method}(/* … */);"


def describe(code, start, names, void):
    instructions = list(DECODER.disasm_lite(code, start))
    end = start + len(code)
    if len(instructions) * 4 != len(code):
        raise ValueError(f"Incomplete decode at {start:#x}")
    cuts = {start, end}
    for address, _, m, operands in instructions:
        if m.startswith("b.") or m in ("cbz", "cbnz", "tbz", "tbnz", "b", "ret", "br"):
            cuts.add(address + 4)
            if m not in ("br", "ret"):
                dest = int(operands.split(",")[-1].strip().lstrip("#"), 0)
                if start <= dest < end:
                    cuts.add(dest)
    ordered = sorted(cuts)
    labels = {a: f"B{i}" for i, a in enumerate(ordered[:-1])}
    blocks = []
    for left, right in zip(ordered, ordered[1:]):
        body = []
        for _, _, m, operands in instructions[
            (left - start) // 4 : (right - start) // 4
        ]:
            if m == "bl":
                body.append(call(names.get(int(operands.lstrip("#"), 0))))
            elif m == ".byte":
                body.append("// undecoded " + operands)
            elif m == "blr":
                body.append(f"CallIndirect({operands});")
            elif m == "ret":
                body.append("return;" if void else "return Result();")
            elif m == "br":
                body.append(f"TailJumpIndirect({operands});")
            elif m in ("cmp", "cmn", "tst", "fcmp", "ccmp", "ccmn"):
                body.append(f"// {m} {operands}")
            elif m.startswith("b.") or m in ("b", "cbz", "cbnz", "tbz", "tbnz"):
                dest = int(operands.split(",")[-1].strip().lstrip("#"), 0)
                jump = (
                    "goto " + labels[dest] + ";"
                    if dest in labels
                    else "TailCall("
                    + names.get(dest, "Unresolved").replace("$$", ".")
                    + ");"
                )
                reg = operands.split(",")[0]
                if m == "b":
                    body.append(jump)
                    continue
                if m in ("tbz", "tbnz"):
                    bit = int(operands.split(",")[1].strip().lstrip("#"), 0)
                    cond = f"({reg} & (1UL << {bit}))"
                else:
                    cond = reg
                if m.startswith("b."):
                    cond = f"ArmCondition.{m[2:].upper()}"
                else:
                    cond += " == 0" if m in ("cbz", "tbz") else " != 0"
                body.append(f"if ({cond}) {jump}")
        blocks.append((labels[left], right - left, body))
    return blocks
