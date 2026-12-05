using UnityEngine;
using TheParadise.Player;

namespace TheParadise.UI
{
    /// <summary>
    /// Controls the mobile Pause Menu overlay (Resume, Reset Position to Spawn).
    /// </summary>
    public class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private AnuragController playerController;

        public bool IsPaused { get; private set; }

        public void Configure(GameObject panel, AnuragController player)
        {
            pausePanel = panel;
            playerController = player;
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void TogglePause()
        {
            if (IsPaused) Resume();
            else Pause();
        }

        public void Pause()
        {
            IsPaused = true;
            Time.timeScale = 0f;
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void ResetPlayerPosition()
        {
            Resume();
            if (playerController != null)
            {
                playerController.ResetToSpawn();
            }
        }
    }
}
