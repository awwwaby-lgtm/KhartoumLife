using UnityEngine;
using KhartoumLife.Core;

namespace KhartoumLife.Player
{
    /// <summary>
    /// Third-person character controller for KHARTOUM LIFE.
    /// Supports walking, running, sprinting, jumping, crouching, smooth camera-relative rotation,
    /// stamina management, and interactable detection.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Speeds (m/s)")]
        [SerializeField] private float walkSpeed = 2.2f;
        [SerializeField] private float runSpeed = 4.8f;
        [SerializeField] private float sprintSpeed = 7.4f;
        [SerializeField] private float crouchSpeed = 1.9f;
        [SerializeField] private float walkInputThreshold = 0.55f;
        [SerializeField] private float acceleration = 12f;
        [SerializeField] private float deceleration = 14f;

        [Header("Rotation & Camera")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        [Header("Jump & Gravity")]
        [SerializeField] private float jumpHeight = 1.35f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float groundCheckRadius = 0.25f;
        [SerializeField] private float groundCheckOffset = 0.12f;
        [SerializeField] private LayerMask groundLayers = ~0;

        [Header("Crouch")]
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float crouchHeight = 1.05f;
        [SerializeField] private float crouchTransitionSpeed = 10f;
        [SerializeField] private Transform visualRoot;

        [Header("Stamina")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float sprintStaminaDrain = 18f;
        [SerializeField] private float staminaRegenRate = 14f;
        [SerializeField] private float staminaRegenDelay = 1.0f;

        [Header("Interaction")]
        [SerializeField] private float interactRadius = 2.2f;
        [SerializeField] private LayerMask interactableLayers = ~0;

        [Header("Optional Animator")]
        [SerializeField] private Animator animator;

        private CharacterController _controller;
        private float _currentSpeed;
        private float _verticalVelocity;
        private float _rotationVelocity;
        private float _coyoteTimer;
        private float _staminaRegenTimer;
        private bool _isGrounded;
        private bool _isCrouching;

        private IInteractable _nearestInteractable;

        // Animator parameter hashes
        private static readonly int AnimSpeedHash = Animator.StringToHash("Speed");
        private static readonly int AnimGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int AnimCrouchHash = Animator.StringToHash("IsCrouching");
        private static readonly int AnimVertVelHash = Animator.StringToHash("VerticalVelocity");
        private static readonly int AnimJumpHash = Animator.StringToHash("Jump");

        public PlayerLocomotionState CurrentState { get; private set; } = PlayerLocomotionState.Idle;
        public float CurrentStamina { get; private set; }
        public float MaxStamina => maxStamina;
        public bool IsCrouching => _isCrouching;
        public bool IsGrounded => _isGrounded;
        public float NormalizedSpeed => sprintSpeed > 0f ? _currentSpeed / sprintSpeed : 0f;
        public IInteractable NearestInteractable => _nearestInteractable;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            CurrentStamina = maxStamina;

            if (cameraTransform == null && UnityEngine.Camera.main != null)
            {
                cameraTransform = UnityEngine.Camera.main.transform;
            }
        }

        private void Update()
        {
            var input = MobileInputProvider.Instance;
            if (input == null) return;

            CheckGround();
            HandleCrouch(input.CrouchPressedThisFrame);
            HandleMovement(input.MoveInput, input.SprintHeld);
            HandleJumpAndGravity(input.JumpPressedThisFrame);
            UpdateStamina(input.SprintHeld, input.MoveInput.sqrMagnitude > 0.01f);
            DetectInteractables(input.InteractPressedThisFrame);
            UpdateLocomotionState(input.MoveInput.magnitude, input.SprintHeld);
            UpdateAnimator();
        }

        private void CheckGround()
        {
            Vector3 spherePos = transform.position + Vector3.up * groundCheckOffset;
            _isGrounded = Physics.CheckSphere(spherePos, groundCheckRadius, groundLayers, QueryTriggerInteraction.Ignore)
                          || _controller.isGrounded;

            if (_isGrounded)
            {
                _coyoteTimer = coyoteTime;
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = -2f; // Keep firmly snapped to slopes
                }
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }
        }

        private void HandleCrouch(bool crouchPressed)
        {
            if (crouchPressed && _isGrounded)
            {
                if (!_isCrouching)
                {
                    _isCrouching = true;
                }
                else if (CanStandUp())
                {
                    _isCrouching = false;
                }
            }

            float targetHeight = _isCrouching ? crouchHeight : standingHeight;
            _controller.height = Mathf.Lerp(_controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
            _controller.center = new Vector3(0f, _controller.height * 0.5f, 0f);

            if (visualRoot != null)
            {
                float scaleY = _controller.height / standingHeight;
                Vector3 localScale = visualRoot.localScale;
                localScale.y = Mathf.Lerp(localScale.y, scaleY, Time.deltaTime * crouchTransitionSpeed);
                visualRoot.localScale = localScale;
            }
        }

        private bool CanStandUp()
        {
            float checkDistance = standingHeight - _controller.height;
            if (checkDistance <= 0.02f) return true;

            Vector3 origin = transform.position + Vector3.up * (_controller.height - _controller.radius);
            return !Physics.SphereCast(origin, _controller.radius * 0.9f, Vector3.up, out _, checkDistance, groundLayers, QueryTriggerInteraction.Ignore);
        }

        private void HandleMovement(Vector2 moveInput, bool sprintHeld)
        {
            float inputMagnitude = Mathf.Clamp01(moveInput.magnitude);

            float targetSpeed = 0f;
            if (inputMagnitude > 0.05f)
            {
                if (_isCrouching)
                {
                    targetSpeed = crouchSpeed * inputMagnitude;
                }
                else if (sprintHeld && CurrentStamina > 1f)
                {
                    targetSpeed = sprintSpeed;
                }
                else if (inputMagnitude < walkInputThreshold)
                {
                    targetSpeed = walkSpeed;
                }
                else
                {
                    targetSpeed = runSpeed * inputMagnitude;
                }
            }

            float rate = targetSpeed > _currentSpeed ? acceleration : deceleration;
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, rate * Time.deltaTime);

            Vector3 moveDirection = Vector3.zero;
            if (inputMagnitude > 0.05f)
            {
                float camYaw = cameraTransform != null ? cameraTransform.eulerAngles.y : transform.eulerAngles.y;
                float targetAngle = Mathf.Atan2(moveInput.x, moveInput.y) * Mathf.Rad2Deg + camYaw;
                float smoothedAngle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _rotationVelocity, rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);

                moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            }

            Vector3 motion = moveDirection * _currentSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);
        }

        private void HandleJumpAndGravity(bool jumpPressed)
        {
            if (jumpPressed && _coyoteTimer > 0f)
            {
                if (_isCrouching && !CanStandUp())
                {
                    return;
                }

                _isCrouching = false;
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                _coyoteTimer = 0f;

                if (animator != null)
                {
                    animator.SetTrigger(AnimJumpHash);
                }
            }

            _verticalVelocity += gravity * Time.deltaTime;
        }

        private void UpdateStamina(bool sprintHeld, bool isMoving)
        {
            bool isSprinting = sprintHeld && isMoving && !_isCrouching && _isGrounded && CurrentStamina > 0.5f;
            if (isSprinting)
            {
                CurrentStamina = Mathf.Max(0f, CurrentStamina - sprintStaminaDrain * Time.deltaTime);
                _staminaRegenTimer = staminaRegenDelay;
            }
            else
            {
                if (_staminaRegenTimer > 0f)
                {
                    _staminaRegenTimer -= Time.deltaTime;
                }
                else
                {
                    CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + staminaRegenRate * Time.deltaTime);
                }
            }
        }

        private void DetectInteractables(bool interactPressed)
        {
            _nearestInteractable = null;
            float closestDistSq = float.MaxValue;

            Collider[] hits = Physics.OverlapSphere(transform.position + Vector3.up * 1f, interactRadius, interactableLayers, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i].TryGetComponent<IInteractable>(out var interactable))
                {
                    float distSq = (hits[i].transform.position - transform.position).sqrMagnitude;
                    if (distSq < closestDistSq)
                    {
                        closestDistSq = distSq;
                        _nearestInteractable = interactable;
                    }
                }
            }

            if (interactPressed && _nearestInteractable != null)
            {
                _nearestInteractable.Interact(this);
            }
        }

        private void UpdateLocomotionState(float inputMagnitude, bool sprintHeld)
        {
            if (!_isGrounded)
            {
                CurrentState = _verticalVelocity > 0.5f ? PlayerLocomotionState.Jumping : PlayerLocomotionState.Falling;
            }
            else if (_isCrouching)
            {
                CurrentState = PlayerLocomotionState.Crouching;
            }
            else if (inputMagnitude <= 0.05f || _currentSpeed < 0.1f)
            {
                CurrentState = PlayerLocomotionState.Idle;
            }
            else if (sprintHeld && CurrentStamina > 1f)
            {
                CurrentState = PlayerLocomotionState.Sprinting;
            }
            else if (inputMagnitude < walkInputThreshold)
            {
                CurrentState = PlayerLocomotionState.Walking;
            }
            else
            {
                CurrentState = PlayerLocomotionState.Running;
            }
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;

            animator.SetFloat(AnimSpeedHash, _currentSpeed, 0.08f, Time.deltaTime);
            animator.SetBool(AnimGroundedHash, _isGrounded);
            animator.SetBool(AnimCrouchHash, _isCrouching);
            animator.SetFloat(AnimVertVelHash, _verticalVelocity);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * groundCheckOffset, groundCheckRadius);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 1f, interactRadius);
        }
    }
}
