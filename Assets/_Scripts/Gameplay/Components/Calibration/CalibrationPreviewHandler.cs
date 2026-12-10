using Gameplay.Components.XR;
using Gameplay.Mechanics.Calibration;
using UnityEngine;

namespace Gameplay.Components.Calibration
{
    public sealed class CalibrationPreviewHandler : MonoBehaviour
    {
        [SerializeField] private PlayerCalibrationSession _session;
        [SerializeField] private XRCalibrationSpawn _spawn;
        [SerializeField] private XRCalibrationHeight _height;

        private bool _hasPreview;

        private void OnEnable()
        {
            _session.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _session.OnChanged -= Refresh;
            ClearPreview();
        }

        private void Refresh()
        {
            if (!_session.HasDraft)
            {
                ClearPreview();
                return;
            }

            if (!_session.IsHeightOnly)
                _spawn.PreviewCenter(_session.TrackingCenter);

            _height.PreviewHeight(_session.HeightOffset);
            _hasPreview = true;
        }

        private void ClearPreview()
        {
            if (!_hasPreview)
                return;

            _hasPreview = false;
            if (_spawn != null)
                _spawn.ClearPreview();
            if (_height != null)
                _height.ClearPreview();
        }
    }
}
