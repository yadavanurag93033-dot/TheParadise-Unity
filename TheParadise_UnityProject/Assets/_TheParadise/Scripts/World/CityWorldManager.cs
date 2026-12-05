using UnityEngine;
using TheParadise.Core;

namespace TheParadise.World
{
    /// <summary>
    /// Central runtime manager for Aurelia Bay.
    /// Initializes mobile frame rate targets, coordinates world generation, and exposes
    /// district lookup for UI, minimap, traffic, and mission systems in upcoming milestones.
    /// </summary>
    public class CityWorldManager : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private CityBlockGenerator cityGenerator;

        public static CityWorldManager Instance { get; private set; }
        public GameConfig Config => gameConfig;
        public CityBlockGenerator CityGenerator => cityGenerator;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ApplyMobileBaselineSettings();

            if (cityGenerator == null)
            {
                cityGenerator = FindFirstObjectByType<CityBlockGenerator>();
            }

            if (cityGenerator != null && gameConfig != null)
            {
                cityGenerator.SetConfig(gameConfig);
            }
        }

        private void ApplyMobileBaselineSettings()
        {
            int targetFps = gameConfig != null ? gameConfig.targetFrameRate : 60;
            Application.targetFrameRate = targetFps;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
        }

        public string GetDistrictNameAtPosition(Vector3 worldPos)
        {
            if (gameConfig == null || cityGenerator == null)
                return "Aurelia Bay";

            float cellStep = gameConfig.blockSize + gameConfig.roadWidth;
            float totalWidth = gameConfig.gridColumns * cellStep + gameConfig.roadWidth;
            float totalDepth = gameConfig.gridRows * cellStep + gameConfig.roadWidth;

            float normX = (worldPos.x + totalWidth * 0.5f) / cellStep;
            float normZ = (worldPos.z + totalDepth * 0.5f) / cellStep;

            if (normZ < 0f)
                return "Aurelia Beachfront";

            int col = Mathf.Clamp(Mathf.FloorToInt(normX), 0, gameConfig.gridColumns - 1);
            int row = Mathf.Clamp(Mathf.FloorToInt(normZ), 0, gameConfig.gridRows - 1);

            DistrictType type = cityGenerator.DetermineDistrict(col, row, gameConfig.gridColumns, gameConfig.gridRows);
            return AureliaBayDistricts.GetDefinition(type).displayName;
        }
    }
}
