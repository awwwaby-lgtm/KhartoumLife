using UnityEngine;
using KhartoumLife.Core;
using KhartoumLife.Player;

namespace KhartoumLife.Camera
{
    /// <summary>
    /// Smooth third-person orbit camera with touch-drag support, pitch clamping,
    /// wall collision avoidance (SphereCast), and sprint/crouch framing.
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.45f, 0f);
        [SerializeField] private Vector3 crouchPivotOffset = new Vector3(0f, 0.95f, 0f);

        [Header("Orbit & Sensitivity")]
        [SerializeField] private float sensitivity = 0.22f;
        [SerializeField] private float minPitch = -32f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField] private float followSmoothTime = 0.06f;

        [Header("Distance & Collision")]
        [SerializeField] private float defaultDistance = 4.2f;
        [SerializeField] private float sprintDistanceBonus = 0.55f;
        [SerializeField] private float minCollisionDistance = 0.6f;
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private LayerMask collisionLayers = ~0;

        private float _yaw;
        private float _pitch = 16f;
        private float _currentDistance;
        private Vector3 _smoothedPivot;
        private Vector3 _pivotVelocity;
        private PlayerController _playerController;

        public float Sensitivity
        {
            get => sensitivity;
            set => sensitivity = Mathf.Clamp(value, 0.05f, 1.5f);
        }

        private void Start()
        {
            _currentDistance = defaultDistance;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedPivot = target.position + pivotOffset;
                _playerController = target.GetComponent<PlayerController>();
            }
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedPivot = target.position + pivotOffset;
                _playerController = target.GetComponent<PlayerController>();
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            var input = MobileInputProvider.Instance;
            if (input != null)
            {
                Vector2 look = input.LookDelta * sensitivity;
                _yaw += look.x;
                _pitch = Mathf.Clamp(_pitch - look.y, minPitch, maxPitch);
            }

            bool isCrouching = _playerController != null && _playerController.IsCrouching;
            bool isSprinting = _playerController != null && _playerController.CurrentState == PlayerLocomotionState.Sprinting;

            Vector3 desiredOffset = isCrouching ? crouchPivotOffset : pivotOffset;
            Vector3 desiredPivot = target.position + desiredOffset;
            _smoothedPivot = Vector3.SmoothDamp(_smoothedPivot, desiredPivot, ref _pivotVelocity, followSmoothTime);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            float desiredDistance = defaultDistance + (isSprinting ? sprintDistanceBonus : 0f);

            // Prevent camera from clipping into buildings or ground
            Vector3 backDir = rotation * Vector3.back;
            if (Physics.SphereCast(_smoothedPivot, collisionRadius, backDir, out RaycastHit hit, desiredDistance, collisionLayers, QueryTriggerInteraction.Ignore))
            {
                desiredDistance = Mathf.Max(minCollisionDistance, hit.distance - 0.08f);
            }

            _currentDistance = Mathf.Lerp(_currentDistance, desiredDistance, Time.deltaTime * 12f);

            transform.position = _smoothedPivot + backDir * _currentDistance;
            transform.rotation = rotation;
        }
    }
}
