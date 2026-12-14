using Gameplay.Mechanics.Calibration;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class CalibrationTextView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerCalibrationSession _session;
        [SerializeField] private TMP_Text _statusText;
        [SerializeField] private TMP_Text _standingHeightText;

        [Header("Height Text")]
        [SerializeField] private string _heightFormat = "{0:F1} cm";
        [SerializeField] private string _emptyHeightText = "—";

        [Header("Status Messages")]
        [SerializeField] private string _waitingForCaptureMessage = "Stand upright at the center of your play area and press a trigger.";
        [SerializeField] private string _adjustingMessage = "Adjust your height if needed, then save.";
        [SerializeField] private string _confirmedMessage = "Calibration complete.";
        [SerializeField] private string _cancelledMessage = "Calibration cancelled.";

        [Header("Error Messages")]
        [SerializeField] private string _trackingUnavailableMessage = "Headset tracking unavailable. Try again.";
        [SerializeField] private string _floorTrackingRequiredMessage = "Floor tracking mode is required.";
        [SerializeField] private string _invalidHeightMessage = "Stand upright and check your floor setup.";
        [SerializeField] private string _trackingSpaceChangedMessage = "Tracking changed or was lost. Capture again.";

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
            SetText(_standingHeightText, hasHeight ? FormatHeight(_session.StandingHeight) : _emptyHeightText);
            SetText(_statusText, GetStatus());
        }

        private string FormatHeight(float height)
        {
            return string.Format(_heightFormat, height * 100f);
        }

        private string GetStatus()
        {
            return _session.Error switch
            {
                CalibrationCaptureError.TrackingUnavailable => _trackingUnavailableMessage,
                CalibrationCaptureError.FloorTrackingRequired => _floorTrackingRequiredMessage,
                CalibrationCaptureError.InvalidHeight => _invalidHeightMessage,
                CalibrationCaptureError.TrackingSpaceChanged => _trackingSpaceChangedMessage,
                _ => GetStateText()
            };
        }

        private string GetStateText()
        {
            return _session.State switch
            {
                CalibrationState.WaitingForCapture => _waitingForCaptureMessage,
                CalibrationState.Adjusting => _adjustingMessage,
                CalibrationState.Confirmed => _confirmedMessage,
                CalibrationState.Cancelled => _cancelledMessage,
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
