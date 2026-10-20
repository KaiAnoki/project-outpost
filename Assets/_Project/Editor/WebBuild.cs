using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Outpost.Editor
{
    public static class WebBuild
    {
        [Serializable]
        private sealed class BuildStamp
        {
            public string unityVersion;
            public string version;
            public string buildId;
            public string sourceCommit;
            public string timestampUtc;
            public string milestone;
        }

        [MenuItem("Outpost/Build PC Web Preview")]
        public static void Export()
        {
            ProjectSetup.PrepareFoundation();
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
                throw new InvalidOperationException("Unity Web Build Support is not installed.");
            Directory.CreateDirectory("WebPreview");
            // A failed retry must not leave the previous export looking like a fresh successful build.
            var stampPath = "WebPreview/build-info.json";
            if (File.Exists(stampPath)) File.Delete(stampPath);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = "WebPreview",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Unity Web build failed: " + report.summary.result);
            var commit = Environment.GetEnvironmentVariable("OUTPOST_SOURCE_COMMIT");
            File.WriteAllText(stampPath, JsonUtility.ToJson(new BuildStamp
            {
                unityVersion = Application.unityVersion,
                version = PlayerSettings.bundleVersion,
                buildId = Guid.NewGuid().ToString("N"),
                sourceCommit = string.IsNullOrEmpty(commit) ? "unversioned-local-source" : commit,
                timestampUtc = DateTime.UtcNow.ToString("O"),
                milestone = "Phase 0 foundation; primitive placeholder art; combat pending"
            }, true));
            Debug.Log("Unity Web export created at WebPreview. Local and Render browser execution are still required.");
        }
    }
}
