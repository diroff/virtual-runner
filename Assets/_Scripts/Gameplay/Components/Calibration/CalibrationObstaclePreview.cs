using Gameplay.Components.Obstacles;
using Gameplay.Mechanics.Calibration;
using UnityEngine;

namespace Gameplay.Components.Calibration
{
    public sealed class CalibrationObstaclePreview : MonoBehaviour
    {
        [SerializeField] private PlayerCalibrationSession _session;
        [SerializeField] private CalibratedObstacleHeightBase _obstacleHeight;

        private void OnEnable()
        {
            _session.OnChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _session.OnChanged -= Refresh;
            _obstacleHeight.ClearPreview();
        }

        private void Refresh()
        {
            if (_session.HasDraft)
                _obstacleHeight.PreviewHeight(_session.StandingHeight);
            else
                _obstacleHeight.ClearPreview();
        }
    }
}
