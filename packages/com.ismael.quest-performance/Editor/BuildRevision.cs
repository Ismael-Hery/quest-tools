using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

namespace QuestPerformance.Editor
{
    // Keep provenance next to the signed APK, outside the application.
    public sealed class BuildRevision : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        const string Key = "QuestPerformance.BuildRevision";
        public int callbackOrder => 0;

        [Serializable]
        sealed class Record
        {
            public string package, version, revision, sourceSha256, apkSha256;
            public bool dirty;
        }

        static string Git(string root, string arguments)
        {
            var info = new ProcessStartInfo("git", arguments) {
                WorkingDirectory = root, UseShellExecute = false, RedirectStandardOutput = true,
                CreateNoWindow = true
            };
            info.EnvironmentVariables["GIT_OPTIONAL_LOCKS"] = "0";
            using var process = Process.Start(info);
            string result = process.StandardOutput.ReadToEnd().Trim();
            process.WaitForExit();
            if (process.ExitCode != 0) throw new BuildFailedException("Cannot read quest-tools Git revision.");
            return result;
        }

        static string Hash(Stream stream)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
        }

        static string FileHash(string path)
        {
            using var stream = File.OpenRead(path);
            return Hash(stream);
        }

        static Record Snapshot()
        {
            var pkg = PackageInfo.FindForAssembly(typeof(BuildRevision).Assembly);
            string path = pkg.resolvedPath;
            string root = Path.GetFullPath(Path.Combine(path, "../.."));
            if (!Directory.Exists(Path.Combine(root, ".git")) && !File.Exists(Path.Combine(root, ".git")))
                throw new BuildFailedException("Expected a quest-tools Git checkout above " + path);
            var inventory = new StringBuilder();
            foreach (string file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Where(f => Path.GetFileName(f) != ".DS_Store").OrderBy(f => f, StringComparer.Ordinal))
                inventory.Append(FileHash(file)).Append("  ").Append(file.Substring(path.Length + 1).Replace('\\', '/')).Append('\n');
            using var bytes = new MemoryStream(Encoding.UTF8.GetBytes(inventory.ToString()));
            return new Record {
                package = pkg.name, version = pkg.version, sourceSha256 = Hash(bytes),
                revision = Git(root, "rev-parse --verify HEAD"),
                dirty = Git(root, "status --porcelain --untracked-files=all -- packages/com.ismael.quest-performance").Length != 0
            };
        }

        static bool Applies(BuildReport report) => report.summary.platform == BuildTarget.Android &&
            report.summary.outputPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase);

        public void OnPreprocessBuild(BuildReport report)
        {
            if (Applies(report)) SessionState.SetString(Key, JsonUtility.ToJson(Snapshot()));
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (!Applies(report)) return;
            var record = Snapshot();
            if (SessionState.GetString(Key, "") != JsonUtility.ToJson(record))
                throw new BuildFailedException("quest-tools changed during the build. Rebuild the APK.");
            string apk = report.summary.outputPath;
            record.apkSha256 = FileHash(apk);
            File.WriteAllText(apk + ".quest-tools.json", JsonUtility.ToJson(record, true) + "\n");
            UnityEngine.Debug.Log("quest-tools " + record.revision + (record.dirty ? " (modified)" : "") + " | " + apk);
        }
    }
}
