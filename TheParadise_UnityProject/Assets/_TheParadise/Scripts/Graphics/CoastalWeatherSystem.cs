using UnityEngine;
using TheParadise.UI;

namespace TheParadise.Graphics
{
    public enum WeatherState
    {
        ClearTropical,
        CoastalRainstorm
    }

    /// <summary>
    /// Dynamic Coastal Monsoon Weather System for Aurelia Bay.
    /// Starts with Bright Tropical Noon skies and periodically triggers dramatic
    /// rainstorms scaled to Low / Medium / High Android graphics presets.
    /// </summary>
    public class CoastalWeatherSystem : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float minWeatherDuration = 75f;
        [SerializeField] private float maxWeatherDuration = 140f;

        private ParticleSystem _rainParticles;
        private WeatherState _currentWeather = WeatherState.ClearTropical;
        private float _weatherTimer;

        public WeatherState CurrentWeather => _currentWeather;

        public void Configure(Transform cam)
        {
            cameraTransform = cam;
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            BuildRainParticleSystem();
            _weatherTimer = Random.Range(minWeatherDuration, maxWeatherDuration);

            if (GraphicsSettingsManager.Instance != null)
            {
                GraphicsSettingsManager.Instance.OnPresetApplied += HandlePresetChanged;
            }
        }

        private void OnDestroy()
        {
            if (GraphicsSettingsManager.Instance != null)
            {
                GraphicsSettingsManager.Instance.OnPresetApplied -= HandlePresetChanged;
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f) return;

            if (_rainParticles != null && cameraTransform != null)
            {
                _rainParticles.transform.position = cameraTransform.position + new Vector3(0f, 16f, 0f);
            }

            _weatherTimer -= Time.deltaTime;
            if (_weatherTimer <= 0f)
            {
                ToggleWeather();
                _weatherTimer = Random.Range(minWeatherDuration, maxWeatherDuration);
            }
        }

        public void ToggleWeather()
        {
            SetWeather(_currentWeather == WeatherState.ClearTropical
                ? WeatherState.CoastalRainstorm
                : WeatherState.ClearTropical);
        }

        public void SetWeather(WeatherState state)
        {
            _currentWeather = state;
            if (_rainParticles == null) return;

            if (state == WeatherState.CoastalRainstorm)
            {
                UpdateRainEmissionForPreset();
                _rainParticles.Play();
                SubtitleUI.Instance?.ShowHindiLine("WEATHER", "Aurelia Bay mein tez coastal baarish shuru ho gayi hai!", 3.2f);
            }
            else
            {
                _rainParticles.Stop();
            }
        }

        private void HandlePresetChanged(GraphicsPresetTier tier)
        {
            if (_currentWeather == WeatherState.CoastalRainstorm)
            {
                UpdateRainEmissionForPreset();
            }
        }

        private void UpdateRainEmissionForPreset()
        {
            if (_rainParticles == null) return;
            GraphicsPresetTier tier = GraphicsSettingsManager.Instance != null
                ? GraphicsSettingsManager.Instance.CurrentPreset
                : GraphicsPresetTier.Medium;

            var emission = _rainParticles.emission;
            emission.rateOverTime = tier == GraphicsPresetTier.Low ? 120f : (tier == GraphicsPresetTier.Medium ? 280f : 480f);
        }

        private void BuildRainParticleSystem()
        {
            GameObject rainObj = new GameObject("CoastalRain_Particles");
            rainObj.transform.SetParent(transform, false);
            _rainParticles = rainObj.AddComponent<ParticleSystem>();

            var main = _rainParticles.main;
            main.playOnAwake = false;
            main.startLifetime = 1.1f;
            main.startSpeed = 24f;
            main.startSize = 0.08f;
            main.startColor = new Color(0.75f, 0.88f, 0.98f, 0.55f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 600;

            var shape = _rainParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(32f, 1f, 32f);

            var velocity = _rainParticles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.y = -18f;

            var renderer = rainObj.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Particles/Standard Unlit");
            if (shader != null)
            {
                renderer.sharedMaterial = new Material(shader);
            }
        }
    }
}
