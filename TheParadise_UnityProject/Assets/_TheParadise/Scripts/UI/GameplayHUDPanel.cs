using UnityEngine;
using UnityEngine.UI;
using TheParadise.Gameplay;

namespace TheParadise.UI
{
    /// <summary>
    /// Displays Cash (INR), Respect, Police Wanted Stars, and active Hindi Mission Objective.
    /// </summary>
    public class GameplayHUDPanel : MonoBehaviour
    {
        [SerializeField] private Text cashLabel;
        [SerializeField] private Text wantedStarsLabel;
        [SerializeField] private Text objectiveLabel;

        public void Configure(Text cashTxt, Text starsTxt, Text objTxt)
        {
            cashLabel = cashTxt;
            wantedStarsLabel = starsTxt;
            objectiveLabel = objTxt;
        }

        private void Start()
        {
            if (EconomyInventoryManager.Instance != null)
            {
                EconomyInventoryManager.Instance.OnEconomyChanged += HandleEconomyChanged;
                HandleEconomyChanged(EconomyInventoryManager.Instance.Cash, EconomyInventoryManager.Instance.Respect);
            }

            if (PoliceWantedSystem.Instance != null)
            {
                PoliceWantedSystem.Instance.OnWantedChanged += HandleWantedChanged;
                HandleWantedChanged(PoliceWantedSystem.Instance.WantedStars);
            }

            if (MissionManager.Instance != null)
            {
                MissionManager.Instance.OnObjectiveChanged += HandleObjectiveChanged;
                HandleObjectiveChanged(MissionManager.Instance.CurrentObjectiveText);
            }
        }

        private void OnDestroy()
        {
            if (EconomyInventoryManager.Instance != null)
                EconomyInventoryManager.Instance.OnEconomyChanged -= HandleEconomyChanged;
            if (PoliceWantedSystem.Instance != null)
                PoliceWantedSystem.Instance.OnWantedChanged -= HandleWantedChanged;
            if (MissionManager.Instance != null)
                MissionManager.Instance.OnObjectiveChanged -= HandleObjectiveChanged;
        }

        private void HandleEconomyChanged(int cash, int respect)
        {
            if (cashLabel != null) cashLabel.text = $"Rs. {cash:N0}  |  REP {respect}";
        }

        private void HandleWantedChanged(int stars)
        {
            if (wantedStarsLabel != null)
            {
                wantedStarsLabel.text = stars > 0 ? $"WANTED: {new string('*', stars)}" : "";
            }
        }

        private void HandleObjectiveChanged(string objText)
        {
            if (objectiveLabel != null) objectiveLabel.text = objText;
        }
    }
}
