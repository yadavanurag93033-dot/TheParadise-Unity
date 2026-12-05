using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TheParadise.AI;
using TheParadise.UI;

namespace TheParadise.Graphics
{
    public enum GraphicsPresetTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    /// <summary>
    /// Manages Low / Medium / High Android graphics presets at runtime:
    /// adjusts URP render scale, shadow distance, LOD bias, fog range,
    /// rain particle budgets, and NPC/Traffic density so gameplay stays smooth.
    /// </summary>
    public class GraphicsSettingsManager : MonoBehaviour
    {
        public static GraphicsSettingsManager Instance { get; private set; }

        private const string PrefKey = "Paradise_GraphicsPreset";
        public GraphicsPresetTier CurrentPreset { get; private set; } = GraphicsPresetTier.Medium;

        public event Action<GraphicsPresetTier> OnPresetApplied;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            int saved = PlayerPrefs.GetInt(PrefKey, (int)GraphicsPresetTier.Medium);
            ApplyPreset((GraphicsPresetTier)Mathf.Clamp(saved, 0, 2), false);
        }

        public void SetLowPreset() => ApplyPreset(GraphicsPresetTier.Low, true);
        public void SetMediumPreset() => ApplyPreset(GraphicsPresetTier.Medium, true);
        public void SetHighPreset() => ApplyPreset(GraphicsPresetTier.High, true);

        public void ApplyPreset(GraphicsPresetTier tier, bool showHindiFeedback)
        {
            CurrentPreset = tier;
            PlayerPrefs.SetInt(PrefKey, (int)tier);
            PlayerPrefs.Save();

            UniversalRenderPipelineAsset urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

            switch (tier)
            {
                case GraphicsPresetTier.Low:
                    if (urp != null)
                    {
                        urp.renderScale = 0.75f;
                        urp.shadowDistance = 35f;
                    }
                    QualitySettings.lodBias = 0.7f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                    RenderSettings.fogStartDistance = 85f;
                    RenderSettings.fogEndDistance = 260f;
                    break;

                case GraphicsPresetTier.Medium:
                    if (urp != null)
                    {
                        urp.renderScale = 0.90f;
                        urp.shadowDistance = 65f;
                    }
                    QualitySettings.lodBias = 1.0f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    RenderSettings.fogStartDistance = 115f;
                    RenderSettings.fogEndDistance = 360f;
                    break;

                case GraphicsPresetTier.High:
                    if (urp != null)
                    {
                        urp.renderScale = 1.0f;
                        urp.shadowDistance = 100f;
                    }
                    QualitySettings.lodBias = 1.35f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    RenderSettings.fogStartDistance = 135f;
                    RenderSettings.fogEndDistance = 460f;
                    break;
            }

            NpcSimulationManager npcSim = FindFirstObjectByType<NpcSimulationManager>();
            if (npcSim != null)
            {
                npcSim.ApplyDensityPreset((int)tier);
            }

            OnPresetApplied?.Invoke(tier);

            if (showHindiFeedback && SubtitleUI.Instance != null)
            {
                SubtitleUI.Instance.ShowHindiLine("GRAPHICS", $"Graphics Preset set to {tier.ToString().ToUpper()}!", 2.5f);
            }
        }
    }
}
