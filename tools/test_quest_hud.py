"""Exercise the cross-project installer and IL2CPP checks without USB."""
from contextlib import redirect_stdout
import hashlib
import quest_hud as hud
from io import BytesIO, StringIO
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from zipfile import ZipFile

HOOK = dict(assemblyName="QuestPerformance", className="QuestTestHud", methodName="StartHud", loadTypes=0)
MARKERS = b"QuestTestHud/1.0.0 ready\0QuestTestHud\0StartHud\0HudPanel\0"


def apk(markers, hooks):
    data = BytesIO()
    with ZipFile(data, "w") as archive:
        archive.writestr(hud.METADATA, b"\xaf\x1b\xb1\xfaUnityEngine\0" + markers)
        archive.writestr(hud.STARTUP, json.dumps({"root": hooks}))
    return data


class QuestHudTest(unittest.TestCase):
    def test_require_bootstrap_and_version(self):
        with redirect_stdout(StringIO()):
            hud.verify(apk(MARKERS, [HOOK]), "test", "1.0.0")
            hud.verify(apk(b"", []), "absent", "1.0.0")
        for markers, hooks in [(MARKERS, []), (MARKERS, [HOOK, HOOK]), (b"", [HOOK]),
                               (MARKERS, [dict(HOOK, loadTypes=1)]), (MARKERS[:-2], [HOOK])]:
            for mode in ("test", "absent"):
                with self.subTest(hooks=hooks, mode=mode), self.assertRaises(SystemExit):
                    hud.verify(apk(markers, hooks), mode, "1.0.0")
        with self.assertRaises(SystemExit):
            hud.verify(apk(MARKERS, [HOOK]), "test", "1.0.1")
        with self.assertRaises(SystemExit):
            hud.verify(apk(b"", []), "test", "1.0.0")

    def test_resolved_path_and_copy(self):
        with TemporaryDirectory() as temp, redirect_stdout(StringIO()):
            root = Path(temp)
            (root / "quest-tools").symlink_to(hud.SOURCE.parents[1], target_is_directory=True)
            project = root / "example/Unity"
            packages = project / "Packages"
            packages.mkdir(parents=True)
            (project / "Assets").mkdir()
            (project / "ProjectSettings").mkdir()
            spec = "file:../../../quest-tools/packages/" + hud.NAME
            deps = dict.fromkeys(["com.meta.xr.sdk.core", "com.unity.ugui", "com.unity.xr.openxr"], "1")
            deps[hud.NAME] = spec
            manifest = packages / "manifest.json"
            manifest.write_text(json.dumps({"dependencies": deps}))
            lock = packages / "packages-lock.json"
            entry = {"version": spec, "source": "local", "depth": 0}
            lock.write_text(json.dumps({"dependencies": {hud.NAME: entry}}))
            self.assertEqual(hud.package(project), spec)
            dest = root / "copy"
            hud.copy_project(project, dest)
            self.assertTrue((dest / "quest-tools").samefile(hud.SOURCE.parents[1]))
            with self.assertRaises(FileExistsError):
                hud.copy_project(project, dest)
            lock.write_text('{"dependencies":{}}')
            with self.assertRaisesRegex(SystemExit, "resolve"):
                hud.package(project)
            (packages / hud.NAME).mkdir()
            with self.assertRaisesRegex(SystemExit, "Embedded"):
                hud.package(project)
            deps[hud.NAME] = "file:../../elsewhere"
            (dest / "project/Unity/Packages/manifest.json").write_text(json.dumps({"dependencies": deps}))
            with self.assertRaisesRegex(SystemExit, "Package Manager"):
                hud.package(dest / "project/Unity")

    def test_provenance(self):
        with TemporaryDirectory() as temp, redirect_stdout(StringIO()):
            path = Path(temp) / "build.apk"
            path.write_bytes(b"fixture")
            record = {"package": hud.NAME, "revision": "f" * 40, "dirty": False,
                      "apkSha256": hashlib.sha256(path.read_bytes()).hexdigest(),
                      "sourceSha256": hud.source_hash()}
            sidecar = Path(str(path) + ".quest-tools.json")
            sidecar.write_text(json.dumps(record))
            hud.provenance(path)
            sidecar.write_text(json.dumps(dict(record, sourceSha256="0" * 64)))
            with self.assertRaisesRegex(SystemExit, "HUD sources"):
                hud.provenance(path)
            path.write_bytes(b"replacement")
            with self.assertRaisesRegex(SystemExit, "APK"):
                hud.provenance(path)
