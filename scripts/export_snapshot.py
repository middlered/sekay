from pathlib import Path
import argparse
import zipfile
from raw_export import export
from compact import compact
from async_summary import annotate


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("archive", type=Path)
    parser.add_argument("cache", type=Path)
    parser.add_argument("--previous-cache", type=Path)
    args = parser.parse_args()
    base = args.cache.parent
    base.mkdir(parents=True, exist_ok=True)
    previous = zipfile.ZipFile(args.previous_cache) if args.previous_cache else None
    try:
        raw = export(args.archive, base, previous)
    finally:
        if previous:
            previous.close()
    with zipfile.ZipFile(args.cache, "w", compression=zipfile.ZIP_STORED) as out:
        for path, text in raw.items():
            out.writestr(path, text)
    del raw
    with zipfile.ZipFile(args.cache) as z:
        files = compact(z)
    annotate(files, base, args.archive)
    with zipfile.ZipFile(base / "compact.zip", "w") as out:
        for path, text in files.items():
            out.writestr(path, text)
    print(f"{len(files)} type files", flush=True)


if __name__ == "__main__":
    main()
