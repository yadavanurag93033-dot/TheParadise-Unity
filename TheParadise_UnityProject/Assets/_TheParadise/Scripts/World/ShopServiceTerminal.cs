using UnityEngine;
using TheParadise.Gameplay;
using TheParadise.Player;
using TheParadise.UI;

namespace TheParadise.World
{
    public enum TerminalServiceType
    {
        SafehouseRest,
        MiniMartCounter,
        NeonLoungeHost,
        GarageCycleVehicle
    }

    /// <summary>
    /// Interactive station inside Aurelia Bay interiors hooked directly into v0.6
    /// Save/Load, Economy/Inventory, and Story/Side Mission systems.
    /// </summary>
    public class ShopServiceTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private TerminalServiceType serviceType;
        [SerializeField] private string promptHindi = "INTERACT";

        public string InteractionPrompt => promptHindi;
        public Transform InteractionTransform => transform;

        public void Configure(TerminalServiceType type, string prompt)
        {
            serviceType = type;
            promptHindi = prompt;
        }

        public bool CanInteract(GameObject interactor) => interactor != null;

        public void Interact(GameObject interactor)
        {
            switch (serviceType)
            {
                case TerminalServiceType.SafehouseRest:
                    if (SaveLoadManager.Instance != null) SaveLoadManager.Instance.SaveGame(true);
                    break;

                case TerminalServiceType.MiniMartCounter:
                    if (EconomyInventoryManager.Instance != null && EconomyInventoryManager.Instance.TrySpendCash(150))
                    {
                        EconomyInventoryManager.Instance.AddItem("energy_drink", 1);
                        int qty = EconomyInventoryManager.Instance.GetItemCount("energy_drink");
                        SubtitleUI.Instance?.ShowHindiLine("24/7 MINI-MART", $"Energy Drink kharid liya (Rs.150)! Inventory: {qty}", 3.5f);
                    }
                    else
                    {
                        SubtitleUI.Instance?.ShowHindiLine("24/7 MINI-MART", "Kaafi cash nahi hai! Missions karke cash kamao.", 3.0f);
                    }
                    break;

                case TerminalServiceType.NeonLoungeHost:
                    if (MissionManager.Instance != null) MissionManager.Instance.StartNextStoryMission();
                    break;

                case TerminalServiceType.GarageCycleVehicle:
                    SubtitleUI.Instance?.ShowHindiLine("AURELIA GARAGE", "Sabhi 7 Cars aur Bikes bahar parking bay mein ready hain, Anurag!", 3.5f);
                    break;
            }
        }
    }
}
