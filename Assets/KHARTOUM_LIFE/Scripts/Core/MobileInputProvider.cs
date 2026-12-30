using UnityEngine;
using UnityEngine.InputSystem;

namespace KhartoumLife.Core
{
    /// <summary>
    /// Unified input provider for KHARTOUM LIFE.
    /// Merges Android touchscreen controls (VirtualJoystick, TouchLookZone, TouchButtons)
    /// with Unity Editor / Desktop keyboard & mouse fallback for rapid testing.
    /// </summary>
    public class MobileInputProvider : MonoBehaviour
    {
        public static MobileInputProvider Instance { get; private set; }

        [Header("Editor / Desktop Fallback")]
        [SerializeField] private bool enableKeyboardMouseFallback = true;
        [SerializeField] private float mouseLookSensitivity = 0.15f;

        // Touch inputs pushed by UI controls
        private Vector2 _touchMove;
        private Vector2 _touchLookDelta;
        private bool _touchSprintHeld;
        private bool _touchJumpQueued;
        private bool _touchCrouchQueued;
        private bool _touchInteractQueued;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookDelta { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool JumpPressedThisFrame { get; private set; }
        public bool CrouchPressedThisFrame { get; private set; }
        public bool InteractPressedThisFrame { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            Vector2 move = _touchMove;
            Vector2 look = _touchLookDelta;
            bool sprint = _touchSprintHeld;
            bool jump = _touchJumpQueued;
            bool crouch = _touchCrouchQueued;
            bool interact = _touchInteractQueued;

            if (enableKeyboardMouseFallback)
            {
                ReadKeyboardAndMouseFallback(ref move, ref look, ref sprint, ref jump, ref crouch, ref interact);
            }

            // Clamp move magnitude to 1 so diagonal keyboard input isn't faster
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            MoveInput = move;
            LookDelta = look;
            SprintHeld = sprint;
            JumpPressedThisFrame = jump;
            CrouchPressedThisFrame = crouch;
            InteractPressedThisFrame = interact;

            // Consume single-frame touch events & per-frame look delta
            _touchLookDelta = Vector2.zero;
            _touchJumpQueued = false;
            _touchCrouchQueued = false;
            _touchInteractQueued = false;
        }

        private void ReadKeyboardAndMouseFallback(
            ref Vector2 move,
            ref Vector2 look,
            ref bool sprint,
            ref bool jump,
            ref bool crouch,
            ref bool interact)
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                Vector2 kbMove = Vector2.zero;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) kbMove.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) kbMove.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) kbMove.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) kbMove.x -= 1f;

                if (kbMove.sqrMagnitude > 0.001f)
                {
                    move = kbMove;
                }

                if (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed)
                {
                    sprint = true;
                }

                if (keyboard.spaceKey.wasPressedThisFrame)
                {
                    jump = true;
                }

                if (keyboard.cKey.wasPressedThisFrame || keyboard.leftCtrlKey.wasPressedThisFrame)
                {
                    crouch = true;
                }

                if (keyboard.eKey.wasPressedThisFrame || keyboard.fKey.wasPressedThisFrame)
                {
                    interact = true;
                }
            }

            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 mouseDelta = mouse.delta.ReadValue() * mouseLookSensitivity;
                look += mouseDelta;
            }
        }

        public void SetTouchMove(Vector2 move) => _touchMove = move;
        public void AddTouchLookDelta(Vector2 delta) => _touchLookDelta += delta;
        public void SetTouchSprint(bool isHeld) => _touchSprintHeld = isHeld;
        public void TriggerTouchJump() => _touchJumpQueued = true;
        public void TriggerTouchCrouch() => _touchCrouchQueued = true;
        public void TriggerTouchInteract() => _touchInteractQueued = true;
    }
}
