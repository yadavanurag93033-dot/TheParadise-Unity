using UnityEngine;
using UnityEngine.InputSystem;

namespace TheParadise.Vehicles
{
    /// <summary>
    /// Unifies mobile touch driving pedals/steering with Editor keyboard driving controls.
    /// </summary>
    public class VehicleInputState : MonoBehaviour
    {
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steer { get; private set; }
        public bool ExitPressed { get; private set; }

        private bool _touchAccel;
        private bool _touchBrake;
        private bool _touchSteerLeft;
        private bool _touchSteerRight;
        private bool _touchExitQueued;

        public void SetTouchAccelerate(bool held) => _touchAccel = held;
        public void SetTouchBrake(bool held) => _touchBrake = held;
        public void SetTouchSteerLeft(bool held) => _touchSteerLeft = held;
        public void SetTouchSteerRight(bool held) => _touchSteerRight = held;
        public void QueueTouchExit() => _touchExitQueued = true;

        public void ClearAllInputs()
        {
            _touchAccel = false;
            _touchBrake = false;
            _touchSteerLeft = false;
            _touchSteerRight = false;
            _touchExitQueued = false;
            Throttle = 0f;
            Brake = 0f;
            Steer = 0f;
            ExitPressed = false;
        }

        private void Update()
        {
            float kbThrottle = 0f;
            float kbBrake = 0f;
            float kbSteer = 0f;
            bool kbExit = false;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) kbThrottle = 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) kbBrake = 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) kbSteer -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) kbSteer += 1f;
                kbExit = Keyboard.current.fKey.wasPressedThisFrame || Keyboard.current.eKey.wasPressedThisFrame;
            }

            float touchSteer = 0f;
            if (_touchSteerLeft) touchSteer -= 1f;
            if (_touchSteerRight) touchSteer += 1f;

            Throttle = _touchAccel ? 1f : kbThrottle;
            Brake = _touchBrake ? 1f : kbBrake;
            Steer = Mathf.Abs(touchSteer) > 0.01f ? touchSteer : kbSteer;
            ExitPressed = _touchExitQueued || kbExit;
            _touchExitQueued = false;
        }
    }
}
