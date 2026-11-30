"""Prepare an iOS snapshot for the signed commit workflow."""

import argparse
import os
import re
import shutil
import subprocess
import sys
import zipfile
from pathlib import Path

VERSION = re.compile(r"[0-9]+(?:\.[0-9]+){1,3}")
SCRIPTS = Path(__file__).resolve().parent


def git(repo, *args):
    return subprocess.check_output(["git", "-C", str(repo), *args], text=True).strip()


def versions(repo):
    subjects = git(repo, "log", "--reverse", "--format=%s").splitlines()
    return [
        m[1]
        for subject in subjects
        if (m := re.fullmatch(r"Export Sekai iOS ([0-9.]+)", subject))
    ]


def export_version(version, directory, previous=None):
    directory.mkdir(parents=True, exist_ok=True)
    archive = directory / "analysis.zip"
    subprocess.run(
        [
            "gh",
            "release",
            "download",
            f"v{version}_ios",
            "--repo",
            os.environ["GITHUB_REPOSITORY"],
            "--pattern",
            "il2cpp_analysis.zip",
            "--output",
            str(archive),
            "--clobber",
        ],
        check=True,
    )
    cache = directory / "raw.zip"
    command = [
        sys.executable,
        str(SCRIPTS / "export_snapshot.py"),
        str(archive),
        str(cache),
    ]
    if previous:
        command.extend(["--previous-cache", str(previous)])
    subprocess.run(command, check=True)
    return cache


def publish(repo, version, cache):
    history = versions(repo)
    if version in history:
        print(f"Snapshot {version} already exists.")
        return
    if not history:
        raise ValueError("The diff branch is missing its baseline.")
    previous = history[-1]
    if tuple(map(int, version.split("."))) <= tuple(map(int, previous.split("."))):
        raise ValueError(f"{version} precedes the current baseline {previous}.")
    # On a cold runner reconstruct the chain so inherited block labels match Git.
    previous_raw = cache / "previous.zip"
    if not previous_raw.exists():
        for past in history:
            output = cache / "rebuild"
            raw = export_version(
                past, output, previous_raw if previous_raw.exists() else None
            )
            raw.replace(previous_raw)
            shutil.rmtree(output)
    output = cache / "current"
    raw = export_version(version, output, previous_raw)
    git(repo, "rm", "-r", "--quiet", "--ignore-unmatch", "--", "Sekai", "Assemblies")
    with zipfile.ZipFile(output / "compact.zip") as snapshot:
        snapshot.extractall(repo)
    raw.replace(previous_raw)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("version")
    parser.add_argument("--repo", required=True, type=Path)
    parser.add_argument("--cache", required=True, type=Path)
    args = parser.parse_args()
    if not VERSION.fullmatch(args.version):
        parser.error("Expected a numeric iOS release version.")
    publish(args.repo.resolve(), args.version, args.cache.resolve())


if __name__ == "__main__":
    main()
