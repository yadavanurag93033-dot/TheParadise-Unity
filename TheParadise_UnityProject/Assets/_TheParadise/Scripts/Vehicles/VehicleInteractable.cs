using UnityEngine;
using TheParadise.Player;

namespace TheParadise.Vehicles
{
    /// <summary>
    /// Allows Anurag to enter any Car or Motorcycle via the v0.2 PlayerInteractionSystem.
    /// </summary>
    [RequireComponent(typeof(VehicleController))]
    public class VehicleInteractable : MonoBehaviour, IInteractable
    {
        private VehicleController _vehicle;

        public string InteractionPrompt => _vehicle != null && _vehicle.Spec.isMotorcycle
            ? $"BIKE CHALAO ({_vehicle.Spec.displayName})"
            : $"GAADI CHALAO ({(_vehicle != null ? _vehicle.Spec.displayName : "Vehicle")})";

        public Transform InteractionTransform => transform;

        private void Awake()
        {
            _vehicle = GetComponent<VehicleController>();
        }

        public bool CanInteract(GameObject interactor)
        {
            if (_vehicle == null || _vehicle.IsDriven || interactor == null)
                return false;

            PlayerVehicleBridge bridge = interactor.GetComponent<PlayerVehicleBridge>();
            return bridge != null && !bridge.IsDriving;
        }

        public void Interact(GameObject interactor)
        {
            PlayerVehicleBridge bridge = interactor.GetComponent<PlayerVehicleBridge>();
            if (bridge != null && _vehicle != null)
            {
                bridge.EnterVehicle(_vehicle);
            }
        }
    }
}
