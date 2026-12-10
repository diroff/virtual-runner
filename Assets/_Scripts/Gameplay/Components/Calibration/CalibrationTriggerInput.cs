using Abstractions.UI;
using Gameplay.Mechanics.Calibration;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Components.Calibration
{
    public sealed class CalibrationTriggerInput : MonoBehaviour
    {
        [SerializeField] private PlayerCalibrationSession _session;
        [SerializeField] private InputActionReference _captureAction;
        [SerializeField] private UIPanelBase _panel;

        private InputAction _action;
        private bool _actionEnabledHere;

        private void OnEnable()
        {
            _action = _captureAction.action;
            _actionEnabledHere = !_action.enabled;
            _action.performed += HandleCapture;
            if (_actionEnabledHere)
                _action.Enable();
        }

        private void OnDisable()
        {
            _action.performed -= HandleCapture;
            if (_actionEnabledHere)
                _action.Disable();
        }

        private void HandleCapture(InputAction.CallbackContext context)
        {
            if (_panel != null && !_panel.IsInteractable)
                return;

            _session.Capture();
        }
    }
}
