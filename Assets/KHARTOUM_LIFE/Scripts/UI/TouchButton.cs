using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using KhartoumLife.Core;

namespace KhartoumLife.UI
{
    public enum MobileActionType
    {
        Jump,
        SprintHold,
        Crouch,
        Interact
    }

    /// <summary>
    /// Reusable touchscreen button for Jump, Sprint (Hold), Crouch, and Interact.
    /// </summary>
    public class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileActionType actionType;
        [SerializeField] private Image targetGraphic;
        [SerializeField] private Color normalColor = new Color(0.1f, 0.1f, 0.12f, 0.65f);
        [SerializeField] private Color pressedColor = new Color(0.85f, 0.62f, 0.18f, 0.85f);
        [SerializeField] private float pressedScale = 0.92f;

        private int _activePointerId = -1;
        private Vector3 _defaultScale = Vector3.one;

        private void Awake()
        {
            _defaultScale = transform.localScale;
            if (targetGraphic == null) targetGraphic = GetComponent<Image>();
            if (targetGraphic != null) targetGraphic.color = normalColor;
        }

        public void Configure(MobileActionType type, Image graphic = null)
        {
            actionType = type;
            if (graphic != null) targetGraphic = graphic;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_activePointerId != -1) return;
            _activePointerId = eventData.pointerId;

            transform.localScale = _defaultScale * pressedScale;
            if (targetGraphic != null) targetGraphic.color = pressedColor;

            var input = MobileInputProvider.Instance;
            if (input == null) return;

            switch (actionType)
            {
                case MobileActionType.Jump:
                    input.TriggerTouchJump();
                    break;
                case MobileActionType.SprintHold:
                    input.SetTouchSprint(true);
                    break;
                case MobileActionType.Crouch:
                    input.TriggerTouchCrouch();
                    break;
                case MobileActionType.Interact:
                    input.TriggerTouchInteract();
                    break;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != _activePointerId) return;
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            _activePointerId = -1;
            transform.localScale = _defaultScale;
            if (targetGraphic != null) targetGraphic.color = normalColor;

            if (actionType == MobileActionType.SprintHold && MobileInputProvider.Instance != null)
            {
                MobileInputProvider.Instance.SetTouchSprint(false);
            }
        }
    }
}
