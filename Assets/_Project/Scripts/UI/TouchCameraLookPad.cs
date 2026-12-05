using UnityEngine;
using UnityEngine.EventSystems;
using WildLife.Player;

namespace WildLife.UI
{
    /// <summary>
    /// Right-half screen touch pad for smooth 3rd/1st person camera rotation on Android devices.
    /// </summary>
    public class TouchCameraLookPad : MonoBehaviour, IDragHandler
    {
        public PlayerCameraRig CameraRig;
        public float Sensitivity = 0.22f;

        public void OnDrag(PointerEventData eventData)
        {
            if (CameraRig == null) return;
            CameraRig.AddLookDelta(eventData.delta.x * Sensitivity, eventData.delta.y * Sensitivity);
        }
    }
}
