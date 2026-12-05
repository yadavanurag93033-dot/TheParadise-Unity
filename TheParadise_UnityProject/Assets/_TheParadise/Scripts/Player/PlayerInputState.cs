using UnityEngine;
using UnityEngine.InputSystem;

namespace TheParadise.Player
{
    /// <summary>
    /// Unifies Android mobile touch HUD inputs with Editor keyboard/mouse inputs
    /// so AnuragController and ThirdPersonCameraController stay clean and decoupled.
    /// </summary>
    public class PlayerInputState : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        private Vector2 _touchMove;
        private Vector2 _touchLookBuffer;
        private bool _touchSprint;
        private bool _touchJumpQueued;
        private bool _touchInteractQueued;

        public void SetTouchMove(Vector2 input)
        {
            _touchMove = Vector2.ClampMagnitude(input, 1f);
        }

        public void AddTouchLookDelta(Vector2 delta)
        {
            _touchLookBuffer += delta;
        }

        public void SetTouchSprint(bool isHeld)
        {
            _touchSprint = isHeld;
        }

        public void QueueTouchJump()
        {
            _touchJumpQueued = true;
        }

        public void QueueTouchInteract()
        {
            _touchInteractQueued = true;
        }

        private void Update()
        {
            // Combine touch joystick with optional keyboard WASD for Editor testing
            Vector2 kbMove = Vector2.zero;
            bool kbSprint = false;
            bool kbJump = false;
            bool kbInteract = false;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) kbMove.y += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) kbMove.y -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) kbMove.x += 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) kbMove.x -= 1f;

                kbSprint = Keyboard.current.leftShiftKey.isPressed;
                kbJump = Keyboard.current.spaceKey.wasPressedThisFrame;
                kbInteract = Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.fKey.wasPressedThisFrame;
            }

            MoveInput = _touchMove.sqrMagnitude > 0.001f ? _touchMove : Vector2.ClampMagnitude(kbMove, 1f);
            SprintHeld = _touchSprint || kbSprint;
            JumpPressed = _touchJumpQueued || kbJump;
            InteractPressed = _touchInteractQueued || kbInteract;

            // Combine touch swipe look with right-mouse drag in Editor
            Vector2 mouseLook = Vector2.zero;
            if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                mouseLook = Mouse.current.delta.ReadValue();
            }

            LookDelta = _touchLookBuffer + mouseLook;

            // Clear one-frame queues
            _touchLookBuffer = Vector2.zero;
            _touchJumpQueued = false;
            _touchInteractQueued = false;
        }
    }
}
