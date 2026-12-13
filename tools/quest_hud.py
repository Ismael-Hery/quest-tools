"""Check the shared UPM dependency, prepare a temporary project, or check a Unity IL2CPP APK without USB."""
import argparse
import hashlib
import os
import re
import json
from pathlib import Path
import shutil
from zipfile import ZipFile

NAME = "com.ismael.quest-performance"
SOURCE = Path(__file__).resolve().parents[1] / "packages" / NAME
METADATA = "assets/bin/Data/Managed/Metadata/global-metadata.dat"
STARTUP = "assets/bin/Data/RuntimeInitializeOnLoads.json"


def package(project):
    packages = project.resolve() / "Packages"
    dependencies = json.loads((packages / "manifest.json").read_text())["dependencies"]
    for dependency in ("com.meta.xr.sdk.core", "com.unity.ugui", "com.unity.xr.openxr"):
        if dependency not in dependencies:
            raise SystemExit(f"Check project compatibility first: missing direct dependency {dependency}")
    if os.path.lexists(packages / NAME):
        raise SystemExit(f"Embedded package overrides the shared source: {packages / NAME}")
    spec = dependencies.get(NAME, "")
    if not spec.startswith("file:") or (packages / spec[5:]).resolve() != SOURCE.resolve():
        raise SystemExit(f"Use Unity Package Manager to add file:{os.path.relpath(SOURCE, packages)}")
    lock = json.loads((packages / "packages-lock.json").read_text())["dependencies"].get(NAME, {})
    if lock.get("source") != "local" or lock.get("version") != spec or lock.get("depth") != 0:
        raise SystemExit("Local dependency is not resolved. Run Unity package resolve.")
    print(f"Shared HUD: {SOURCE}")
    return spec


def copy_project(project, dest):
    """Preserve UPM's relative path under a new, isolated root."""
    spec = package(project)
    if spec != "file:../../../quest-tools/packages/" + NAME:
        raise SystemExit("Copy expects the sibling quest-tools layout.")
    if dest.resolve().is_relative_to(project.resolve()):
        raise SystemExit("Copy destination must be outside the Unity project.")
    dest.mkdir(mode=0o700, exist_ok=False)
    (dest / "quest-tools").symlink_to(SOURCE.parents[1], target_is_directory=True)
    target = dest / "project/Unity"
    for folder in ("Packages", "ProjectSettings", "Assets"):
        shutil.copytree(project / folder, target / folder, symlinks=True)
    package(target)
    print(f"Unity copy: {target.resolve()}")


def source_hash():
    inventory = hashlib.sha256()
    for path in sorted(SOURCE.rglob("*"), key=lambda p: p.as_posix()):
        if path.is_file() and path.name != ".DS_Store":
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            inventory.update(f"{digest}  {path.relative_to(SOURCE).as_posix()}\n".encode())
    return inventory.hexdigest()


def provenance(apk):
    record = json.loads(Path(str(apk) + ".quest-tools.json").read_text())
    if record.get("package") != NAME or not re.fullmatch(r"[a-f0-9]{40,64}", record.get("revision", "")):
        raise SystemExit("Invalid quest-tools revision.")
    with apk.open("rb") as stream:
        if record.get("apkSha256") != hashlib.file_digest(stream, "sha256").hexdigest():
            raise SystemExit("APK does not match the recorded build.")
    if record.get("sourceSha256") != source_hash():
        raise SystemExit("HUD sources differ from the build. Check the requested revision.")
    print(f"quest-tools {record['revision']} | local package changes: {record['dirty']}")


def verify(apk, expected, version):
    with ZipFile(apk) as archive:
        if any(archive.namelist().count(name) != 1 for name in (METADATA, STARTUP)):
            raise SystemExit("Cannot identify unique Unity IL2CPP metadata and startup files.")
        data = archive.read(METADATA)
        startup = json.loads(archive.read(STARTUP)).get("root")
    if not isinstance(startup, list):
        raise SystemExit("Unrecognized Unity startup table. HUD state is unknown.")
    hooks = [row for row in startup if row.get("className") == "QuestTestHud"]
    if not data.startswith(b"\xaf\x1b\xb1\xfa") or b"UnityEngine" not in data:
        raise SystemExit("Unrecognized IL2CPP metadata. HUD state is unknown.")
    marker = f"QuestTestHud/{version} ready".encode()
    if expected == "test":
        if len(hooks) != 1 or hooks[0].get("assemblyName") != "QuestPerformance" or \
                hooks[0].get("methodName") != "StartHud" or hooks[0].get("loadTypes") != 0:
            raise SystemExit("Expected one QuestPerformance StartHud hook after scene load.")
        for key in (marker, b"QuestTestHud\0", b"StartHud\0", b"HudPanel\0"):
            if key not in data:
                raise SystemExit(f"Expected test HUD {version} missing or incomplete. Rebuild with QUEST_TEST_HUD.")
        print(f"Test HUD {version} present. Confirm left Y in the headset.")
    else:
        if hooks or b"QuestTestHud" in data or (b"QuestPerformance.dll" in data and b"HudPanel\0" in data):
            raise SystemExit("Test HUD detected. Remove QUEST_TEST_HUD and rebuild before distribution.")
        print("No test HUD markers in IL2CPP metadata.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="action", required=True)
    commands.add_parser("check").add_argument("project", type=Path)
    copy = commands.add_parser("copy")
    copy.add_argument("project", type=Path)
    copy.add_argument("dest", type=Path, help="New directory for project/Unity and the package link")
    apk_parser = commands.add_parser("apk")
    apk_parser.add_argument("file", type=Path)
    apk_parser.add_argument("--expect", choices=("test", "absent"), required=True)
    apk_parser.add_argument("--provenance", action="store_true", help="Match the build record and current sources")
    args = parser.parse_args()
    version = json.loads((SOURCE / "package.json").read_text())["version"]
    if args.action == "apk":
        verify(args.file, args.expect, version)
        if args.provenance:
            provenance(args.file)
    elif args.action == "copy":
        copy_project(args.project, args.dest)
    else:
        package(args.project)
