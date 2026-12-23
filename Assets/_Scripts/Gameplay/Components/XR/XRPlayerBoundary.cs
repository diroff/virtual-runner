using UnityEngine;

namespace Gameplay.Components.XR
{
    // Constrain the tracked pose before XRCharacterControllerHeight copies it to the capsule.
    [DefaultExecutionOrder(-50)]
    [DisallowMultipleComponent]
    public sealed class XRPlayerBoundary : MonoBehaviour
    {
        [SerializeField] private Transform _head;
        [SerializeField] private CharacterController _controller;
        [SerializeField] private LayerMask _boundaryMask;

        private Transform _trackingSpace;
        private Vector3 _roadOrigin;
        private float _initialOffset;

        private void Awake()
        {
            if (!_head || !_controller || _boundaryMask.value == 0)
                throw new MissingReferenceException($"{name}: assign {nameof(_head)}, {nameof(_controller)} and {nameof(_boundaryMask)}.");

            _trackingSpace = _head.parent;
            _initialOffset = _trackingSpace.localPosition.x;
            // Calibration moves the origin in Start. The road stays on the original spawn axis.
            _roadOrigin = transform.position;
        }

        private void OnEnable()
        {
            Application.onBeforeRender += ApplyBoundary;
        }

        private void LateUpdate()
        {
            ApplyBoundary();
        }

        private void OnDisable()
        {
            Application.onBeforeRender -= ApplyBoundary;
            SetOffset(_initialOffset);
        }

        private void ApplyBoundary()
        {
            var right = transform.right;
            var rawPosition = GetUnconstrainedHeadPosition();
            var lateralDistance = Vector3.Dot(rawPosition - _roadOrigin, right);
            var rayOrigin = rawPosition - right * lateralDistance;
            rayOrigin.y = transform.position.y + _controller.height * 0.5f;

            var direction = Mathf.Sign(lateralDistance);
            var reach = Mathf.Abs(lateralDistance) + _controller.radius + _controller.skinWidth;
            var excess = Physics.Raycast(rayOrigin, right * direction, out var hit, reach,
                _boundaryMask, QueryTriggerInteraction.Collide) ? reach - hit.distance : 0f;

            SetOffset(_initialOffset - direction * excess);
        }

        private Vector3 GetUnconstrainedHeadPosition()
        {
            // Always reconstruct the pose from tracking, even after a step through the entire wall.
            var offset = _trackingSpace.localPosition;
            offset.x = _initialOffset;
            return _trackingSpace.parent.TransformPoint(offset) + _trackingSpace.TransformVector(_head.localPosition);
        }

        private void SetOffset(float value)
        {
            var position = _trackingSpace.localPosition;
            if (position.x == value)
                return;

            position.x = value;
            _trackingSpace.localPosition = position;
        }
    }
}
