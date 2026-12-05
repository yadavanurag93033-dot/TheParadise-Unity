using UnityEngine;
using UnityEngine.EventSystems;
using TheParadise.Player;

namespace TheParadise.UI
{
    /// <summary>
    /// Right-screen transparent touch area that feeds swipe deltas into PlayerInputState
    /// for smooth camera rotation without interfering with the left joystick or buttons.
    /// </summary>
    public class TouchCameraPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private PlayerInputState inputState;
        [SerializeField] private float touchSensitivity = 1.15f;

        private int _activePointerId = -1;

        public void SetInputState(PlayerInputState state)
        {
            inputState = state;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId == -1)
            {
                _activePointerId = eventData.pointerId;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId || inputState == null)
                return;

            inputState.AddTouchLookDelta(eventData.delta * touchSensitivity);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                _activePointerId = -1;
            }
        }
    }
}
