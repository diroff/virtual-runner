using Abstractions.Interfaces;
using Data.Calibration;
using Reflex.Attributes;
using Unity.XR.CoreUtils;
using UnityEngine;

namespace Gameplay.Components.XR
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class XRCalibrationSpawn : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private XROrigin _xrOrigin;
        [SerializeField] private CharacterController _characterController;

        [Header("Optional References")]
        [SerializeField] private Transform _spawnAnchor;

        [Inject] private IPlayerCalibrationService _calibration;

        private Vector3 _initialSpawnPosition;
        private Vector3 _previewDisplacement;
        private Vector2 _previewCenter;
        private int _appliedCenterRevision;
        private bool _hasStarted;
        private bool _isPreviewing;

        public bool IsApplied { get; private set; }

        private Transform Origin => _xrOrigin.Origin.transform;
        private Transform TrackingSpace => _xrOrigin.Camera.transform.parent;
        private Vector3 SpawnPosition => _spawnAnchor != null ? _spawnAnchor.position : _initialSpawnPosition;

        private void Reset()
        {
            _xrOrigin = GetComponent<XROrigin>();
            _characterController = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            if (_hasStarted)
                Subscribe();
        }

        private void Start()
        {
            _initialSpawnPosition = Origin.position;
            _hasStarted = true;
            Subscribe();
        }

        private void OnDisable()
        {
            if (!_hasStarted)
                return;

            _calibration.OnCalibrationChanged -= Apply;
            ClearPreview();
        }

        public void PreviewCenter(Vector2 center)
        {
            if (!_hasStarted || !isActiveAndEnabled || (_isPreviewing && _previewCenter.Equals(center)))
                return;

            Vector3 displacement = GetDisplacement(center);
            _previewCenter = center;
            _previewDisplacement += displacement;
            _isPreviewing = true;
            MoveOrigin(displacement);
        }

        public void ClearPreview()
        {
            if (!_isPreviewing)
                return;

            Vector3 displacement = -_previewDisplacement;
            ResetPreview();
            MoveOrigin(displacement);
        }

        private void Subscribe()
        {
            _calibration.OnCalibrationChanged += Apply;
            if (_calibration.TryGetCalibration(out var data))
                Apply(data);
        }

        private void Apply(PlayerCalibrationData data)
        {
            if (IsApplied && _appliedCenterRevision == data.CenterRevision)
                return;

            ResetPreview();
            MoveOrigin(GetDisplacement(data.TrackingCenter));
            _appliedCenterRevision = data.CenterRevision;
            IsApplied = true;
        }

        private Vector3 GetDisplacement(Vector2 center)
        {
            var trackingPosition = new Vector3(center.x, 0f, center.y);
            Vector3 displacement = SpawnPosition - TrackingSpace.TransformPoint(trackingPosition);
            displacement.y = 0f;
            return displacement;
        }

        private void ResetPreview()
        {
            _isPreviewing = false;
            _previewDisplacement = Vector3.zero;
        }

        private void MoveOrigin(Vector3 displacement)
        {
            if (displacement.sqrMagnitude == 0f)
                return;

            bool wasEnabled = _characterController != null && _characterController.enabled;
            if (wasEnabled)
                _characterController.enabled = false;

            try
            {
                Origin.position += displacement;
            }
            finally
            {
                if (wasEnabled)
                    _characterController.enabled = true;
            }

            Physics.SyncTransforms();
        }
    }
}
