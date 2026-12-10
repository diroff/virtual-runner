using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using Services;
using UnityEngine;

namespace Gameplay.Mechanics.Calibration
{
    public sealed class CalibrationSceneStarter : MonoBehaviour
    {
        [Inject] private PlayerCalibrationSession _session;
        [Inject] private SceneManagerService _sceneManager;

        private bool _hasStarted;
        private bool _isLeaving;

        private void OnEnable()
        {
            if (_hasStarted)
                Begin();
        }

        private void Start()
        {
            _hasStarted = true;
            Begin();
        }

        private void OnDisable()
        {
            if (!_hasStarted)
                return;

            _session.OnConfirmed -= HandleConfirmed;
            _session.Discard();
        }

        private void Begin()
        {
            _session.OnConfirmed += HandleConfirmed;
            if (!_isLeaving)
                _session.Begin(false);
        }

        private void HandleConfirmed()
        {
            if (_isLeaving)
                return;

            _isLeaving = true;
            _sceneManager.LoadMenuSceneAsync().Forget();
        }
    }
}
