using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace TheParadise.UI
{
    /// <summary>
    /// Press-and-hold mobile touch button for smooth Gas, Brake, and Left/Right Steering.
    /// </summary>
    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public UnityEvent<bool> onHoldStateChanged = new UnityEvent<bool>();
        private bool _isHeld;

        public void OnPointerDown(PointerEventData eventData)
        {
            SetHeld(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            SetHeld(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (_isHeld) SetHeld(false);
        }

        private void OnDisable()
        {
            if (_isHeld) SetHeld(false);
        }

        private void SetHeld(bool held)
        {
            if (_isHeld == held) return;
            _isHeld = held;
            onHoldStateChanged?.Invoke(_isHeld);
        }
    }
}
