using Gameplay.Mechanics.Calibration;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class CalibrationTextView : MonoBehaviour
    {
        [SerializeField] private PlayerCalibrationSession _session;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private TMP_Text _measuredHeightText;
        [SerializeField] private TMP_Text _standingHeightText;

        private void OnEnable()
        {
            _session.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _session.OnChanged -= Refresh;
        }

        private void Refresh()
        {
            bool hasHeight = _session.HasDraft || _session.State == CalibrationState.Confirmed;
            SetText(_measuredHeightText, hasHeight ? $"{_session.MeasuredHeight * 100f:F1} cm" : "—");
            SetText(_standingHeightText, hasHeight ? $"{_session.StandingHeight * 100f:F1} cm" : "—");
            SetText(_statusText, GetStatus());
        }

        private string GetStatus()
        {
            return _session.Error switch
            {
                CalibrationCaptureError.TrackingUnavailable => "Headset tracking unavailable. Try again.",
                CalibrationCaptureError.FloorTrackingRequired => "Floor tracking mode is required.",
                CalibrationCaptureError.InvalidHeight => "Stand upright and check your floor setup.",
                CalibrationCaptureError.TrackingSpaceChanged => "Tracking changed or was lost. Capture again.",
                _ => GetStateText()
            };
        }

        private string GetStateText()
        {
            return _session.State switch
            {
                CalibrationState.WaitingForCapture => "Stand upright at the center of your play area and press a trigger.",
                CalibrationState.Adjusting => "Adjust your standing height if needed, then confirm.",
                CalibrationState.Confirmed => "Calibration complete.",
                CalibrationState.Cancelled => "Calibration cancelled.",
                _ => string.Empty
            };
        }

        private static void SetText(TMP_Text text, string value)
        {
            if (text.text != value)
                text.text = value;
        }
    }
}
