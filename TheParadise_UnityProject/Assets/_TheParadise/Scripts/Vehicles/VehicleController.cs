using UnityEngine;

namespace TheParadise.Vehicles
{
    /// <summary>
    /// Mobile-optimized 3D vehicle physics controller for both Cars and Motorcycles.
    /// Uses 4-point raycast suspension, speed-sensitive steering, reverse braking,
    /// lateral traction grip, wheel rotation, and dynamic motorcycle corner lean.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Vehicle Specification")]
        [SerializeField] private VehicleArchetype archetype = VehicleArchetype.MuscleCar;
        [SerializeField] private Transform chassisVisual;
        [SerializeField] private Transform[] wheelVisuals;
        [SerializeField] private Transform[] frontWheelPivots;
        [SerializeField] private Transform exitPoint;
        [SerializeField] private LayerMask groundLayers = ~0;

        private Rigidbody _rb;
        private VehicleSpec _spec;
        private VehicleInputState _activeInput;
        private Vector3[] _suspensionOffsets;
        private float _currentSteerVisual;
        private float _currentLeanAngle;
        private bool _isGrounded;

        public VehicleSpec Spec => _spec;
        public bool IsDriven => _activeInput != null;
        public float SpeedKmh => _rb != null ? Vector3.Dot(_rb.linearVelocity, transform.forward) * 3.6f : 0f;
        public float AbsSpeedKmh => Mathf.Abs(SpeedKmh);
        public Transform ExitPoint => exitPoint != null ? exitPoint : transform;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            ApplySpec(VehicleCatalog.GetSpec(archetype));
        }

        public void Initialize(VehicleArchetype type, Transform chassis, Transform[] wheels, Transform[] frontPivots, Transform exit)
        {
            archetype = type;
            chassisVisual = chassis;
            wheelVisuals = wheels;
            frontWheelPivots = frontPivots;
            exitPoint = exit;
            if (_rb == null) _rb = GetComponent<Rigidbody>();
            ApplySpec(VehicleCatalog.GetSpec(archetype));
        }

        private void ApplySpec(VehicleSpec spec)
        {
            _spec = spec;
            if (_rb != null)
            {
                _rb.mass = _spec.mass;
                _rb.linearDamping = 0.25f;
                _rb.angularDamping = 3.2f;
                _rb.centerOfMass = new Vector3(0f, -0.35f, 0f);
                _rb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            float halfW = _spec.bodySize.x * 0.44f;
            float halfL = _spec.bodySize.z * 0.38f;
            _suspensionOffsets = new[]
            {
                new Vector3(-halfW, 0.1f,  halfL),
                new Vector3( halfW, 0.1f,  halfL),
                new Vector3(-halfW, 0.1f, -halfL),
                new Vector3( halfW, 0.1f, -halfL)
            };
        }

        public void SetDriverInput(VehicleInputState input)
        {
            _activeInput = input;
        }

        private void FixedUpdate()
        {
            if (_rb == null) return;

            ApplySuspension();
            ApplyDriveAndSteering();
            StabilizeUpright();
        }

        private void Update()
        {
            UpdateVisuals();
        }

        private void ApplySuspension()
        {
            int groundedCount = 0;
            float restLen = Mathf.Max(0.2f, _spec.suspensionRestLength);

            for (int i = 0; i < _suspensionOffsets.Length; i++)
            {
                Vector3 origin = transform.TransformPoint(_suspensionOffsets[i]);
                if (Physics.Raycast(origin, -transform.up, out RaycastHit hit, restLen + 0.35f, groundLayers, QueryTriggerInteraction.Ignore))
                {
                    if (hit.transform.IsChildOf(transform)) continue;

                    groundedCount++;
                    float compression = Mathf.Clamp01(1f - (hit.distance / restLen));
                    Vector3 pointVel = _rb.GetPointVelocity(origin);
                    float upVel = Vector3.Dot(pointVel, transform.up);

                    float springForce = (compression * _spec.suspensionStiffness - upVel * _spec.suspensionDamping) * (_spec.mass * 0.25f);
                    _rb.AddForceAtPosition(transform.up * Mathf.Max(0f, springForce), origin, ForceMode.Force);
                }
            }

            _isGrounded = groundedCount >= 2;
        }

        private void ApplyDriveAndSteering()
        {
            float throttle = _activeInput != null ? _activeInput.Throttle : 0f;
            float brake = _activeInput != null ? _activeInput.Brake : 0f;
            float steer = _activeInput != null ? _activeInput.Steer : 0f;

            if (!_isGrounded) return;

            float forwardSpeedMs = Vector3.Dot(_rb.linearVelocity, transform.forward);
            float forwardKmh = forwardSpeedMs * 3.6f;

            // Acceleration
            if (throttle > 0.05f && forwardKmh < _spec.maxSpeedKmh)
            {
                _rb.AddForce(transform.forward * (throttle * _spec.accelerationForce), ForceMode.Acceleration);
            }

            // Braking or Reverse
            if (brake > 0.05f)
            {
                if (forwardKmh > 3f)
                {
                    _rb.AddForce(-transform.forward * (brake * _spec.brakeForce), ForceMode.Acceleration);
                }
                else if (forwardKmh > -_spec.reverseMaxSpeedKmh)
                {
                    _rb.AddForce(-transform.forward * (brake * _spec.accelerationForce * 0.55f), ForceMode.Acceleration);
                }
            }
            else if (throttle < 0.05f)
            {
                // Natural rolling resistance when coasting or parked
                float idleDrag = _activeInput == null ? 6.5f : 1.8f;
                _rb.AddForce(-transform.forward * (forwardSpeedMs * idleDrag), ForceMode.Acceleration);
            }

            // Lateral tire grip (prevents uncontrolled sliding)
            Vector3 rightVel = transform.right * Vector3.Dot(_rb.linearVelocity, transform.right);
            _rb.AddForce(-rightVel * 7.5f, ForceMode.Acceleration);

            // Speed-sensitive steering
            if (Mathf.Abs(forwardSpeedMs) > 0.4f && Mathf.Abs(steer) > 0.01f)
            {
                float dirSign = forwardSpeedMs >= 0f ? 1f : -1f;
                float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeedMs) / 7f);
                float highSpeedDamp = Mathf.Lerp(1f, 0.48f, Mathf.Clamp01(AbsSpeedKmh / _spec.maxSpeedKmh));
                float yawDelta = steer * dirSign * _spec.steerSpeedDeg * speedFactor * highSpeedDamp * Time.fixedDeltaTime;
                _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, yawDelta, 0f));
            }
        }

        private void StabilizeUpright()
        {
            // Keep cars and motorcycles from flipping awkwardly on mobile bumps
            Vector3 predictedUp = Quaternion.AngleAxis(_rb.angularVelocity.magnitude * Mathf.Rad2Deg * 0.25f, _rb.angularVelocity) * transform.up;
            Vector3 torqueVec = Vector3.Cross(predictedUp, Vector3.up);
            _rb.AddTorque(torqueVec * (_spec.mass * 4.5f), ForceMode.Force);
        }

        private void UpdateVisuals()
        {
            float steerInput = _activeInput != null ? _activeInput.Steer : 0f;
            float forwardMs = _rb != null ? Vector3.Dot(_rb.linearVelocity, transform.forward) : 0f;

            // Spin wheels visually
            if (wheelVisuals != null)
            {
                float spinDeg = (forwardMs / 0.36f) * Mathf.Rad2Deg * Time.deltaTime;
                for (int i = 0; i < wheelVisuals.Length; i++)
                {
                    if (wheelVisuals[i] != null)
                    {
                        wheelVisuals[i].Rotate(Vector3.right, spinDeg, Space.Self);
                    }
                }
            }

            // Turn front wheel pivots
            _currentSteerVisual = Mathf.Lerp(_currentSteerVisual, steerInput * 28f, Time.deltaTime * 10f);
            if (frontWheelPivots != null)
            {
                for (int i = 0; i < frontWheelPivots.Length; i++)
                {
                    if (frontWheelPivots[i] != null)
                    {
                        frontWheelPivots[i].localRotation = Quaternion.Euler(0f, _currentSteerVisual, 0f);
                    }
                }
            }

            // Motorcycle corner lean + subtle car body roll
            if (chassisVisual != null)
            {
                float speedNorm = Mathf.Clamp01(Mathf.Abs(forwardMs) / 14f);
                float targetLean = _spec.isMotorcycle
                    ? -steerInput * _spec.maxLeanAngle * speedNorm
                    : steerInput * 3.5f * speedNorm;

                _currentLeanAngle = Mathf.Lerp(_currentLeanAngle, targetLean, Time.deltaTime * 8f);
                chassisVisual.localRotation = Quaternion.Euler(0f, 0f, _currentLeanAngle);
            }
        }
    }
}
