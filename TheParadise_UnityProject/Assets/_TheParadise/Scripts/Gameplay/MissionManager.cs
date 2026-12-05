using System;
using UnityEngine;
using TheParadise.UI;

namespace TheParadise.Gameplay
{
    /// <summary>
    /// Orchestrates Main Story Missions (Anurag vs Maya 'Phantom' Sen) and Side Missions,
    /// spawning checkpoints, triggering Hindi dialogue, awarding Cash/Respect, and auto-saving.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public static MissionManager Instance { get; private set; }

        [SerializeField] private MissionCheckpoint checkpointBeacon;

        private MissionDefinition[] _storyMissions;
        private MissionDefinition _sideMission;
        private MissionDefinition _activeMission;
        private int _currentStepIndex;

        public int CompletedStoryCount { get; private set; }
        public MissionDefinition ActiveMission => _activeMission;
        public string CurrentObjectiveText { get; private set; } = "Aurelia Bay explore karo ya Neon Lounge jao";

        public event Action<string> OnObjectiveChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(Vector3 centerAnchor, MissionCheckpoint beacon)
        {
            checkpointBeacon = beacon;
            _storyMissions = AureliaMissionCatalog.BuildStoryMissions(centerAnchor);
            _sideMission = AureliaMissionCatalog.BuildCoastalDashSideMission(centerAnchor);

            if (checkpointBeacon != null)
            {
                checkpointBeacon.OnCheckpointReached += HandleCheckpointReached;
                checkpointBeacon.Deactivate();
            }
        }

        private void Start()
        {
            // Automatically start Story Mission 1 on fresh session so player has an immediate goal
            if (_activeMission == null && _storyMissions != null && _storyMissions.Length > 0)
            {
                StartNextStoryMission();
            }
        }

        public void SetCompletedStoryCount(int count)
        {
            CompletedStoryCount = Mathf.Max(0, count);
        }

        public void StartNextStoryMission()
        {
            if (_storyMissions == null || CompletedStoryCount >= _storyMissions.Length)
            {
                StartSideMission();
                return;
            }
            StartMission(_storyMissions[CompletedStoryCount]);
        }

        public void StartSideMission()
        {
            if (_sideMission != null)
            {
                StartMission(_sideMission);
            }
        }

        private void StartMission(MissionDefinition mission)
        {
            _activeMission = mission;
            _currentStepIndex = 0;
            ActivateCurrentStep();

            if (SubtitleUI.Instance != null)
            {
                SubtitleUI.Instance.ShowHindiLine("MISSION START", $"{mission.titleHindi} shuru ho gaya hai!", 3.5f);
            }
        }

        private void ActivateCurrentStep()
        {
            if (_activeMission == null || _currentStepIndex >= _activeMission.steps.Length) return;

            MissionStep step = _activeMission.steps[_currentStepIndex];
            CurrentObjectiveText = $"{_activeMission.titleHindi}: {step.objectiveHindi}";
            OnObjectiveChanged?.Invoke(CurrentObjectiveText);

            if (checkpointBeacon != null)
            {
                checkpointBeacon.ActivateAt(step.checkpointPosition);
            }
        }

        private void HandleCheckpointReached()
        {
            if (_activeMission == null) return;

            MissionStep step = _activeMission.steps[_currentStepIndex];
            if (SubtitleUI.Instance != null && !string.IsNullOrEmpty(step.hindiDialogueOnReach))
            {
                SubtitleUI.Instance.ShowHindiLine(step.speakerName, step.hindiDialogueOnReach, 4.8f);
            }

            if (step.triggerWantedStars > 0 && PoliceWantedSystem.Instance != null)
            {
                PoliceWantedSystem.Instance.SetWantedLevel(step.triggerWantedStars);
            }

            _currentStepIndex++;
            if (_currentStepIndex < _activeMission.steps.Length)
            {
                ActivateCurrentStep();
            }
            else
            {
                CompleteActiveMission();
            }
        }

        private void CompleteActiveMission()
        {
            MissionDefinition finished = _activeMission;
            _activeMission = null;
            if (checkpointBeacon != null) checkpointBeacon.Deactivate();

            if (!finished.isSideMission)
            {
                CompletedStoryCount++;
            }

            if (EconomyInventoryManager.Instance != null)
            {
                EconomyInventoryManager.Instance.AddReward(finished.rewardCash, finished.rewardRespect);
            }

            if (PoliceWantedSystem.Instance != null)
            {
                PoliceWantedSystem.Instance.ClearWantedLevel();
            }

            CurrentObjectiveText = $"Mission Complete (+Rs.{finished.rewardCash})! Agle mission ke liye Neon Lounge jao.";
            OnObjectiveChanged?.Invoke(CurrentObjectiveText);

            if (SaveLoadManager.Instance != null)
            {
                SaveLoadManager.Instance.SaveGame(false);
            }
        }
    }
}
