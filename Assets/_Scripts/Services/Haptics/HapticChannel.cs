using System;
using System.Collections.Generic;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Data.Haptics;
using UnityEngine;
using UnityEngine.XR;

namespace Services.Haptics
{
    internal sealed class HapticChannel
    {
        private const float REFRESH_INTERVAL = 0.04f;
        private const float REFRESH_DURATION = 0.065f;

        private readonly IHapticOutput _output;
        private readonly XRNode _hand;
        private readonly Dictionary<object, float> _loops = new();
        private readonly List<HapticPulseRequest> _pulses = new();
        private bool _isRunning;
        private bool _isPlaying;

        public HapticChannel(IHapticOutput output, XRNode hand)
        {
            _output = output;
            _hand = hand;
        }

        public void Play(HapticPulse pulse)
        {
            if (!(pulse.Amplitude > 0f && pulse.Duration > 0f) || float.IsInfinity(pulse.Duration))
                return;

            _pulses.Add(new HapticPulseRequest(Mathf.Clamp01(pulse.Amplitude),
                Time.realtimeSinceStartupAsDouble + pulse.Duration));
            Refresh();
            EnsureRunning();
        }

        public void StartLoop(object owner, float amplitude)
        {
            if (!(amplitude > 0f))
            {
                StopLoop(owner);
                return;
            }

            _loops[owner] = Mathf.Clamp01(amplitude);
            Refresh();
            EnsureRunning();
        }

        public void StopLoop(object owner)
        {
            if (_loops.Remove(owner))
                Refresh();
        }

        private void EnsureRunning()
        {
            if (_isRunning)
                return;

            _isRunning = true;
            RefreshAsync().Forget();
        }

        private async UniTask RefreshAsync()
        {
            try
            {
                while (_pulses.Count > 0 || _loops.Count > 0)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(REFRESH_INTERVAL), DelayType.Realtime);
                    Refresh();
                }
            }
            finally
            {
                _isRunning = false;
                StopOutput();
            }
        }

        private void Refresh()
        {
            var now = Time.realtimeSinceStartupAsDouble;
            for (int i = _pulses.Count - 1; i >= 0; i--)
                if (_pulses[i].EndTime <= now)
                    _pulses.RemoveAt(i);

#if !UNITY_EDITOR
            if (!Application.isFocused)
            {
                StopOutput();
                return;
            }
#endif

            float amplitude = 0f;
            if (Time.timeScale > 0f)
                foreach (float loopAmplitude in _loops.Values)
                    amplitude = Mathf.Max(amplitude, loopAmplitude);

            float duration = amplitude > 0f ? REFRESH_DURATION : 0f;
            foreach (var pulse in _pulses)
            {
                if (pulse.Amplitude < amplitude)
                    continue;

                float remaining = (float)(pulse.EndTime - now);
                duration = pulse.Amplitude > amplitude ? remaining : Mathf.Max(duration, remaining);
                amplitude = pulse.Amplitude;
            }

            if (amplitude <= 0f)
            {
                StopOutput();
                return;
            }

            if (_output.TryPlay(_hand, amplitude, Mathf.Min(duration, REFRESH_DURATION)))
                _isPlaying = true;
            else
                StopOutput();
        }

        private void StopOutput()
        {
            if (!_isPlaying)
                return;

            _isPlaying = false;
            _output.Stop(_hand);
        }

        private readonly struct HapticPulseRequest
        {
            public float Amplitude { get; }
            public double EndTime { get; }

            public HapticPulseRequest(float amplitude, double endTime)
            {
                Amplitude = amplitude;
                EndTime = endTime;
            }
        }
    }
}
