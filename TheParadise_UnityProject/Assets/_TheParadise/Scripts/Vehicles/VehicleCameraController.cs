using UnityEngine;
using TheParadise.Player;

namespace TheParadise.Vehicles
{
    /// <summary>
    /// Dynamic chase camera for Cars and Motorcycles with speed pull-back,
    /// smooth alignment behind the vehicle, and wall collision avoidance.
    /// </summary>
    public class VehicleCameraController : MonoBehaviour
    {
        [Header("Follow Settings")]
        [SerializeField] private float baseDistance = 6.8f;
        [SerializeField] private float maxSpeedExtraDistance = 1.8f;
        [SerializeField] private float heightOffset = 2.6f;
        [SerializeField] private float followStiffness = 7.5f;
        [SerializeField] private float lookAheadHeight = 1.2f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private VehicleController _targetVehicle;
        private PlayerInputState _lookInput;
        private float _orbitYawOffset;

        public void SetVehicle(VehicleController vehicle, PlayerInputState lookSource)
        {
            _targetVehicle = vehicle;
            _lookInput = lookSource;
            _orbitYawOffset = 0f;
        }

        private void LateUpdate()
        {
            if (_targetVehicle == null || Time.timeScale <= 0.001f)
                return;

            if (_lookInput != null && Mathf.Abs(_lookInput.LookDelta.x) > 0.1f)
            {
                _orbitYawOffset += _lookInput.LookDelta.x * 0.22f;
            }
            else if (_targetVehicle.AbsSpeedKmh > 10f)
            {
                // Auto-recenter behind vehicle while driving
                _orbitYawOffset = Mathf.LerpAngle(_orbitYawOffset, 0f, Time.deltaTime * 2.5f);
            }

            float speedRatio = Mathf.Clamp01(_targetVehicle.AbsSpeedKmh / 160f);
            float dist = (_targetVehicle.Spec.isMotorcycle ? baseDistance * 0.78f : baseDistance) + speedRatio * maxSpeedExtraDistance;
            float yaw = _targetVehicle.transform.eulerAngles.y + _orbitYawOffset;

            Vector3 pivot = _targetVehicle.transform.position + Vector3.up * lookAheadHeight;
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f);
            Vector3 desiredPos = pivot - (rot * Vector3.forward) * dist + Vector3.up * heightOffset;

            Vector3 dir = desiredPos - pivot;
            float dirMag = dir.magnitude;
            if (Physics.SphereCast(pivot, 0.35f, dir.normalized, out RaycastHit hit, dirMag, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(_targetVehicle.transform))
                {
                    desiredPos = pivot + dir.normalized * Mathf.Max(2.0f, hit.distance - 0.25f);
                }
            }

            transform.position = Vector3.Lerp(transform.position, desiredPos, 1f - Mathf.Exp(-followStiffness * Time.deltaTime));
            transform.LookAt(pivot);
        }
    }
}
