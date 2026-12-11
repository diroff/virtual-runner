using Abstractions.Interfaces;
using Data.Calibration;
using Data.Obstacles;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Components.Obstacles
{
    [DisallowMultipleComponent]
    public abstract class CalibratedObstacleHeightBase : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform _heightRoot;
        [SerializeField] private Transform _floorPoint;
        [SerializeField] private Transform _clearancePoint;
        [SerializeField] private ObstacleClearanceProfile _profile;

        [Inject] private IPlayerCalibrationService _calibration;

        private bool _isPreviewing;

        protected Transform HeightRoot => _heightRoot;
        protected Transform FloorPoint => _floorPoint;
        protected Transform ClearancePoint => _clearancePoint;
        protected float ReferenceClearance => _profile.GetClearance(_profile.FallbackStandingHeight);

        private void OnEnable()
        {
            _calibration.OnCalibrationChanged += HandleCalibrationChanged;

            if (!_isPreviewing)
                ApplyConfirmedHeight();
        }

        private void OnDisable()
        {
            _calibration.OnCalibrationChanged -= HandleCalibrationChanged;
            ClearPreview();
        }

        public void PreviewHeight(float standingHeight)
        {
            if (!isActiveAndEnabled || !PlayerCalibrationData.IsValidHeight(standingHeight))
                return;

            _isPreviewing = true;
            ApplyHeight(standingHeight);
        }

        public void ClearPreview()
        {
            if (!_isPreviewing)
                return;

            _isPreviewing = false;
            ApplyConfirmedHeight();
        }

        protected abstract void ApplyClearance(float clearance);

        private void HandleCalibrationChanged(PlayerCalibrationData data)
        {
            if (!_isPreviewing)
                ApplyHeight(data.StandingHeight);
        }

        private void ApplyConfirmedHeight()
        {
            float standingHeight = _calibration.TryGetCalibration(out var data)
                ? data.StandingHeight : _profile.FallbackStandingHeight;

            ApplyHeight(standingHeight);
        }

        private void ApplyHeight(float standingHeight)
        {
            ApplyClearance(_profile.GetClearance(standingHeight));
        }
    }
}
