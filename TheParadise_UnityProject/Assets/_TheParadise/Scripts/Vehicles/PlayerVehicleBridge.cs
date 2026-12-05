using System;
using UnityEngine;
using TheParadise.Player;

namespace TheParadise.Vehicles
{
    /// <summary>
    /// Seamlessly transitions Anurag between On-Foot exploration and Vehicle driving,
    /// switching character controller, camera mode, and mobile HUD panels automatically.
    /// </summary>
    public class PlayerVehicleBridge : MonoBehaviour
    {
        [SerializeField] private AnuragController playerController;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private PlayerInputState playerInput;
        [SerializeField] private VehicleInputState vehicleInput;
        [SerializeField] private Transform playerVisualRoot;
        [SerializeField] private ThirdPersonCameraController onFootCamera;
        [SerializeField] private VehicleCameraController vehicleCamera;

        public VehicleController CurrentVehicle { get; private set; }
        public bool IsDriving => CurrentVehicle != null;

        public event Action<VehicleController> OnVehicleStateChanged;

        private void Awake()
        {
            if (playerController == null) playerController = GetComponent<AnuragController>();
            if (characterController == null) characterController = GetComponent<CharacterController>();
            if (playerInput == null) playerInput = GetComponent<PlayerInputState>();
            if (vehicleInput == null) vehicleInput = GetComponent<VehicleInputState>();
        }

        private void Update()
        {
            if (IsDriving && vehicleInput != null && vehicleInput.ExitPressed)
            {
                ExitVehicle();
            }
        }

        public void EnterVehicle(VehicleController vehicle)
        {
            if (vehicle == null || IsDriving) return;

            CurrentVehicle = vehicle;
            CurrentVehicle.SetDriverInput(vehicleInput);

            if (playerController != null) playerController.enabled = false;
            if (characterController != null) characterController.enabled = false;
            if (playerVisualRoot != null) playerVisualRoot.gameObject.SetActive(false);

            if (onFootCamera != null) onFootCamera.enabled = false;
            if (vehicleCamera != null)
            {
                vehicleCamera.SetVehicle(CurrentVehicle, playerInput);
                vehicleCamera.enabled = true;
            }

            OnVehicleStateChanged?.Invoke(CurrentVehicle);
        }

        public void ExitVehicle()
        {
            if (!IsDriving) return;

            VehicleController exiting = CurrentVehicle;
            exiting.SetDriverInput(null);
            if (vehicleInput != null) vehicleInput.ClearAllInputs();

            Vector3 safeExitPos = exiting.ExitPoint.position + Vector3.up * 0.4f;
            transform.position = safeExitPos;
            transform.rotation = Quaternion.Euler(0f, exiting.transform.eulerAngles.y, 0f);

            if (playerVisualRoot != null) playerVisualRoot.gameObject.SetActive(true);
            if (characterController != null) characterController.enabled = true;
            if (playerController != null) playerController.enabled = true;

            if (vehicleCamera != null)
            {
                vehicleCamera.SetVehicle(null, null);
                vehicleCamera.enabled = false;
            }

            if (onFootCamera != null) onFootCamera.enabled = true;

            CurrentVehicle = null;
            OnVehicleStateChanged?.Invoke(null);
        }
    }
}
