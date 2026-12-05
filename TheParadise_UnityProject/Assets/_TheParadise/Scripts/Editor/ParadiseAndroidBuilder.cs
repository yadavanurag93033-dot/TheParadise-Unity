#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TheParadise.Editor
{
    /// <summary>
    /// Version 1.0 Release Build Pipeline for THE PARADISE (Android ARM64 APK).
    /// Supports both one-click Editor builds and headless CI/CD builds via GitHub Actions + GameCI.
    /// </summary>
    public static class ParadiseAndroidBuilder
    {
        private const string ReleaseScenePath = "Assets/_TheParadise/Scenes/AureliaBay_v1.0_Release.unity";
        private const string OutputApkPath = "Builds/Android/THE_PARADISE_v1.0_ARM64.apk";

        [MenuItem("THE PARADISE/10. Build v1.0 Release Scene & Android ARM64 APK")]
        public static void BuildReleaseAPK()
        {
            // Ensure final v1.0 scene is freshly built and registered
            ParadiseProjectSetup.SetupAndBuildV10ReleaseScene();

            // Run v0.9 QA checks prior to compilation
            ParadiseQAVerifier.RunFullQAAudit();

            // Apply Android Release Settings
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;

            // Auto-assign App Icon if present
            Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_TheParadise/Art/AppIcon_TheParadise.png");
            if (icon != null)
            {
                PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Android, new[] { icon }, IconKind.Any);
            }

            string outDir = Path.GetDirectoryName(OutputApkPath);
            if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { ReleaseScenePath },
                locationPathName = OutputApkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[THE PARADISE v1.0] Android ARM64 APK built successfully: {OutputApkPath} ({report.summary.totalSize} bytes)");
            }
            else
            {
                Debug.LogError($"[THE PARADISE v1.0] APK Build Failed: {report.summary.result}");
            }
        }
    }
}
#endif
