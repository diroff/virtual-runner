using System;
using Data.Calibration;
using UnityEngine;

namespace Abstractions.Interfaces
{
    public interface IPlayerCalibrationService
    {
        bool HasCalibration { get; }
        PlayerCalibrationData Data { get; }

        event Action<PlayerCalibrationData> OnCalibrationChanged;

        bool TryGetCalibration(out PlayerCalibrationData data);
        bool TryGetCenter(XRHeadPose currentPose, out Vector2 center);
        bool TrySetCalibration(XRHeadPose capturedPose, float standingHeight);
        bool TrySetStandingHeight(float standingHeight);
    }
}
