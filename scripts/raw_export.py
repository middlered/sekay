"""Export C#-style ARM64 summaries and carry forward matching block labels."""

import collections
import hashlib
import json
import re
import subprocess
import tempfile
import zipfile
from pathlib import Path
from urllib.parse import quote

from arm64 import describe
from macho import function_ranges
from block_matching import previous_methods, stabilize

PREFIX = "Sekai"


def generic_key(text):
    # Preserve compiler-generated names such as <MoveNext>d__0.
    result = []
    i = 0
    while i < len(text):
        if text[i] == "<" and i and (text[i - 1].isalnum() or text[i - 1] == "_"):
            depth, arity = 1, 1
            j = i + 1
            while j < len(text) and depth:
                c = text[j]
                if c == "," and depth == 1:
                    arity += 1
                depth += (c == "<") - (c == ">")
                j += 1
            if depth == 0:
                result.append(chr(96) + str(arity))
                i = j
                continue
        result.append(text[i])
        i += 1
    return "".join(result)


def read_analysis_archive(archive_path, work):
    with zipfile.ZipFile(archive_path) as archive:
        binary = archive.read("UnityFramework")
        records = json.loads(archive.read("dump/script.json"))["ScriptMethod"]
        with tempfile.TemporaryDirectory() as temporary:
            directory = Path(temporary)
            for member in archive.namelist():
                path = Path(member)
                if path.parent.as_posix() == "dump/DummyDll" and path.suffix == ".dll":
                    (directory / path.name).write_bytes(archive.read(member))
            metadata = work / "wide.json"
            subprocess.run(
                [
                    "dotnet",
                    "run",
                    "--project",
                    str(Path(__file__).parent / "AsyncReader"),
                    "--",
                    str(directory),
                    str(work / "async.json"),
                ],
                check=True,
            )
            project = Path(__file__).resolve().parent / "MetadataReader"
            subprocess.run(
                [
                    "dotnet",
                    "run",
                    "--project",
                    str(project),
                    "--",
                    str(directory),
                    str(metadata),
                ],
                check=True,
            )
            definitions = json.loads(metadata.read_text(encoding="utf8"))
    (work / "UnityFramework").write_bytes(binary)
    return binary, records, definitions


def export(archive_path, work, previous_zip):
    raw = {}
    binary, records, definitions = read_analysis_archive(archive_path, work)
    by_address = {int(d["rva"], 16): d for d in definitions if d["rva"]}
    owners = collections.defaultdict(list)
    plain_owners = collections.defaultdict(list)
    for d in definitions:
        owners[d["owner"]].append(d)
        plain_owners[re.sub(r"`\d+", "", d["owner"])].append(d)
    names = {r["Address"]: r["Name"] for r in records}
    offset, ends = function_ranges(binary)
    groups = collections.defaultdict(list)
    fallback = 0
    for row in records:
        owner, _, method = row["Name"].partition("$$")
        if not owner.startswith(PREFIX):
            continue
        definition = by_address.get(row["Address"])
        candidates = (
            owners.get(owner, [])
            or owners.get(generic_key(owner), [])
            or plain_owners.get(re.sub(r"`\d+", "", generic_key(owner)), [])
        )
        if definition:
            ns, dll = definition["ns"], definition["dll"]
            signature = definition["signature"]
        elif candidates:
            ns, dll = candidates[0]["ns"], candidates[0]["dll"]
            base = generic_key(method).split(chr(96))[0]
            matches = [d for d in candidates if d["name"] == base]
            if len(matches) == 1:
                signature = matches[0]["signature"]
            else:
                signature = (
                    row["Signature"].rstrip().removesuffix(";") + " // Native signature"
                )
                fallback += 1
        else:
            # ScriptMethod can contain a class starting with Sekai in the global namespace.
            if not owner.startswith("Sekai."):
                continue
            raise ValueError(f"No metadata owner for {owner}")
        groups[dll, ns, owner].append((method, signature, row["Address"]))
    print("Native signature fallbacks:", fallback, flush=True)
    native = {
        r["Address"]: re.sub(r"MethodInfo_[0-9A-Fa-f]+", "MethodInfo", r["Signature"])
        for r in records
    }
    for (dll, ns, owner), methods in sorted(groups.items()):
        duplicates = collections.Counter((m, s) for m, s, _ in methods)
        methods = [
            (m, s if duplicates[m, s] == 1 else s + " // " + native[a], a)
            for m, s, a in methods
        ]
        if not owner.startswith(ns + "."):
            raise ValueError(f"Unexpected namespace: {ns}, {owner}")
        relative = owner[len(ns) + 1 :]
        component = quote(relative, safe="_-.")
        if len(component) > 120:
            component = (
                component[:90]
                + "-"
                + hashlib.sha256(relative.encode()).hexdigest()[:16]
            )
        path = Path(dll, *ns.split("."), component + ".cs")
        repeat_counts = collections.Counter((m, s) for m, s, _ in methods)
        seen = collections.Counter()
        disambiguated = []
        for m, s, a in sorted(methods):
            seen[m, s] += 1
            if repeat_counts[m, s] > 1:
                s += f" // native entry {seen[m,s]}"
            disambiguated.append((m, s, a))
        methods = disambiguated
        member = "snapshot/" + path.as_posix()
        previous = previous_methods(
            previous_zip.read(member).decode()
            if previous_zip and member in previous_zip.NameToInfo
            else None
        )
        current = {(name, sig) for name, sig, _ in methods}
        if len(current) != len(methods):
            raise ValueError(f"Duplicate declaration: {owner}")
        gone = collections.defaultdict(list)
        for key in previous.keys() - current:
            gone[key[0]].append(previous[key])
        added = collections.Counter(key[0] for key in current - previous.keys())
        # The qualification may include enclosing types. Keep them in the path.
        lines = ["// " + owner, "namespace " + ns + ";", "", "class " + relative, "{"]
        for name, sig, addr in sorted(methods):
            blocks = describe(
                binary[offset + addr : offset + ends[addr]],
                addr,
                names,
                " void " in " " + sig + " ",
            )
            old = previous.get((name, sig))
            if old is None and len(gone[name]) == added[name] == 1:
                old = gone[name][0]
            lines.extend(["    // Method: " + name, "    " + sig, "    {"])
            for label, size, body in stabilize(old, blocks):
                lines.append(f"    {label}: // {size} bytes")
                lines.extend("        " + line for line in body)
            lines.extend(["    }", ""])
        lines.append("}")
        assert member not in raw
        raw[member] = "\n".join(lines) + "\n"
    return raw
