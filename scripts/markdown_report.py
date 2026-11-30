"""Render GitHub Markdown with links to the corresponding snapshot lines."""

from collections import defaultdict
from difflib import SequenceMatcher
from html import escape
import os
import re
from urllib.parse import quote

from method_diff import Changes
from snapshot_reader import Snapshot


def source_url(snapshot, path):
    repository = os.environ.get("GITHUB_REPOSITORY")
    server = os.environ.get("GITHUB_SERVER_URL", "https://github.com")
    base = f"{server}/{repository}/blob" if repository else "/.."
    return f"{base}/{snapshot.revision}/{quote(path, safe='/')}"


def method_url(snapshot, path, signature):
    line = snapshot.types[path].methods[signature].line
    return f"{source_url(snapshot, path)}#L{line}"


def highlight(old, new):
    tokens = [re.findall(r"\w+|\s+|[^\w\s]", text) for text in (old, new)]
    sides = [[], []]
    for operation, i, j, k, l in SequenceMatcher(
        None, *tokens, autojunk=False
    ).get_opcodes():
        for side, span in enumerate((slice(i, j), slice(k, l))):
            fragment = escape("".join(tokens[side][span]))
            if fragment and operation != "equal":
                fragment = f"<mark>{fragment}</mark>"
            sides[side].append(fragment)
    return ["<code>" + "".join(fragments) + "</code>" for fragments in sides]


def method_list(title, snapshot, entries):
    lines = ["", "## " + title, ""]
    by_type = defaultdict(list)
    for path, signature in entries:
        by_type[path].append(signature)
    for path, signatures in sorted(by_type.items()):
        owner = snapshot.types[path].name
        lines.extend(
            ["<details>", f"<summary>{owner} · {len(signatures)}</summary>", ""]
        )
        for sig in signatures:
            lines.append(f"- [`{sig}`]({method_url(snapshot,path,sig)})")
        lines.extend(["", "</details>", ""])
    return lines


def render(old: Snapshot, new: Snapshot, changes: Changes) -> str:
    def type_link(path):
        if path in new.types:
            return f"[{new.types[path].name}]({source_url(new, path)})"
        return f"`{old.types[path].name}`"

    added_types = new.types.keys() - old.types.keys()
    removed_types = old.types.keys() - new.types.keys()
    lines = [
        f"# Sekai iOS {old.version} → {new.version}",
        "",
        "| Scope | Added | Removed |",
        "|---|---:|---:|",
        f"| Namespaces | {len(new.namespaces-old.namespaces)} | {len(old.namespaces-new.namespaces)} |",
        f"| Types | {len(added_types)} | {len(removed_types)} |",
        f"| Methods | {len(changes.added)} | {len(changes.removed)} |",
        "",
    ]
    for title, items in [
        ("Added namespaces", sorted(new.namespaces - old.namespaces)),
        ("Removed namespaces", sorted(old.namespaces - new.namespaces)),
        ("Added types", [type_link(p) for p in sorted(added_types)]),
        ("Removed types", [type_link(p) for p in sorted(removed_types)]),
    ]:
        lines.extend(
            ["## " + title, "", *(["- " + item for item in items] or ["None."]), ""]
        )
    lines.extend(
        [f"## Method signature changes ({len(changes.signatures)} candidates)", ""]
    )
    for path, before, after in changes.signatures:
        old_code, new_code = highlight(before, after)
        lines.extend(
            [
                type_link(path),
                "",
                f"[{old.version}]({method_url(old,path,before)}) {old_code}<br>",
                f"[{new.version}]({method_url(new,path,after)}) {new_code}",
                "",
            ]
        )
    lines.append("")
    lines.extend(method_list("Added methods", new, changes.added))
    lines.extend(method_list("Removed methods", old, changes.removed))
    lines.extend(
        [
            f"## Methods with over 20% body-summary change ({len(changes.bodies)})",
            "",
            "| Type | Method | Unmatched / total lines | Change |",
            "|---|---|---:|---:|",
        ]
    )
    for unmatched, total, path, sig in changes.bodies:
        lines.append(
            f"| {type_link(path)} | [`{sig}`]({method_url(new,path,sig)}) | {unmatched}/{total} | {100*unmatched/total:.2f}% |"
        )
    return "\n".join(lines) + "\n"
