using System.Threading;
using Abstractions.Components.Movement;
using Abstractions.UI;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class PauseHandler : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputActionReference _pauseAction;
        [SerializeField] private UIPanelBase _pausePanel;

        [Inject] private MovementBase _movement;

        private CancellationTokenSource _lifetime;
        private bool _actionEnabledHere;
        private bool _isTransitioning;
        private float _previousTimeScale;
        private bool _previousAudioPause;

        public bool IsPaused { get; private set; }

        private void OnEnable()
        {
            _lifetime = new CancellationTokenSource();
            InputAction action = _pauseAction.action;
            _actionEnabledHere = !action.enabled;
            action.performed += HandlePauseInput;
            if (_actionEnabledHere)
                action.Enable();
        }

        private void OnDisable()
        {
            InputAction action = _pauseAction.action;
            action.performed -= HandlePauseInput;
            if (_actionEnabledHere)
                action.Disable();

            _lifetime.Cancel();
            _lifetime.Dispose();
            _lifetime = null;
            RestoreTime();
        }

        public async UniTask PauseAsync()
        {
            if (!isActiveAndEnabled || IsPaused || _isTransitioning || !_movement.IsMoving || Time.timeScale <= 0f)
                return;

            _isTransitioning = true;
            _previousTimeScale = Time.timeScale;
            _previousAudioPause = AudioListener.pause;
            IsPaused = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            bool opened = false;
            try
            {
                await _pausePanel.ShowAsync(_lifetime.Token);
                opened = true;
            }
            finally
            {
                if (!opened)
                    RestoreTime();
                _isTransitioning = false;
            }
        }

        public async UniTask ResumeAsync()
        {
            if (!IsPaused || _isTransitioning)
                return;

            _isTransitioning = true;
            try
            {
                if (_pausePanel.Navigator != null)
                    await _pausePanel.Navigator.CloseAllAsync(_lifetime.Token);
                else
                    await _pausePanel.HideAsync(_lifetime.Token);
                RestoreTime();
            }
            finally
            {
                _isTransitioning = false;
            }
        }

        private void HandlePauseInput(InputAction.CallbackContext context)
        {
            if (IsPaused)
                ResumeAsync().Forget();
            else
                PauseAsync().Forget();
        }

        private void RestoreTime()
        {
            if (!IsPaused)
                return;

            IsPaused = false;
            if (Time.timeScale <= 0f)
                Time.timeScale = _previousTimeScale;
            if (AudioListener.pause)
                AudioListener.pause = _previousAudioPause;
        }
    }
}
