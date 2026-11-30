"""Generate the versioned report and its root-level copy."""

import argparse
from pathlib import Path
from markdown_report import render
from method_diff import compare
from snapshot_reader import read_snapshot


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("old_version")
    parser.add_argument("new_version")
    parser.add_argument("--repo", type=Path, default=Path.cwd())
    args = parser.parse_args()
    repo = args.repo.resolve()
    old = read_snapshot(repo, args.old_version)
    new = read_snapshot(repo, args.new_version)
    report = render(old, new, compare(old, new)).encode("utf8")
    path = repo / "diff_sum" / f"{new.version}.md"
    path.parent.mkdir(exist_ok=True)
    path.write_bytes(report)
    (repo / "lastest.md").write_bytes(report)
    print(f"Wrote {path}")


if __name__ == "__main__":
    main()
