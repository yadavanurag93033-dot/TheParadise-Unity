using System.Collections;
using UnityEngine;
using TheParadise.Audio;
using TheParadise.Player;
using TheParadise.UI;

namespace TheParadise.Cinematics
{
    /// <summary>
    /// Orchestrates in-engine Hindi story cutscenes with smooth camera pans,
    /// widescreen letterbox bars, Hindi subtitles, voiceover playback, and Skip support.
    /// </summary>
    public class CinematicDirector : MonoBehaviour
    {
        public static CinematicDirector Instance { get; private set; }

        [SerializeField] private Transform playerTransform;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private ThirdPersonCameraController gameplayCamera;
        [SerializeField] private AnuragController playerController;
        [SerializeField] private GameObject onFootHudPanel;
        [SerializeField] private bool playIntroOnStart = true;

        private bool _isPlaying;
        private bool _skipRequested;

        public bool IsPlayingCutscene => _isPlaying;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Configure(
            Transform player,
            Camera cam,
            ThirdPersonCameraController gpCam,
            AnuragController pCtrl,
            GameObject hudPanel)
        {
            playerTransform = player;
            mainCamera = cam;
            gameplayCamera = gpCam;
            playerController = pCtrl;
            onFootHudPanel = hudPanel;
        }

        private void Start()
        {
            if (playIntroOnStart)
            {
                PlayOpeningCutscene();
            }
        }

        public void PlayOpeningCutscene()
        {
            if (_isPlaying) return;
            StartCoroutine(RunCutsceneRoutine(AureliaCutsceneLibrary.GetOpeningIntroShots()));
        }

        public void SkipActiveCutscene()
        {
            if (_isPlaying)
            {
                _skipRequested = true;
                ParadiseAudioManager.Instance?.PlayUIClick();
            }
        }

        private IEnumerator RunCutsceneRoutine(CutsceneShot[] shots)
        {
            if (shots == null || shots.Length == 0 || mainCamera == null || playerTransform == null)
                yield break;

            _isPlaying = true;
            _skipRequested = false;

            if (playerController != null) playerController.enabled = false;
            if (gameplayCamera != null) gameplayCamera.enabled = false;
            if (onFootHudPanel != null) onFootHudPanel.SetActive(false);

            SceneTransitionFader.Instance?.SetCinematicBars(true);
            if (SceneTransitionFader.Instance != null)
                yield return SceneTransitionFader.Instance.FadeTo(0f, 0.6f);

            for (int i = 0; i < shots.Length; i++)
            {
                if (_skipRequested) break;

                CutsceneShot shot = shots[i];
                SubtitleUI.Instance?.ShowHindiLine(shot.speakerName, shot.hindiDialogue, shot.durationSeconds);
                ParadiseAudioManager.Instance?.PlayHindiVoiceover(shot.voiceoverResourceKey);

                Vector3 anchor = playerTransform.position;
                Vector3 startPos = anchor + shot.cameraStartOffset;
                Vector3 endPos = anchor + shot.cameraEndOffset;
                Vector3 lookTarget = anchor + shot.lookOffset;

                float elapsed = 0f;
                while (elapsed < shot.durationSeconds && !_skipRequested)
                {
                    elapsed += Time.deltaTime;
                    float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(0.1f, shot.durationSeconds)));
                    mainCamera.transform.position = Vector3.Lerp(startPos, endPos, t);
                    mainCamera.transform.LookAt(lookTarget);
                    yield return null;
                }
            }

            if (SceneTransitionFader.Instance != null)
            {
                yield return SceneTransitionFader.Instance.FadeTo(1f, 0.35f);
                SceneTransitionFader.Instance.SetCinematicBars(false);
            }

            SubtitleUI.Instance?.HideImmediately();
            if (gameplayCamera != null) gameplayCamera.enabled = true;
            if (playerController != null) playerController.enabled = true;
            if (onFootHudPanel != null) onFootHudPanel.SetActive(true);

            if (SceneTransitionFader.Instance != null)
                yield return SceneTransitionFader.Instance.FadeTo(0f, 0.45f);

            _isPlaying = false;
        }
    }
}
