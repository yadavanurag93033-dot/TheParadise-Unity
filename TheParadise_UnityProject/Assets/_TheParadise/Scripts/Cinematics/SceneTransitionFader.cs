using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TheParadise.Cinematics
{
    /// <summary>
    /// Handles cinematic screen fade transitions and widescreen letterbox bars
    /// during Hindi story cutscenes.
    /// </summary>
    public class SceneTransitionFader : MonoBehaviour
    {
        public static SceneTransitionFader Instance { get; private set; }

        [SerializeField] private Image fadeOverlay;
        [SerializeField] private GameObject topLetterbox;
        [SerializeField] private GameObject bottomLetterbox;
        [SerializeField] private GameObject skipButtonRoot;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Configure(Image fadeImg, GameObject topBar, GameObject bottomBar, GameObject skipBtn)
        {
            fadeOverlay = fadeImg;
            topLetterbox = topBar;
            bottomLetterbox = bottomBar;
            skipButtonRoot = skipBtn;
            SetCinematicBars(false);
            if (fadeOverlay != null) fadeOverlay.color = new Color(0f, 0f, 0f, 0f);
        }

        public void SetCinematicBars(bool active)
        {
            if (topLetterbox != null) topLetterbox.SetActive(active);
            if (bottomLetterbox != null) bottomLetterbox.SetActive(active);
            if (skipButtonRoot != null) skipButtonRoot.SetActive(active);
        }

        public IEnumerator FadeTo(float targetAlpha, float duration)
        {
            if (fadeOverlay == null) yield break;

            Color startCol = fadeOverlay.color;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(startCol.a, targetAlpha, Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration)));
                fadeOverlay.color = new Color(0f, 0f, 0f, a);
                yield return null;
            }
            fadeOverlay.color = new Color(0f, 0f, 0f, targetAlpha);
        }
    }
}
