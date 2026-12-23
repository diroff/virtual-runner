using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class RunTimer : MonoBehaviour
    {
        private CancellationTokenSource _countdown;

        public int Duration { get; private set; }
        public int Remaining { get; private set; }

        public event Action<int> OnRemainingChanged;
        public event Action OnExpired;

        private void OnDisable() => Stop();

        public void Begin(int seconds)
        {
            if (_countdown != null || seconds <= 0)
                return;

            Duration = seconds;
            _countdown = new CancellationTokenSource();
            CountDownAsync(Time.timeAsDouble + seconds, _countdown.Token).Forget();
        }

        public void Stop()
        {
            _countdown?.Cancel();
            _countdown?.Dispose();
            _countdown = null;
            SetRemaining(0);
        }

        private async UniTask CountDownAsync(double deadline, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                double left = deadline - Time.timeAsDouble;
                if (left <= 0)
                {
                    Stop();
                    OnExpired?.Invoke();
                    return;
                }

                int seconds = (int)Math.Ceiling(left);
                SetRemaining(seconds);
                int delay = (int)Math.Ceiling((left - seconds + 1) * 1000);
                if (await UniTask.Delay(delay, cancellationToken: token).SuppressCancellationThrow())
                    return;
            }
        }

        private void SetRemaining(int seconds)
        {
            if (Remaining == seconds)
                return;

            Remaining = seconds;
            OnRemainingChanged?.Invoke(seconds);
        }
    }
}
