from urllib.parse import quote
import re, collections


def render_body(body):
    out = []
    targets = set(re.findall(r"\bgoto (B\d+);", "\n".join(body)))
    seen = set()
    for line in body:
        m = re.fullmatch(r"    (B\d+): // \d+ bytes", line)
        if m:
            if m[1] in targets:
                out += ["", f"    {m[1]}:"]
                seen.add(m[1])
        else:
            out.append(line)
    assert seen == targets
    return out


def compact(archive):
    sources = {}
    types = {}
    parts = collections.defaultdict(list)
    metrics = collections.defaultdict(
        lambda: collections.defaultdict(collections.Counter)
    )
    files = {}
    for path in archive.namelist():
        if not path.endswith(".cs"):
            continue
        _, assembly, relative = path.split("/", 2)
        header, *chunks = archive.read(path).decode().split("    // Method: ")
        owner = header.splitlines()[0][3:]
        generated = re.search(r"\.(?=<)", owner)
        parent = owner[: generated.start()] if generated else owner
        key = (assembly, parent)
        sources[key] = path
        if not generated:
            types[key] = (
                (
                    relative
                    if assembly == "Assembly-CSharp"
                    else "Assemblies/" + assembly + "/" + relative
                ),
                header,
            )
        for chunk in chunks:
            name, sig, _, *rest = chunk.splitlines()
            body = rest[: rest.index("    }")]
            if generated or name.startswith("<"):
                found = re.match(r"<([^<>]+)>", name) or re.search(
                    r"\.<([^<>]+)>d__", owner
                )
                origin = found[1] if found else None
                if not origin and name in (".cctor", ".ctor"):
                    continue
                totals = metrics[key][origin]
                totals["methods"] += 1
                totals["bytes"] += sum(
                    int(m[1])
                    for line in body
                    if (m := re.fullmatch(r"    B\d+: // (\d+) bytes", line))
                )
                continue
            parts[key].append((name, sig, body))
    for key in metrics.keys() - types.keys():
        assembly, owner = key
        example = sources[key]
        ns = archive.read(example).decode().splitlines()[1]
        namespace = ns[10:-1]
        relative = (
            namespace.replace(".", "/")
            + "/"
            + quote(owner.removeprefix(namespace + "."), safe="_.-")
            + ".cs"
        )
        types[key] = (
            (
                relative
                if assembly == "Assembly-CSharp"
                else "Assemblies/" + assembly + "/" + relative
            ),
            "// "
            + owner
            + "\n"
            + ns
            + "\n\nclass "
            + owner.removeprefix(namespace + ".")
            + "\n{",
        )
    for key, (path, header) in types.items():
        out = [header.rstrip()]
        counts = collections.Counter(n for n, _, _ in parts[key])
        for name, sig, body in parts[key]:
            out.extend([sig, "    {"])
            totals = metrics[key].get(name)
            if totals and counts[name] == 1:
                out.append(
                    f"        // Generated implementations: {totals['methods']}, {totals['bytes']} bytes total."
                )
            out.extend(render_body(body))
            out += ["    }", ""]
        unmatched = sum(c["methods"] for n, c in metrics[key].items() if counts[n] != 1)
        if unmatched:
            out.append(
                f"    // Generated implementations without a unique parent method: {unmatched}."
            )
        out += ["}"]
        text = "\n".join(out).replace("    {\n\n", "    {\n") + "\n"
        assert path not in files
        for comment in re.findall(r"//[^\n]*|/\*.*?\*/", text):
            if re.search(r"[\u3400-\u9fff]", comment):
                raise ValueError((path, comment))
        files[path] = text
    return files
