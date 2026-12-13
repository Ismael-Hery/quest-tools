"""Supplement a project's APK verifier with offline identity and VR checks."""
import argparse
import hashlib
from pathlib import Path
import re
import struct
import subprocess
from zipfile import ZipFile


def check_unity(archive, scene, touch_pro):
    """Check optional markers for uncompressed Unity 6000.7 builds."""
    base = "assets/bin/Data/globalgamemanagers"
    if scene:
        if base not in archive.namelist():
            raise SystemExit("Cannot read the scene marker in this APK layout. Check the build report.")
        paths = re.findall(rb"Assets/Scenes/[^/\0\r\n]+?\.unity", archive.read(base))
        if paths != [f"Assets/Scenes/{scene}.unity".encode()]:
            raise SystemExit(f"Expected a single scene marker for {scene}, found {paths!r}")
        print(f"Scene marker: {scene}")
    if touch_pro:
        # Match the complete length-prefixed name, excluding the Detached profile.
        assets = base + ".assets"
        parts = [n for n in archive.namelist() if re.fullmatch(re.escape(assets) + r"\.split\d+", n)]
        if assets in archive.namelist():
            data = archive.read(assets)
        else:
            ordered = [f"{assets}.split{i}" for i in range(len(parts))]
            if not parts or set(ordered) != set(parts):
                raise SystemExit("Missing or incomplete Unity assets. Check APK layout.")
            data = b"".join(archive.read(part) for part in ordered)
        label = b"MetaQuestTouchProControllerProfile Android"
        key = struct.pack("<I", len(label)) + label
        if data.count(key) != 1:
            raise SystemExit("Cannot identify the Android Touch Pro profile. Check APK layout.")
        offset = (data.index(key) + len(key) + 3) & ~3
        if data[offset:offset+4] != struct.pack("<I", 1):
            raise SystemExit("Android Touch Pro profile is not confirmed enabled.")
        print("Android Touch Pro enabled.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("apk", type=Path)
    parser.add_argument("--aapt2", type=Path, required=True)
    parser.add_argument("--package", required=True)
    parser.add_argument("--label", required=True)
    parser.add_argument("--passthrough", action="store_true")
    parser.add_argument("--scene", help="Single scene name under Assets/Scenes in unpacked Unity data")
    parser.add_argument("--touch-pro", action="store_true", help="Check the mounted trials' additional profile")
    parser.add_argument("--installed-sha256", help="Digest of the monolithic APK on the device")
    args = parser.parse_args()

    def dump(mode, *extra):
        return subprocess.check_output(
            [args.aapt2, "dump", mode, args.apk, *extra], encoding="utf-8"
        )

    badging = dump("badging")
    manifest = dump("xmltree", "--file", "AndroidManifest.xml")
    package = re.search(r"^package: name='([^']+)' versionCode='(\d+)' versionName='([^']*)'", badging, re.M)
    if not package:
        raise SystemExit("Cannot read the package and version from aapt2.")
    if package[1] != args.package:
        raise SystemExit(f"Wrong package: {package[1]!r}, expected {args.package!r}")
    labels = re.findall(r"^application-label(?:-fr(?:-[^:\n]+)?)?:'(.*)'$", badging, re.M)
    if not args.label.strip() or args.label.strip().casefold() == "unity":
        raise SystemExit("Choose a distinctive launcher label.")
    if not re.search("^application-label:", badging, re.M) or set(labels) != {args.label}:
        raise SystemExit(f"Unexpected default or French labels: {labels!r}, expected {args.label!r}")
    activities = re.findall(r"^launchable-activity: name='([^']+)' +label='(.*)' +icon=", badging, re.M)
    if len(activities) != 1 or activities[0][1] not in ("", args.label):
        raise SystemExit(f"Missing, ambiguous or differently labelled launcher: {activities!r}")
    required = ["com.oculus.intent.category.VR", "android.hardware.vr.headtracking"]
    if args.passthrough:
        required.append("com.oculus.feature.PASSTHROUGH")
    for value in required:
        if not re.search(r'android:name[^=\n]*="' + re.escape(value) + '"', manifest):
            raise SystemExit(f"Missing manifest entry: {value}")
    print(f"{args.label} | {package[1]} | {package[3]} ({package[2]}) | {activities[0][0]}")
    if args.scene or args.touch_pro:
        with ZipFile(args.apk) as archive:
            check_unity(archive, args.scene, args.touch_pro)
    with args.apk.open("rb") as stream:
        digest = hashlib.file_digest(stream, "sha256").hexdigest()
    print(f"SHA-256 {digest}")
    if args.installed_sha256 is not None:
        if digest != args.installed_sha256.lower():
            raise SystemExit("Device digest differs from the local APK.")
        print("Device digest matches.")


if __name__ == "__main__":
    main()
