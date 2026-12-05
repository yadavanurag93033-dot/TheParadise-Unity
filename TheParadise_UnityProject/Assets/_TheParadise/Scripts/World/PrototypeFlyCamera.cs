using UnityEngine;
using UnityEngine.InputSystem;

namespace TheParadise.World
{
    /// <summary>
    /// Temporary v0.1 verification camera allowing touch-drag or mouse-orbit inspection
    /// of Aurelia Bay before the third-person player controller is added in v0.2.
    /// </summary>
    public class PrototypeFlyCamera : MonoBehaviour
    {
        [Header("Orbit & Pan Settings")]
        [SerializeField] private float orbitSpeed = 0.25f;
        [SerializeField] private float moveSpeed = 35f;
        [SerializeField] private float minHeight = 4f;
        [SerializeField] private float maxHeight = 140f;

        private float _yaw;
        private float _pitch = 28f;

        private void Start()
        {
            Vector3 euler = transform.eulerAngles;
            _yaw = euler.y;
            _pitch = Mathf.Clamp(euler.x, 5f, 80f);
        }

        private void Update()
        {
            HandleKeyboardMovement();
            HandlePointerLook();
        }

        private void HandleKeyboardMovement()
        {
            if (Keyboard.current == null) return;

            Vector3 dir = Vector3.zero;
            if (Keyboard.current.wKey.isPressed) dir += transform.forward;
            if (Keyboard.current.sKey.isPressed) dir -= transform.forward;
            if (Keyboard.current.dKey.isPressed) dir += transform.right;
            if (Keyboard.current.aKey.isPressed) dir -= transform.right;
            if (Keyboard.current.eKey.isPressed) dir += Vector3.up;
            if (Keyboard.current.qKey.isPressed) dir -= Vector3.up;

            if (dir.sqrMagnitude > 0.001f)
            {
                Vector3 nextPos = transform.position + dir.normalized * (moveSpeed * Time.deltaTime);
                nextPos.y = Mathf.Clamp(nextPos.y, minHeight, maxHeight);
                transform.position = nextPos;
            }
        }

        private void HandlePointerLook()
        {
            // Touch swipe look (mobile)
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                Vector2 delta = Touchscreen.current.primaryTouch.delta.ReadValue();
                ApplyLookDelta(delta);
                return;
            }

            // Mouse drag look (editor testing)
            if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                ApplyLookDelta(delta);
            }
        }

        private void ApplyLookDelta(Vector2 delta)
        {
            _yaw += delta.x * orbitSpeed;
            _pitch = Mathf.Clamp(_pitch - delta.y * orbitSpeed, 5f, 80f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }
    }
}
