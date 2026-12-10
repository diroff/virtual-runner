using Abstractions.Interfaces;
using Data.Calibration;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Components.XR
{
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public sealed class XRCalibrationHeight : MonoBehaviour
    {
        [SerializeField] private Transform _heightOffsetRoot;

        [Inject] private IPlayerCalibrationService _calibration;

        private float _initialHeight;
        private float _confirmedOffset;
        private bool _hasStarted;
        private bool _isPreviewing;

        private void Awake()
        {
            _initialHeight = _heightOffsetRoot.localPosition.y;
        }

        private void OnEnable()
        {
            if (_hasStarted)
                Subscribe();
        }

        private void Start()
        {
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

        public void PreviewHeight(float heightOffset)
        {
            if (!_hasStarted || !isActiveAndEnabled)
                return;

            _isPreviewing = true;
            SetHeightOffset(heightOffset);
        }

        public void ClearPreview()
        {
            if (!_isPreviewing)
                return;

            _isPreviewing = false;
            SetHeightOffset(_confirmedOffset);
        }

        private void Subscribe()
        {
            _calibration.OnCalibrationChanged += Apply;
            if (_calibration.TryGetCalibration(out var data))
                Apply(data);
        }

        private void Apply(PlayerCalibrationData data)
        {
            _confirmedOffset = data.HeightOffset;
            _isPreviewing = false;
            SetHeightOffset(_confirmedOffset);
        }

        private void SetHeightOffset(float heightOffset)
        {
            Vector3 position = _heightOffsetRoot.localPosition;
            float height = _initialHeight + heightOffset;
            if (Mathf.Approximately(position.y, height))
                return;

            position.y = height;
            _heightOffsetRoot.localPosition = position;
        }
    }
}
