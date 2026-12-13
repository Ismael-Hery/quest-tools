"""Check aapt2 badging from stdin and inspect the local Unity APK offline."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
import sys
from zipfile import ZipFile


def check_identity(badging, app, apps):
    package = re.search(r"^package: name='([^']+)'", badging, re.M)
    label = re.search(r"^application-label:'(.*)'$", badging, re.M)
    if not package or not label or label[1].strip().casefold() in ("", "unity"):
        raise ValueError("Missing package or generic Android label. Check productName and the build profile.")
    if not app:
        app = next((name for name, spec in apps.items() if spec[0] == package[1]), None)
    if not app:
        raise ValueError(f"Unregistered package {package[1]}. Add the intended scene and identity to apps.")
    expected_id, title, touch = apps[app]
    if (package[1], label[1]) != (expected_id, title):
        raise ValueError(f"{app} requires {expected_id} / {title}, got {package[1]} / {label[1]}")
    for localized in re.findall(r"^application-label-fr(?:-[^:]+)?:'(.*)'$", badging, re.M):
        if localized != title:
            raise ValueError(f"Unexpected French launcher label {localized!r}, expected {title!r}")
    activity = re.findall(r"^launchable-activity: name='([^']+)' +label='(.*)' +icon=", badging, re.M)
    if len(activity) != 1 or activity[0][0] != "com.unity3d.player.UnityPlayerGameActivity":
        raise ValueError(f"Expected a single launchable Unity GameActivity, got {activity}")
    if activity[0][1] not in ("", title):
        raise ValueError(f"Activity overrides the launcher label with {activity[0][1]!r}")
    return touch


def check_touch(apk):
    # Unity 6000.7 / OpenXR 1.19 serializes the name, enabled flag and UI name
    # consecutively. Match both length-prefixed strings to exclude Detached and Proximity.
    path = "assets/bin/Data/globalgamemanagers.assets"
    parts = {}
    for name in apk.namelist():
        match = re.fullmatch(re.escape(path) + r"\.split(\d+)", name)
        if match:
            parts[int(match[1])] = name
    if path in apk.namelist():
        data = apk.read(path)
    elif parts and sorted(parts) == list(range(len(parts))):
        data = b"".join(apk.read(parts[i]) for i in range(len(parts)))
    else:
        raise ValueError("Missing or incomplete Unity globalgamemanagers.assets. Check APK packing.")
    name = b"OculusTouchControllerProfile Android"
    ui = b"Oculus Touch Controller Profile"
    prefix = struct.pack("<I", len(name)) + name
    suffix = struct.pack("<I", len(ui)) + ui
    flags = re.findall(re.escape(prefix) + rb"([\x00\x01]\x00\x00\x00)" + re.escape(suffix), data)
    if flags == [bytes(4)]:
        raise ValueError("Android Oculus Touch Controller Profile is disabled. Proximity alone is insufficient.")
    if flags != [struct.pack("<I", 1)]:
        raise ValueError("Cannot verify Android Oculus Touch Controller Profile. Check Unity/OpenXR serialization.")


def check_digest(path, installed):
    with path.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    print(f"{digest}  {path}")
    if installed is not None:
        if installed.lower() != digest:
            raise ValueError("Installed base.apk SHA-256 does not match the local APK.")
        print("Installed base.apk SHA-256 matches.")


def run(apps):
    try:
        main(apps)
    except ValueError as error:
        sys.exit(str(error))


def main(apps):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("apk", type=Path)
    parser.add_argument("--app", choices=apps, help="expected app, otherwise inferred from the package")
    parser.add_argument("--installed-sha256", help="digest of base.apk read back from the headset")
    args = parser.parse_args()
    if check_identity(sys.stdin.read(), args.app, apps):
        with ZipFile(args.apk) as apk:
            check_touch(apk)
        print("Android Oculus Touch Controller Profile enabled.")
    check_digest(args.apk, args.installed_sha256)
