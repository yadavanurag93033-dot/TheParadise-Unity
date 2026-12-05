using UnityEngine;
using UnityEngine.EventSystems;

namespace TheParadise.UI
{
    /// <summary>
    /// Responsive touchscreen virtual joystick for Android landscape gameplay.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField] private float handleRange = 70f;

        public Vector2 InputVector { get; private set; }

        public void Setup(RectTransform bg, RectTransform knob, float range = 70f)
        {
            background = bg;
            handle = knob;
            handleRange = range;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 localPoint))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);
                InputVector = clamped / Mathf.Max(1f, handleRange);

                if (handle != null)
                {
                    handle.anchoredPosition = clamped;
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            InputVector = Vector2.zero;
            if (handle != null)
            {
                handle.anchoredPosition = Vector2.zero;
            }
        }
    }
}
