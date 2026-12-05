using UnityEngine;

namespace TheParadise.Player
{
    /// <summary>
    /// Third-person character controller for Anurag.
    /// Provides smooth camera-relative walking, powerful sprinting, responsive jumping
    /// with coyote time, and clean rotation tailored for Android touch joysticks.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class AnuragController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInputState inputState;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform visualRoot;

        [Header("Movement Speeds (m/s)")]
        [SerializeField] private float walkSpeed = 4.2f;
        [SerializeField] private float runSpeed = 8.4f;
        [SerializeField] private float acceleration = 14f;
        [SerializeField] private float rotationSmoothTime = 0.10f;

        [Header("Jump & Gravity")]
        [SerializeField] private float jumpHeight = 1.65f;
        [SerializeField] private float gravity = -24f;
        [SerializeField] private float coyoteTime = 0.14f;

        private CharacterController _controller;
        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private float _turnSmoothVelocity;
        private float _coyoteTimer;
        private Vector3 _initialSpawnPosition;

        public float CurrentPlanarSpeed => _horizontalVelocity.magnitude;
        public float NormalizedSpeed => Mathf.Clamp01(CurrentPlanarSpeed / Mathf.Max(0.1f, runSpeed));
        public bool IsGrounded => _controller != null && _controller.isGrounded;
        public bool IsSprinting { get; private set; }
        public bool JustJumped { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (inputState == null)
            {
                inputState = GetComponent<PlayerInputState>();
            }

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            _initialSpawnPosition = transform.position;
        }

        public void SetReferences(PlayerInputState input, Transform cam, Transform visual)
        {
            inputState = input;
            cameraTransform = cam;
            visualRoot = visual;
        }

        public void ResetToSpawn()
        {
            if (_controller == null) return;
            _controller.enabled = false;
            transform.position = _initialSpawnPosition;
            _horizontalVelocity = Vector3.zero;
            _verticalVelocity = 0f;
            _controller.enabled = true;
        }

        private void Update()
        {
            if (inputState == null || Time.timeScale <= 0.001f)
                return;

            JustJumped = false;
            HandleGroundedState();
            HandleMovement();
            HandleJumpAndGravity();

            Vector3 finalVelocity = _horizontalVelocity + Vector3.up * _verticalVelocity;
            _controller.Move(finalVelocity * Time.deltaTime);
        }

        private void HandleGroundedState()
        {
            if (_controller.isGrounded)
            {
                _coyoteTimer = coyoteTime;
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2.5f;
                }
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }
        }

        private void HandleMovement()
        {
            Vector2 move = inputState.MoveInput;
            float inputMag = Mathf.Clamp01(move.magnitude);

            IsSprinting = inputState.SprintHeld && inputMag > 0.25f;
            float targetSpeed = inputMag > 0.05f ? (IsSprinting ? runSpeed : walkSpeed) * inputMag : 0f;

            Vector3 desiredDir = Vector3.zero;
            if (inputMag > 0.05f)
            {
                float camYaw = cameraTransform != null ? cameraTransform.eulerAngles.y : transform.eulerAngles.y;
                float targetAngle = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg + camYaw;
                float smoothAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y,
                    targetAngle,
                    ref _turnSmoothVelocity,
                    rotationSmoothTime
                );

                transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
                desiredDir = (Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward).normalized;
            }

            Vector3 targetHorizontal = desiredDir * targetSpeed;
            _horizontalVelocity = Vector3.MoveTowards(
                _horizontalVelocity,
                targetHorizontal,
                acceleration * Time.deltaTime
            );
        }

        private void HandleJumpAndGravity()
        {
            if (inputState.JumpPressed && _coyoteTimer > 0f)
            {
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                _coyoteTimer = 0f;
                JustJumped = true;
            }

            _verticalVelocity += gravity * Time.deltaTime;
        }
    }
}
