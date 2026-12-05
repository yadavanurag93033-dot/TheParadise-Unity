using UnityEngine;

namespace TheParadise.Graphics
{
    /// <summary>
    /// Smooth mobile-optimized Day & Night cycle starting at Bright Tropical Noon (12:00)
    /// and progressing dynamically through Golden Sunset, Neon Night, and Sunrise.
    /// </summary>
    public class DayNightCycleController : MonoBehaviour
    {
        [Header("Sun & Timing")]
        [SerializeField] private Light sunLight;
        [Range(0f, 24f)] [SerializeField] private float currentHour = 12.0f;
        [SerializeField] private float fullDayDurationMinutes = 12.0f;

        [Header("Coastal Lighting Palette")]
        [SerializeField] private Color noonSunColor = new Color(1.0f, 0.97f, 0.90f);
        [SerializeField] private Color sunsetSunColor = new Color(1.0f, 0.56f, 0.28f);
        [SerializeField] private Color nightMoonColor = new Color(0.28f, 0.42f, 0.72f);

        [SerializeField] private Color dayFogColor = new Color(0.68f, 0.85f, 0.96f);
        [SerializeField] private Color sunsetFogColor = new Color(0.72f, 0.46f, 0.48f);
        [SerializeField] private Color nightFogColor = new Color(0.06f, 0.08f, 0.16f);

        public float CurrentHour => currentHour;
        public bool IsNight => currentHour < 6f || currentHour >= 19.5f;

        public void Configure(Light sun, float startHour, float dayMinutes)
        {
            sunLight = sun;
            currentHour = Mathf.Repeat(startHour, 24f);
            fullDayDurationMinutes = Mathf.Max(1f, dayMinutes);
            UpdateLighting();
        }

        private void Awake()
        {
            if (sunLight == null) sunLight = FindFirstObjectByType<Light>();
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f) return;

            float hoursPerSecond = 24f / (fullDayDurationMinutes * 60f);
            currentHour = Mathf.Repeat(currentHour + hoursPerSecond * Time.deltaTime, 24f);
            UpdateLighting();
        }

        private void UpdateLighting()
        {
            if (sunLight == null) return;

            // Sun angle: 6:00 = 0 deg (sunrise), 12:00 = 90 deg (noon), 18:00 = 180 deg (sunset)
            float sunPitch = ((currentHour - 6f) / 24f) * 360f;
            sunLight.transform.rotation = Quaternion.Euler(sunPitch, -35f, 0f);

            float dayFactor = Mathf.Clamp01(Mathf.Sin(((currentHour - 6f) / 12f) * Mathf.PI));
            float sunsetFactor = Mathf.Clamp01(1f - Mathf.Abs(currentHour - 18f) / 2.2f)
                               + Mathf.Clamp01(1f - Mathf.Abs(currentHour - 6f) / 2.2f);
            sunsetFactor = Mathf.Clamp01(sunsetFactor);

            Color baseSun = Color.Lerp(nightMoonColor, noonSunColor, dayFactor);
            sunLight.color = Color.Lerp(baseSun, sunsetSunColor, sunsetFactor * 0.85f);
            sunLight.intensity = Mathf.Lerp(0.32f, 1.30f, dayFactor);

            Color baseFog = Color.Lerp(nightFogColor, dayFogColor, dayFactor);
            RenderSettings.fogColor = Color.Lerp(baseFog, sunsetFogColor, sunsetFactor * 0.75f);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.12f, 0.14f, 0.24f), new Color(0.55f, 0.58f, 0.62f), dayFactor);
        }
    }
}
