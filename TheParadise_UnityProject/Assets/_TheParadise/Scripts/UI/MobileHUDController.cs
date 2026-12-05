using UnityEngine;
using UnityEngine.UI;
using TheParadise.Player;
using TheParadise.Vehicles;
using TheParadise.World;

namespace TheParadise.UI
{
    /// <summary>
    /// Connects Android On-Foot Touch HUD and Driving Touch HUD to Anurag,
    /// PlayerVehicleBridge, and CityWorldManager.
    /// </summary>
    public class MobileHUDController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private PlayerInputState inputState;
        [SerializeField] private VehicleInputState vehicleInputState;
        [SerializeField] private PlayerVehicleBridge vehicleBridge;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private PlayerInteractionSystem interactionSystem;
        [SerializeField] private VirtualJoystick moveJoystick;
        [SerializeField] private PauseMenuController pauseMenu;

        [Header("Control Panels")]
        [SerializeField] private GameObject onFootPanel;
        [SerializeField] private GameObject drivingPanel;

        [Header("HUD Indicators")]
        [SerializeField] private Text districtLabel;
        [SerializeField] private Text interactButtonLabel;
        [SerializeField] private GameObject interactButtonRoot;
        [SerializeField] private Text speedometerLabel;

        private bool _sprintToggleActive;
        private float _districtCheckTimer;

        private void OnEnable()
        {
            if (interactionSystem != null)
                interactionSystem.OnTargetChanged += HandleInteractTargetChanged;

            if (vehicleBridge != null)
                vehicleBridge.OnVehicleStateChanged += HandleVehicleStateChanged;
        }

        private void OnDisable()
        {
            if (interactionSystem != null)
                interactionSystem.OnTargetChanged -= HandleInteractTargetChanged;

            if (vehicleBridge != null)
                vehicleBridge.OnVehicleStateChanged -= HandleVehicleStateChanged;
        }

        private void Start()
        {
            HandleInteractTargetChanged(interactionSystem != null ? interactionSystem.CurrentTarget : null);
            HandleVehicleStateChanged(vehicleBridge != null ? vehicleBridge.CurrentVehicle : null);
        }

        private void Update()
        {
            bool driving = vehicleBridge != null && vehicleBridge.IsDriving;

            if (!driving && inputState != null && moveJoystick != null)
            {
                inputState.SetTouchMove(moveJoystick.InputVector);
                inputState.SetTouchSprint(_sprintToggleActive);
            }

            if (driving && speedometerLabel != null && vehicleBridge.CurrentVehicle != null)
            {
                int kmh = Mathf.RoundToInt(vehicleBridge.CurrentVehicle.AbsSpeedKmh);
                speedometerLabel.text = $"{kmh} KM/H
{vehicleBridge.CurrentVehicle.Spec.displayName.ToUpper()}";
            }

            _districtCheckTimer += Time.deltaTime;
            if (_districtCheckTimer >= 0.4f && districtLabel != null && CityWorldManager.Instance != null)
            {
                _districtCheckTimer = 0f;
                Vector3 pos = driving && vehicleBridge.CurrentVehicle != null
                    ? vehicleBridge.CurrentVehicle.transform.position
                    : (playerTransform != null ? playerTransform.position : Vector3.zero);
                string district = CityWorldManager.Instance.GetDistrictNameAtPosition(pos);
                districtLabel.text = $"ANURAG  |  {district.ToUpper()}";
            }
        }

        // On-Foot Callbacks
        public void OnJumpButtonPressed() => inputState?.QueueTouchJump();
        public void OnSprintButtonClicked() => _sprintToggleActive = !_sprintToggleActive;
        public void OnInteractButtonPressed() => inputState?.QueueTouchInteract();
        public void OnPauseButtonPressed() => pauseMenu?.TogglePause();

        // Driving Callbacks
        public void OnGasHoldChanged(bool held) => vehicleInputState?.SetTouchAccelerate(held);
        public void OnBrakeHoldChanged(bool held) => vehicleInputState?.SetTouchBrake(held);
        public void OnSteerLeftHoldChanged(bool held) => vehicleInputState?.SetTouchSteerLeft(held);
        public void OnSteerRightHoldChanged(bool held) => vehicleInputState?.SetTouchSteerRight(held);
        public void OnExitVehiclePressed() => vehicleInputState?.QueueTouchExit();

        private void HandleInteractTargetChanged(IInteractable target)
        {
            if (interactButtonRoot != null)
                interactButtonRoot.SetActive(target != null);

            if (interactButtonLabel != null)
                interactButtonLabel.text = target != null ? target.InteractionPrompt : "INTERACT";
        }

        private void HandleVehicleStateChanged(VehicleController vehicle)
        {
            bool isDriving = vehicle != null;
            if (onFootPanel != null) onFootPanel.SetActive(!isDriving);
            if (drivingPanel != null) drivingPanel.SetActive(isDriving);
        }
    }
}
