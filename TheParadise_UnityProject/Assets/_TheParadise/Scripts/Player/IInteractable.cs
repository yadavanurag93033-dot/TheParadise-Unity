using UnityEngine;

namespace TheParadise.Player
{
    /// <summary>
    /// Reusable interaction contract for vehicles (v0.3), NPCs (v0.5),
    /// shops, doors, and mission pickups (v0.6).
    /// </summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }
        Transform InteractionTransform { get; }
        bool CanInteract(GameObject interactor);
        void Interact(GameObject interactor);
    }
}
