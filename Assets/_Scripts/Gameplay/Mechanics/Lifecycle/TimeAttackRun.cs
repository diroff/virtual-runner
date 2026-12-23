using System;
using System.Threading;
using Abstractions.Mechanics.Lifecycle;
using Cysharp.Threading.Tasks;
using Gameplay.Mechanics.Scoring;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class TimeAttackRun : MonoBehaviour
    {
        [SerializeField, Range(1, 10)] private int _minutes = 3;

        [Inject] private LevelStarter _starter;
        [Inject] private LevelFinisher _finisher;
        [Inject] private DistanceScoreTracker _scoring;

        private CancellationTokenSource _countdown;
        private double _deadline;

        public int Minutes => _minutes;
        public int Duration => _minutes * 60;
        public int Remaining { get; private set; }

        public event Action<float> OnMinutesChanged;
        public event Action<int> OnRemainingChanged;

        private void OnEnable()
        {
            _scoring.OnScoringStarted += Begin;
            _scoring.OnScoringStopped += Stop;

            if (_scoring.IsScoring)
                Begin();
        }

        private void OnDisable()
        {
            _scoring.OnScoringStarted -= Begin;
            _scoring.OnScoringStopped -= Stop;
            Stop();
        }

        public void SetMinutes(int minutes)
        {
            minutes = Mathf.Clamp(minutes, 1, 10);
            if (_deadline > 0 || _minutes == minutes)
                return;

            _minutes = minutes;
            OnMinutesChanged?.Invoke(minutes);
        }

        private void Begin()
        {
            if (_countdown != null)
                return;

            if (_deadline == 0)
                _deadline = Time.timeAsDouble + Duration;

            _countdown = new CancellationTokenSource();
            CountDownAsync(_countdown.Token).Forget();
        }

        private async UniTask CountDownAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                double seconds = _deadline - Time.timeAsDouble;
                int remaining = Math.Max(0, (int)Math.Ceiling(seconds));
                if (Remaining != remaining)
                {
                    Remaining = remaining;
                    OnRemainingChanged?.Invoke(remaining);
                }

                if (remaining == 0)
                {
                    _finisher.ExecuteFinishAsync().Forget();
                    return;
                }

                double untilNextTick = seconds - (remaining - 1);
                int milliseconds = (int)Math.Ceiling(untilNextTick * 1000);
                await UniTask.Delay(milliseconds, cancellationToken: token);
            }
        }

        private void Stop()
        {
            _countdown?.Cancel();
            _countdown?.Dispose();
            _countdown = null;
        }
    }
}
