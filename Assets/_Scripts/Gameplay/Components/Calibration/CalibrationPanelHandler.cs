using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Mechanics.Calibration;
using UnityEngine;

namespace Gameplay.Components.Calibration
{
    public sealed class CalibrationPanelHandler : MonoBehaviour
    {
        [SerializeField] private UIPanelBase _panel;
        [SerializeField] private PlayerCalibrationSession _session;

        private bool _hasStarted;

        private void OnEnable()
        {
            _panel.OnShown += HandleShown;
            _panel.OnHidden += HandleHidden;
            _session.OnConfirmed += ClosePanel;
            _session.OnCancelled += ClosePanel;

            if (_hasStarted && _panel.IsOpen && !_panel.IsTransitioning)
                _session.Begin();
        }

        private void Start()
        {
            _hasStarted = true;
            _panel.Initialize();
            if (_panel.IsOpen && !_panel.IsTransitioning)
                _session.Begin();
        }

        private void OnDisable()
        {
            _panel.OnShown -= HandleShown;
            _panel.OnHidden -= HandleHidden;
            _session.OnConfirmed -= ClosePanel;
            _session.OnCancelled -= ClosePanel;
            _session.Discard();
        }

        private void HandleShown()
        {
            if (_hasStarted)
                _session.Begin();
        }

        private void HandleHidden()
        {
            _session.Discard();
        }

        private void ClosePanel()
        {
            _panel.HideAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }
    }
}
