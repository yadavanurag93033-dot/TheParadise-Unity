using UnityEngine;

namespace TheParadise.Player
{
    /// <summary>
    /// Smooth third-person follow camera for Anurag with touch-swipe orbiting
    /// and SphereCast collision avoidance against buildings and walls.
    /// </summary>
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [Header("Target & Input")]
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInputState inputState;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.75f, 0f);

        [Header("Orbit Settings")]
        [SerializeField] private float defaultDistance = 5.2f;
        [SerializeField] private float minDistance = 1.4f;
        [SerializeField] private float lookSensitivityX = 0.22f;
        [SerializeField] private float lookSensitivityY = 0.16f;
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch = 62f;

        [Header("Smoothing & Collision")]
        [SerializeField] private float positionSmoothSpeed = 14f;
        [SerializeField] private float collisionRadius = 0.32f;
        [SerializeField] private float collisionBuffer = 0.2f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private float _yaw;
        private float _pitch = 16f;
        private float _currentDistance;
        private Vector3 _smoothedPivot;

        private void Start()
        {
            _currentDistance = defaultDistance;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedPivot = target.position + pivotOffset;
            }
        }

        public void SetTarget(Transform followTarget, PlayerInputState input)
        {
            target = followTarget;
            inputState = input;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedPivot = target.position + pivotOffset;
            }
        }

        private void LateUpdate()
        {
            if (target == null || Time.timeScale <= 0.001f)
                return;

            if (inputState != null)
            {
                Vector2 look = inputState.LookDelta;
                _yaw += look.x * lookSensitivityX;
                _pitch = Mathf.Clamp(_pitch - look.y * lookSensitivityY, minPitch, maxPitch);
            }

            Vector3 desiredPivot = target.position + pivotOffset;
            _smoothedPivot = Vector3.Lerp(_smoothedPivot, desiredPivot, 1f - Mathf.Exp(-positionSmoothSpeed * Time.deltaTime));

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredOffset = rotation * new Vector3(0f, 0f, -defaultDistance);
            float targetDist = defaultDistance;

            // Prevent clipping through Aurelia Bay buildings and roads
            if (Physics.SphereCast(
                _smoothedPivot,
                collisionRadius,
                desiredOffset.normalized,
                out RaycastHit hit,
                defaultDistance,
                collisionLayers,
                QueryTriggerInteraction.Ignore))
            {
                if (!hit.transform.IsChildOf(target))
                {
                    targetDist = Mathf.Clamp(hit.distance - collisionBuffer, minDistance, defaultDistance);
                }
            }

            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, 1f - Mathf.Exp(-18f * Time.deltaTime));
            transform.position = _smoothedPivot + rotation * new Vector3(0f, 0f, -_currentDistance);
            transform.LookAt(_smoothedPivot);
        }
    }
}
