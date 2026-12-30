using UnityEngine;
using UnityEngine.EventSystems;
using KhartoumLife.Core;

namespace KhartoumLife.UI
{
    /// <summary>
    /// Multi-touch safe virtual joystick for left-side Android movement control.
    /// </summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("UI References")]
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;

        [Header("Tuning")]
        [SerializeField] private float handleRange = 70f;
        [SerializeField] private float deadZone = 0.08f;

        private int _activePointerId = -1;
        private Vector2 _inputVector;

        public Vector2 Value => _inputVector;

        private void Awake()
        {
            if (background == null) background = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1) return;
            _activePointerId = eventData.pointerId;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId || background == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            {
                Vector2 clamped = Vector2.ClampMagnitude(localPoint, handleRange);
                Vector2 normalized = clamped / handleRange;

                if (normalized.magnitude < deadZone)
                {
                    _inputVector = Vector2.zero;
                    if (handle != null) handle.anchoredPosition = Vector2.zero;
                }
                else
                {
                    _inputVector = normalized;
                    if (handle != null) handle.anchoredPosition = clamped;
                }

                if (MobileInputProvider.Instance != null)
                {
                    MobileInputProvider.Instance.SetTouchMove(_inputVector);
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            ResetJoystick();
        }

        private void OnDisable()
        {
            ResetJoystick();
        }

        public void ResetJoystick()
        {
            _activePointerId = -1;
            _inputVector = Vector2.zero;
            if (handle != null) handle.anchoredPosition = Vector2.zero;
            if (MobileInputProvider.Instance != null)
            {
                MobileInputProvider.Instance.SetTouchMove(Vector2.zero);
            }
        }
    }
}
