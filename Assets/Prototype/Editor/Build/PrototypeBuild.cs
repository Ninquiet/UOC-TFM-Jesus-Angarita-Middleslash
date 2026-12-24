using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Aberracion.Editor
{
    public static class PrototypeBuild
    {
        public const string ScenePath = "Assets/Scenes/PrototypePEC2.unity";

        const string ProductName = "Middle Slash";
        const string OutputFolder = "Builds/" + ProductName;

        [MenuItem("TFM/Build Windows")]
        public static void BuildWindows()
        {
            PlayerSettings.companyName = "UOC TFM";
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = "0.1.0-pec2";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;

            Directory.CreateDirectory(OutputFolder);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { TitleAuthoring.ScenePath, ScenePath },
                locationPathName = OutputFolder + "/" + ProductName + ".exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            Directory.CreateDirectory("Validation");
            var summary = report.summary;
            File.WriteAllText("Validation/build-result.txt",
                $"{summary.result}\nErrors: {summary.totalErrors}\nWarnings: {summary.totalWarnings}\nBytes: {summary.totalSize}");
            if (summary.result != BuildResult.Succeeded)
                throw new System.InvalidOperationException("Windows build failed.");

            Debug.Log("WINDOWS_BUILD_SUCCEEDED");
        }
    }
}
