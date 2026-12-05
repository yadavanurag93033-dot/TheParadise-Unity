using UnityEngine;

namespace TheParadise.Core
{
    /// <summary>
    /// Global configuration asset for THE PARADISE (Aurelia Bay) — Release v1.0.0.
    /// </summary>
    [CreateAssetMenu(fileName = "ParadiseGameConfig", menuName = "THE PARADISE/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Project Metadata")]
        public string projectName = "THE PARADISE";
        public string cityName = "Aurelia Bay";
        public string protagonistName = "Anurag";
        public string mainVillainName = "Maya 'Phantom' Sen";
        public string packageId = "com.theparadise.aureliabay";
        public string version = "1.0.0";

        [Header("Localization & Audio")]
        public string dialogueLanguage = "Hindi";
        public string voiceoverLanguage = "Hindi";
        public string musicStyle = "Heroic Action & Orchestral Thriller";

        [Header("Lighting & Weather Defaults")]
        public float startTimeOfDayHours = 12.0f; // Bright Tropical Noon
        public float fullDayMinutes = 12.0f;

        [Header("City Grid Layout (Meters)")]
        [Min(2)] public int gridColumns = 6;
        [Min(2)] public int gridRows = 6;
        [Min(20f)] public float blockSize = 48f;
        [Min(8f)] public float roadWidth = 14f;
        [Min(1f)] public float sidewalkWidth = 2.5f;

        [Header("Bustling Metro Rush AI Budgets")]
        public int maxPedestriansHigh = 36;
        public int maxTrafficHigh = 16;

        [Header("Mobile Performance Budgets")]
        public int targetFrameRate = 60;
        public bool enableGpuInstancing = true;
        public float zoneStreamDistance = 180f;
        public float aiActiveRadius = 155f;
        public float shadowDistanceLow = 35f;
        public float shadowDistanceMedium = 65f;
        public float shadowDistanceHigh = 100f;

        [Header("Seed for Deterministic Prototype Layout")]
        public int citySeed = 2026;
    }
}
