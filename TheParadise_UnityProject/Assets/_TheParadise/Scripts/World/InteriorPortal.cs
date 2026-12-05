using UnityEngine;
using TheParadise.Player;

namespace TheParadise.World
{
    /// <summary>
    /// Zero-reload GTA-style interior entry/exit portal.
    /// Implements IInteractable so Anurag can smoothly enter and exit Safehouse,
    /// Garage, 24/7 Mini-Mart, and Neon Lounge with one tap.
    /// </summary>
    public class InteriorPortal : MonoBehaviour, IInteractable
    {
        [SerializeField] private string locationName = "Safehouse";
        [SerializeField] private bool isExitPortal;
        [SerializeField] private Transform destinationPoint;
        [SerializeField] private GameObject interiorRoomRoot;

        public string InteractionPrompt => isExitPortal
            ? $"BAHAR NIKLO ({locationName.ToUpper()})"
            : $"ANDAR JAO ({locationName.ToUpper()})";

        public Transform InteractionTransform => transform;

        public void Configure(string locName, bool isExit, Transform destination, GameObject roomRoot)
        {
            locationName = locName;
            isExitPortal = isExit;
            destinationPoint = destination;
            interiorRoomRoot = roomRoot;
        }

        public bool CanInteract(GameObject interactor)
        {
            return interactor != null && destinationPoint != null;
        }

        public void Interact(GameObject interactor)
        {
            if (destinationPoint == null || interactor == null) return;

            if (interiorRoomRoot != null)
            {
                interiorRoomRoot.SetActive(!isExitPortal);
            }

            CharacterController cc = interactor.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            interactor.transform.position = destinationPoint.position + Vector3.up * 0.2f;
            interactor.transform.rotation = destinationPoint.rotation;

            if (cc != null) cc.enabled = true;

            Debug.Log($"[THE PARADISE] Anurag {(isExitPortal ? "exited" : "entered")} {locationName}.");
        }
    }
}
