using UnityEngine;
using UnityEngine.UI;

namespace TheParadise.Graphics
{
    /// <summary>
    /// Lightweight mobile FPS and active Graphics Preset readout for QA testing (v0.8–v0.9).
    /// </summary>
    public class AndroidPerformanceMonitor : MonoBehaviour
    {
        [SerializeField] private Text fpsLabel;
        private float _accum;
        private int _frames;
        private float _timer;

        public void Configure(Text label) => fpsLabel = label;

        private void Update()
        {
            _accum += Time.unscaledDeltaTime;
            _frames++;
            _timer += Time.unscaledDeltaTime;

            if (_timer >= 0.5f && fpsLabel != null)
            {
                int fps = Mathf.RoundToInt(_frames / Mathf.Max(0.001f, _accum));
                string preset = GraphicsSettingsManager.Instance != null
                    ? GraphicsSettingsManager.Instance.CurrentPreset.ToString().ToUpper()
                    : "MED";
                fpsLabel.text = $"{fps} FPS | {preset}";
                _accum = 0f;
                _frames = 0;
                _timer = 0f;
            }
        }
    }
}
