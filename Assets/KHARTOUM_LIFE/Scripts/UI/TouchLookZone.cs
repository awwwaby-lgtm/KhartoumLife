using UnityEngine;
using UnityEngine.EventSystems;
using KhartoumLife.Core;

namespace KhartoumLife.UI
{
    /// <summary>
    /// Multi-touch safe right-side touch area for third-person camera orbit.
    /// </summary>
    public class TouchLookZone : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private float touchSensitivityMultiplier = 1.0f;

        private int _activePointerId = -1;

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1) return;
            _activePointerId = eventData.pointerId;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            if (MobileInputProvider.Instance != null)
            {
                MobileInputProvider.Instance.AddTouchLookDelta(eventData.delta * touchSensitivityMultiplier);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _activePointerId)
            {
                _activePointerId = -1;
            }
        }

        private void OnDisable()
        {
            _activePointerId = -1;
        }
    }
}
