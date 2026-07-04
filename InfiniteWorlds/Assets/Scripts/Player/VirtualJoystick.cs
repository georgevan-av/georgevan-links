// Infinite Worlds - Joystick virtual para mobile (arrastar dentro da área).
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InfiniteWorlds.Player
{
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform knob;      // bolinha central
        public float radius = 80f;      // alcance em pixels do knob

        RectTransform _rect;

        void Awake()
        {
            _rect = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData e) => OnDrag(e);

        public void OnDrag(PointerEventData e)
        {
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_rect, e.position, e.pressEventCamera, out local))
                return;
            Vector2 clamped = Vector2.ClampMagnitude(local, radius);
            if (knob != null) knob.anchoredPosition = clamped;
            InputManager.JoystickInput = clamped / radius;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (knob != null) knob.anchoredPosition = Vector2.zero;
            InputManager.JoystickInput = Vector2.zero;
        }
    }
}
