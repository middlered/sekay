import json
import collections
import struct
import zipfile
from pathlib import Path
from urllib.parse import quote
from macho import function_ranges


def is_async_infrastructure(name):
    owner, _, method = name.partition("$$")
    return (
        (
            "MethodBuilder" in owner
            or "Awaiter" in owner
            or "AsyncUniTaskMethodBuilder" in owner
        )
        and method.split("<")[0]
        in {
            "SetResult",
            "SetException",
            "AwaitUnsafeOnCompleted",
            "AwaitOnCompleted",
            "get_IsCompleted",
            "GetResult",
            "Start",
            "SetStateMachine",
            "Create",
            "get_Task",
        }
    ) or (method == "GetAwaiter" and ("UniTask" in owner or "Task" in owner))


def summarize_move_next(code, start, targets):
    cuts = {0, len(code)}
    conditional_branches = 0
    calls = collections.Counter()
    for i, (instruction,) in enumerate(struct.iter_unpack("<I", code)):
        offset_in_method = i * 4
        if instruction >> 26 == 37:
            displacement = instruction & 0x3FFFFFF
            target = (
                start
                + offset_in_method
                + 4
                * (
                    displacement - (1 << 26)
                    if displacement & (1 << 25)
                    else displacement
                )
            )
            name = targets.get(target)
            if name and not is_async_infrastructure(name):
                calls[name] += 1
            continue
        bits = 0
        if instruction >> 26 == 5:
            bits = 26
            v = instruction
        elif (instruction & 0xFF000010) == 0x54000000 or (
            instruction & 0x7E000000
        ) == 0x34000000:
            bits = 19
            v = instruction >> 5
        elif (instruction & 0x7E000000) == 0x36000000:
            bits = 14
            v = instruction >> 5
        elif instruction & 0xFFFFFC1F not in (0xD61F0000, 0xD65F0000):
            continue
        cuts.add(offset_in_method + 4)
        if bits:
            conditional_branches += bits != 26
            disp = v & ((1 << bits) - 1)
            target = offset_in_method + 4 * (
                disp - (1 << bits) if disp & (1 << (bits - 1)) else disp
            )
            if 0 <= target < len(code):
                cuts.add(target)
    return [len(code), len(cuts) - 1, conditional_branches], calls


def annotate(files, base, archive_path):
    attributes = json.loads((base / "async.json").read_bytes())
    definitions = {
        displacement["rva"]: displacement
        for displacement in json.loads((base / "wide.json").read_bytes())
        if displacement["rva"]
    }
    with zipfile.ZipFile(archive_path) as archive:
        rows = json.loads(archive.read("dump/script.json"))["ScriptMethod"]
    targets = {r["Address"]: r["Name"] for r in rows}
    address_by_name = {r["Name"]: r["Address"] for r in rows}
    binary = (base / "UnityFramework").read_bytes()
    offset, ends = function_ranges(binary)
    updates = collections.defaultdict(dict)
    stats = collections.Counter()
    for attr in attributes:
        if "state" not in attr:
            continue
        stats["attributes"] += 1
        owner = attr["owner"].replace("/", ".")
        if ".<" in owner or attr["name"].startswith("<"):
            stats["generated parent"] += 1
            continue
        definition = definitions.get(attr["rva"])
        name = attr["state"].replace("/", ".") + "$$MoveNext"
        address = address_by_name.get(name)
        if not definition or not address or address not in ends:
            stats["missing definition or native entry"] += 1
            continue
        signature = definition["signature"]
        namespace = definition["ns"]
        dll = definition["dll"]
        path = Path(
            *namespace.split("."),
            quote(owner[len(namespace) + 1 :], safe="_-.") + ".cs",
        )
        if dll != "Assembly-CSharp":
            path = Path("Assemblies", dll) / path
        key = "    " + signature + "\n    {\n"
        metrics, calls = summarize_move_next(
            binary[offset + address : offset + ends[address]], address, targets
        )
        lines = [
            f"        // Async MoveNext: {metrics[0]} bytes, {metrics[1]} blocks, {metrics[2]} conditional branches."
        ]
        lines += [
            f"        // Async call: {n.replace('$$','.')} x{v}"
            for n, v in sorted(calls.items())
        ]
        updates[path][key] = lines
    for path, methods in updates.items():
        p = path.as_posix()
        if p not in files:
            stats["missing file"] += len(methods)
            continue
        text = files[p]
        for key, lines in methods.items():
            if text.count(key) != 1:
                stats["ambiguous or missing header"] += 1
                continue
            text = text.replace(key, key + "\n".join(lines) + "\n")
            stats["annotated"] += 1
        files[p] = text
    print(dict(stats), flush=True)
