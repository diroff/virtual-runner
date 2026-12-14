using System;
using Abstractions.Interfaces;
using Data.Calibration;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Calibration
{
    public sealed class PlayerCalibrationSession : MonoBehaviour
    {
        [Header("Height Settings")]
        [SerializeField, Min(0.001f)] private float _heightStep = 0.01f;
        [SerializeField] private bool _retainHeightOffset = true;

        [Inject] private IXRHeadTrackingService _tracking;
        [Inject] private IPlayerCalibrationService _calibration;

        private XRHeadPose _capturedPose;
        private PlayerCalibrationData _draft;
        private float _heightOffset;
        private bool _isHeightOnly;
        private bool _allowCancel;

        public CalibrationState State { get; private set; }
        public CalibrationCaptureError Error { get; private set; }
        public bool CanCapture => isActiveAndEnabled && State == CalibrationState.WaitingForCapture;
        public bool HasDraft => State == CalibrationState.Adjusting;
        public bool CanRecapture => CanCapture || (isActiveAndEnabled && HasDraft);
        public bool IsHeightOnly => _isHeightOnly;
        public bool CanIncreaseHeight => HasDraft && StandingHeight < PlayerCalibrationData.MAXIMUM_HEIGHT;
        public bool CanDecreaseHeight => HasDraft && StandingHeight > PlayerCalibrationData.MINIMUM_HEIGHT;
        public bool CanResetHeight => HasDraft && !Mathf.Approximately(StandingHeight, MeasuredHeight);
        public bool CanCancel => isActiveAndEnabled && _allowCancel && (CanCapture || HasDraft);
        public bool CanEditHeight => CanCapture && _calibration.HasCalibration;
        public float MeasuredHeight => _draft.MeasuredHeight;
        public float StandingHeight => _draft.StandingHeight;
        public float HeightOffset => _draft.HeightOffset;
        public Vector2 TrackingCenter => _draft.TrackingCenter;

        public event Action OnChanged;
        public event Action OnConfirmed;
        public event Action OnCancelled;

        private void OnDisable()
        {
            Discard();
        }

        public void Begin(bool allowCancel = true)
        {
            if (!isActiveAndEnabled || CanCapture || HasDraft)
                return;

            _allowCancel = allowCancel;
            _heightOffset = _retainHeightOffset && _calibration.TryGetCalibration(out var data)
                ? data.HeightOffset : 0f;
            ResetDraft();
            SetState(CalibrationState.WaitingForCapture);
        }

        public void Capture()
        {
            if (!CanCapture)
                return;

            if (!TryCapturePose(out var pose, out var error))
            {
                SetState(CalibrationState.WaitingForCapture, error);
                return;
            }

            _capturedPose = pose;
            var center = new Vector2(pose.Position.x, pose.Position.z);
            _draft = new PlayerCalibrationData(pose.Position.y, ClampHeight(pose.Position.y + _heightOffset), center);
            SetState(CalibrationState.Adjusting);
        }

        public void EditHeight()
        {
            if (!CanEditHeight)
                return;

            _isHeightOnly = true;
            _draft = _calibration.Data;
            SetState(CalibrationState.Adjusting);
        }

        public void Recapture()
        {
            if (!CanRecapture)
                return;

            _heightOffset = 0f;
            ResetDraft();
            SetState(CalibrationState.WaitingForCapture);
        }

        public void IncreaseHeight() => SetStandingHeight(StandingHeight + _heightStep);
        public void DecreaseHeight() => SetStandingHeight(StandingHeight - _heightStep);
        public void ResetHeight() => SetStandingHeight(MeasuredHeight);

        public void SetStandingHeight(float height)
        {
            if (!HasDraft || float.IsNaN(height) || float.IsInfinity(height))
                return;

            float value = ClampHeight(height);
            if (Mathf.Approximately(StandingHeight, value))
                return;

            _draft = new PlayerCalibrationData(MeasuredHeight, value, TrackingCenter, _draft.CenterRevision);
            OnChanged?.Invoke();
        }

        public bool Confirm()
        {
            if (!HasDraft || !isActiveAndEnabled)
                return false;

            State = CalibrationState.Confirmed;
            bool confirmed = _isHeightOnly
                ? _calibration.TrySetStandingHeight(StandingHeight)
                : _calibration.TrySetCalibration(_capturedPose, StandingHeight);

            if (!confirmed)
            {
                _heightOffset = HeightOffset;
                ResetDraft();
                SetState(CalibrationState.WaitingForCapture, CalibrationCaptureError.TrackingSpaceChanged);
                return false;
            }

            Error = CalibrationCaptureError.None;
            OnChanged?.Invoke();
            if (State == CalibrationState.Confirmed)
                OnConfirmed?.Invoke();
            return true;
        }

        public bool Cancel()
        {
            if (!CanCancel)
                return false;

            ResetDraft();
            SetState(CalibrationState.Cancelled);
            OnCancelled?.Invoke();
            return true;
        }

        public void Discard()
        {
            if (State == CalibrationState.Idle)
                return;

            ResetDraft();
            SetState(CalibrationState.Idle);
        }

        private bool TryCapturePose(out XRHeadPose pose, out CalibrationCaptureError error)
        {
            error = CalibrationCaptureError.None;
            if (!_tracking.TryGetPose(out pose))
                error = CalibrationCaptureError.TrackingUnavailable;
            else if (!pose.IsFloorRelative)
                error = CalibrationCaptureError.FloorTrackingRequired;
            else if (!PlayerCalibrationData.IsValidHeight(pose.Position.y))
                error = CalibrationCaptureError.InvalidHeight;

            return error == CalibrationCaptureError.None;
        }

        private void ResetDraft()
        {
            _capturedPose = default;
            _draft = default;
            _isHeightOnly = false;
        }

        private void SetState(CalibrationState state, CalibrationCaptureError error = CalibrationCaptureError.None)
        {
            State = state;
            Error = error;
            OnChanged?.Invoke();
        }

        private static float ClampHeight(float height)
        {
            return Mathf.Clamp(height, PlayerCalibrationData.MINIMUM_HEIGHT, PlayerCalibrationData.MAXIMUM_HEIGHT);
        }
    }
}
