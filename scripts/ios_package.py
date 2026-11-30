"""Build the iOS IPA in CI or export a local ipatool session for GitHub Secrets."""

import argparse
import base64
import getpass
import json
import os
import plistlib
import re
import subprocess
import sys
import tempfile
import zipfile
from pathlib import Path

FILES = ("account", "cookies", "anisette-v4", "kbsync-v1")


def export_session():
    if sys.stdout.isatty():
        sys.exit("Pipe the exported session into gh secret set IPATOOL_SESSION")
    directory = Path.home() / ".ipatool"
    files = {
        name: base64.b64encode((directory / name).read_bytes()).decode()
        for name in FILES
        if (directory / name).is_file()
    }
    if "account" not in files:
        sys.exit("Log in using ipatool's Linux file keyring first")
    password = getpass.getpass("Existing ipatool keyring passphrase: ")
    if not password:
        sys.exit("Provide the keyring passphrase and pipe stdout into gh secret set")
    print(json.dumps({"files": files, "passphrase": password}))


def restore_session(directory):
    bundle = json.loads(os.environ["IPATOOL_SESSION"])
    directory.mkdir(mode=0o700)
    if "account" not in bundle["files"] or not bundle["passphrase"]:
        sys.exit("Incomplete IPATOOL_SESSION")
    for name, value in bundle["files"].items():
        if name not in FILES:
            sys.exit("Unexpected ipatool session file")
        (directory / name).write_bytes(base64.b64decode(value, validate=True))
    return bundle["passphrase"]


def download_ipa(encrypted, password, environment):
    # CalledProcessError would include the keyring passphrase from the command line.
    status = subprocess.run(
        [
            "ipatool",
            "--non-interactive",
            "--keychain-passphrase",
            password,
            "download",
            "--app-id",
            "1489932710",
            "--output",
            str(encrypted),
        ],
        env=environment,
        check=False,
    ).returncode
    if status:
        raise SystemExit(f"ipatool download failed (exit {status})")


def read_app_info(encrypted, expected_version):
    with zipfile.ZipFile(encrypted) as ipa:
        (member,) = [
            name
            for name in ipa.namelist()
            if re.fullmatch(r"Payload/[^/]+\.app/Info\.plist", name)
        ]
        info = plistlib.loads(ipa.read(member))
    version = info["CFBundleShortVersionString"]
    if info["CFBundleIdentifier"] != "com.sega.pjsekai" or version != expected_version:
        raise ValueError(
            "Downloaded bundle ID or version differs from the requested App Store item"
        )
    return info


def decrypt_ipa(encrypted, model, result, report_path):
    subprocess.run(
        [
            "unfairplay",
            "decrypt",
            "--input",
            str(encrypted),
            "--model",
            str(model),
            "--output",
            str(result),
            "--report",
            str(report_path),
            "--strip-account-data",
        ],
        stdout=subprocess.DEVNULL,
        check=True,
    )


def verify_report(report_path):
    report = json.loads(report_path.read_text())
    unity_images = [
        i
        for i in report["images"]
        if i["member"].endswith("/UnityFramework.framework/UnityFramework")
    ]
    if not (
        report["complete"]
        and report["plaintext_verified"]
        and report["account_data"]["stripped"]
        and unity_images
    ):
        raise ValueError(
            "Incomplete plaintext, UnityFramework or account stripping verification"
        )
    for image in unity_images:
        tables = image["pre_encryption_code_directories"]
        if (
            (image["cryptid_before"], image["cryptid_after"]) != (1, 0)
            or not tables
            or not all(
                table["matched_slots"] == table["slot_count"] > 0 for table in tables
            )
        ):
            raise ValueError(
                "UnityFramework page hashes or encryption flags failed verification"
            )


def build_package():
    os.umask(0o077)
    version = os.environ["EXPECTED_VERSION"]
    with tempfile.TemporaryDirectory(dir=os.environ["RUNNER_TEMP"]) as temp:
        private = Path(temp)
        password = restore_session(private / ".ipatool")
        model = private / "model.bin"
        model.write_bytes(
            base64.b64decode(
                os.environ.pop("FAIRPLAY_MODEL_B64").strip(), validate=True
            )
        )
        del os.environ["IPATOOL_SESSION"]

        # Keep the restored keyring and any refreshed cookies inside this run.
        encrypted = private / "download.ipa"
        download_ipa(encrypted, password, {**os.environ, "HOME": temp})
        info = read_app_info(encrypted, version)
        output_dir = Path("package")
        output_dir.mkdir(exist_ok=True)
        # Stage on the output filesystem so only a verified IPA becomes visible.
        with tempfile.TemporaryDirectory(dir=output_dir) as staging:
            result = Path(staging) / f"{version}.ipa"
            report = private / "report.json"
            decrypt_ipa(encrypted, model, result, report)
            verify_report(report)
            result.replace(output_dir / result.name)
    print(
        f"Verified {version} (build {info['CFBundleVersion']}) with account stripping enabled"
    )


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument(
        "--export-session",
        action="store_true",
        help="write the local ipatool session to stdout for gh secret set",
    )
    if parser.parse_args().export_session:
        export_session()
    else:
        build_package()
