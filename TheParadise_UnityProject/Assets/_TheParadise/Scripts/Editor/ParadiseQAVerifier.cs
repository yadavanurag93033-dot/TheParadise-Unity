#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using TheParadise.AI;
using TheParadise.Audio;
using TheParadise.Cinematics;
using TheParadise.Gameplay;
using TheParadise.Graphics;
using TheParadise.Player;
using TheParadise.UI;
using TheParadise.Vehicles;
using TheParadise.World;

namespace TheParadise.Editor
{
    /// <summary>
    /// Version 0.9 Automated QA Verification Suite for THE PARADISE.
    /// Checks all core systems, references, and Android ARM64 release settings before v1.0 APK build.
    /// </summary>
    public static class ParadiseQAVerifier
    {
        [MenuItem("THE PARADISE/9. Run v0.9 Automated QA Audit")]
        public static void RunFullQAAudit()
        {
            int passed = 0;
            int failed = 0;

            Check("CityWorldManager present", Object.FindFirstObjectByType<CityWorldManager>() != null, ref passed, ref failed);
            Check("AnuragController present", Object.FindFirstObjectByType<AnuragController>() != null, ref passed, ref failed);
            Check("ThirdPersonCameraController present", Object.FindFirstObjectByType<ThirdPersonCameraController>() != null, ref passed, ref failed);
            Check("MobileHUDController present", Object.FindFirstObjectByType<MobileHUDController>() != null, ref passed, ref failed);
            Check("Drivable Vehicles spawned (>=7)", Object.FindObjectsByType<VehicleController>(FindObjectsSortMode.None).Length >= 7, ref passed, ref failed);
            Check("Enterable Interiors present (>=4)", Object.FindObjectsByType<InteriorPortal>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length >= 8, ref passed, ref failed);
            Check("NpcSimulationManager present", Object.FindFirstObjectByType<NpcSimulationManager>() != null, ref passed, ref failed);
            Check("MissionManager present", Object.FindFirstObjectByType<MissionManager>() != null, ref passed, ref failed);
            Check("PoliceWantedSystem present", Object.FindFirstObjectByType<PoliceWantedSystem>() != null, ref passed, ref failed);
            Check("SaveLoadManager present", Object.FindFirstObjectByType<SaveLoadManager>() != null, ref passed, ref failed);
            Check("CinematicDirector present", Object.FindFirstObjectByType<CinematicDirector>() != null, ref passed, ref failed);
            Check("ParadiseAudioManager present", Object.FindFirstObjectByType<ParadiseAudioManager>() != null, ref passed, ref failed);
            Check("GraphicsSettingsManager present", Object.FindFirstObjectByType<GraphicsSettingsManager>() != null, ref passed, ref failed);
            Check("Android ARM64 configured", PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64, ref passed, ref failed);
            Check("Landscape orientation locked", PlayerSettings.defaultInterfaceOrientation == UIOrientation.LandscapeLeft, ref passed, ref failed);
            Check("Package ID set", PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android) == "com.theparadise.aureliabay", ref passed, ref failed);

            Debug.Log($"[THE PARADISE QA v0.9] Audit Finished: {passed} PASSED, {failed} FAILED.");
        }

        private static void Check(string label, bool condition, ref int passed, ref int failed)
        {
            if (condition)
            {
                passed++;
                Debug.Log($"[QA PASS] {label}");
            }
            else
            {
                failed++;
                Debug.LogError($"[QA FAIL] {label}");
            }
        }
    }
}
#endif
