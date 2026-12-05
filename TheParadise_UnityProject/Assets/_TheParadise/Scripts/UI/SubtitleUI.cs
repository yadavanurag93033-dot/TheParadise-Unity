using UnityEngine;
using UnityEngine.UI;

namespace TheParadise.UI
{
    /// <summary>
    /// Displays Hindi character dialogue subtitles for NPCs (v0.5),
    /// story missions (v0.6), and cinematics (v0.7).
    /// </summary>
    public class SubtitleUI : MonoBehaviour
    {
        public static SubtitleUI Instance { get; private set; }

        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text speakerLabel;
        [SerializeField] private Text subtitleLabel;

        private float _hideTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void Configure(GameObject panel, Text speaker, Text subtitle)
        {
            panelRoot = panel;
            speakerLabel = speaker;
            subtitleLabel = subtitle;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        public void ShowHindiLine(string speakerName, string hindiLine, float durationSeconds = 4.0f)
        {
            if (panelRoot != null) panelRoot.SetActive(true);
            if (speakerLabel != null) speakerLabel.text = speakerName.ToUpper();
            if (subtitleLabel != null) subtitleLabel.text = hindiLine;
            _hideTimer = Mathf.Max(1.5f, durationSeconds);
        }

        public void HideImmediately()
        {
            _hideTimer = 0f;
            if (panelRoot != null) panelRoot.SetActive(false);
        }

        private void Update()
        {
            if (_hideTimer > 0f)
            {
                _hideTimer -= Time.deltaTime;
                if (_hideTimer <= 0f && panelRoot != null)
                {
                    panelRoot.SetActive(false);
                }
            }
        }
    }
}
