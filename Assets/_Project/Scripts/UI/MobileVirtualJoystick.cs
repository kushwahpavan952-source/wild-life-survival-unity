using UnityEngine;
using UnityEngine.EventSystems;

namespace WildLife.UI
{
    /// <summary>
    /// Native Unity uGUI Virtual Joystick for Android touchscreen movement.
    /// </summary>
    public class MobileVirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform Background;
        public RectTransform Handle;
        public float MaxRadius = 65f;
        public Vector2 Value { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (Background == null || Handle == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(Background, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPos, MaxRadius);
                Handle.anchoredPosition = clamped;
                Value = clamped / MaxRadius;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (Handle != null) Handle.anchoredPosition = Vector2.zero;
        }
    }
}
