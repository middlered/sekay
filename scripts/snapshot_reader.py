"""Read the method declarations and summaries stored in a version commit."""

import io
import re
import subprocess
import zipfile
from dataclasses import dataclass
from pathlib import Path

METHOD = re.compile(r"^    (\S[^\n]*)\n    \{\n(.*?)^    \}", re.MULTILINE | re.DOTALL)
LABEL = re.compile(r"^    (B\d+):", re.MULTILINE)
LABEL_REFERENCE = re.compile(r"(?<=goto )B\d+(?=;)|(?<=    )B\d+(?=:)")
GENERATED_NUMBER = re.compile(r"((?:<>c__DisplayClass|>d__))\d+")


@dataclass
class Method:
    line: int
    body: tuple[str, ...]


@dataclass
class TypeSnapshot:
    name: str
    methods: dict[str, Method]


@dataclass
class Snapshot:
    version: str
    revision: str
    namespaces: set[str]
    types: dict[str, TypeSnapshot]


def normalize_signature(declaration: str) -> str:
    if declaration.startswith("// Native signature: "):
        declaration = (
            declaration.removeprefix("// Native signature: ") + " // Native signature"
        )
    if "// Native signature" in declaration:
        declaration = re.sub(
            r"\bMethodInfo_[0-9a-fA-F]+(?=\s*\*\s*method\b)", "MethodInfo", declaration
        )
    return declaration


def parse_methods(source: str, path: str) -> dict[str, Method]:
    methods = {}
    previous_offset, line = 0, 1
    for match in METHOD.finditer(source):
        signature = normalize_signature(match[1])
        line += source.count("\n", previous_offset, match.start())
        previous_offset = match.start()
        labels = {
            label: f"L{index}" for index, label in enumerate(LABEL.findall(match[2]))
        }
        body = LABEL_REFERENCE.sub(lambda ref: labels[ref[0]], match[2])
        body = GENERATED_NUMBER.sub(r"\1N", body)
        if signature in methods:
            raise ValueError(f"Duplicate declaration in {path}: {signature}")
        methods[signature] = Method(
            line, tuple(row.strip() for row in body.splitlines() if row.strip())
        )
    if len(methods) != source.count("\n    {\n"):
        raise ValueError(f"Incomplete method list in {path}")
    return methods


def read_snapshot(repository: Path, version: str) -> Snapshot:
    git = ["git", "-C", str(repository)]
    history = subprocess.check_output(
        [*git, "log", "HEAD", "--format=%H %s"], text=True
    )
    revisions = [
        line.split(" ", 1)[0]
        for line in history.splitlines()
        if line.partition(" ")[2] == f"Export Sekai iOS {version}"
    ]
    if len(revisions) != 1:
        raise ValueError(
            f"Expected one snapshot commit for {version}, found {len(revisions)}"
        )
    revision = revisions[0]
    data = subprocess.check_output([*git, "archive", "--format=zip", "-0", revision])
    namespaces = set()
    types = {}
    with zipfile.ZipFile(io.BytesIO(data)) as archive:
        for path in archive.namelist():
            if not path.endswith(".cs") or path.startswith("scripts/"):
                continue
            source = archive.read(path).decode().replace("\r\n", "\n")
            owner, namespace, _ = source.split("\n", 2)
            namespaces.add(namespace.removeprefix("namespace ").removesuffix(";"))
            types[path] = TypeSnapshot(
                owner.removeprefix("// "), parse_methods(source, path)
            )
    return Snapshot(version, revision, namespaces, types)

