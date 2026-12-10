using System;
using Abstractions.Interfaces;
using Data.Calibration;
using UnityEngine;

namespace Services
{
    public sealed class PlayerCalibrationService : IPlayerCalibrationService
    {
        private readonly IXRHeadTrackingService _tracking;
        private XRHeadPose _capturedPose;
        private PlayerCalibrationData _data;

        public bool HasCalibration { get; private set; }
        public PlayerCalibrationData Data => _data;

        public event Action<PlayerCalibrationData> OnCalibrationChanged;

        public PlayerCalibrationService(IXRHeadTrackingService tracking)
        {
            _tracking = tracking;
        }

        public bool TryGetCalibration(out PlayerCalibrationData data)
        {
            data = _data;
            return HasCalibration;
        }

        public bool TryGetCenter(XRHeadPose currentPose, out Vector2 center)
        {
            center = default;
            if (!HasCalibration || !currentPose.IsFloorRelative || !_capturedPose.HasSameTrackingSpace(currentPose))
                return false;

            center = _data.TrackingCenter;
            return true;
        }

        public bool TrySetCalibration(XRHeadPose capturedPose, float standingHeight)
        {
            if (!capturedPose.IsFloorRelative || !PlayerCalibrationData.IsValidHeight(capturedPose.Position.y) ||
                !PlayerCalibrationData.IsValidHeight(standingHeight))
                return false;

            var center = new Vector2(capturedPose.Position.x, capturedPose.Position.z);
            if (float.IsNaN(center.x) || float.IsInfinity(center.x) ||
                float.IsNaN(center.y) || float.IsInfinity(center.y))
                return false;

            if (!_tracking.TryGetPose(out var currentPose) || !capturedPose.HasSameTrackingSpace(currentPose))
                return false;

            _capturedPose = capturedPose;
            HasCalibration = true;
            SetData(new PlayerCalibrationData(capturedPose.Position.y, standingHeight, center, _data.CenterRevision + 1));
            return true;
        }

        public bool TrySetStandingHeight(float standingHeight)
        {
            if (!HasCalibration || !PlayerCalibrationData.IsValidHeight(standingHeight))
                return false;

            if (!Mathf.Approximately(_data.StandingHeight, standingHeight))
                SetData(new PlayerCalibrationData(_data.MeasuredHeight, standingHeight, _data.TrackingCenter, _data.CenterRevision));

            return true;
        }

        private void SetData(PlayerCalibrationData data)
        {
            _data = data;
            OnCalibrationChanged?.Invoke(_data);
        }
    }
}
