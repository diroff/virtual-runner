using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Data.PowerUps;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Lifetimes
{
    public sealed class TimedPowerUpLifetime : PowerUpLifetimeBase
    {
        private const float TICK_INTERVAL = 0.1f;

        private CancellationTokenSource _countdownCancellationTokenSource;
        private float _remaining;
        private float _startedAt;

        public bool IsPaused { get; private set; }
        public float Remaining => !IsRunning ? 0f : IsPaused
            ? _remaining
            : Mathf.Max(0f, _remaining - (Time.time - _startedAt));

        public event Action OnTick;

        protected override bool CanStart(PowerUpLevelSettings settings) => settings.Duration > 0f;

        protected override void OnStart(PowerUpLevelSettings settings)
        {
            _remaining = settings.Duration;
            IsPaused = false;
            StartCountdown();
        }

        protected override void OnRefresh(PowerUpLevelSettings settings)
        {
            _remaining = settings.Duration;
            if (!IsPaused)
                StartCountdown();
        }

        protected override void OnStop()
        {
            CancelCountdown();
            _remaining = 0f;
            _startedAt = 0f;
            IsPaused = false;
        }

        public void Pause()
        {
            if (!IsRunning || IsPaused)
                return;

            _remaining = Remaining;
            IsPaused = true;
            CancelCountdown();

            if (_remaining <= 0f)
                Expire();
            else
                NotifyChanged();
        }

        public void Resume()
        {
            if (!IsRunning || !IsPaused)
                return;

            IsPaused = false;
            StartCountdown();
            NotifyChanged();
        }

        private void StartCountdown()
        {
            CancelCountdown();
            _startedAt = Time.time;
            _countdownCancellationTokenSource = new CancellationTokenSource();
            RunCountdownAsync(_countdownCancellationTokenSource.Token).Forget();
        }

        private void CancelCountdown()
        {
            _countdownCancellationTokenSource?.Cancel();
            _countdownCancellationTokenSource?.Dispose();
            _countdownCancellationTokenSource = null;
        }

        private async UniTask RunCountdownAsync(CancellationToken cancellationToken)
        {
            while (IsRunning && !IsPaused && !cancellationToken.IsCancellationRequested)
            {
                var delay = TimeSpan.FromSeconds(Mathf.Min(Remaining, TICK_INTERVAL));
                var isCanceled = await UniTask.Delay(delay, cancellationToken: cancellationToken)
                    .SuppressCancellationThrow();

                if (isCanceled || cancellationToken.IsCancellationRequested)
                    return;

                if (Remaining <= 0f)
                {
                    Expire();
                    return;
                }

                OnTick?.Invoke();
            }
        }
    }
}
