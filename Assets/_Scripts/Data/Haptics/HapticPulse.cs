using System;
using UnityEngine;

namespace Data.Haptics
{
    [Serializable]
    public struct HapticPulse
    {
        [SerializeField, Range(0f, 1f)] private float _amplitude;
        [SerializeField, Min(0.01f)] private float _duration;

        public float Amplitude => _amplitude;
        public float Duration => _duration;

        public HapticPulse(float amplitude, float duration)
        {
            _amplitude = amplitude;
            _duration = duration;
        }
    }
}
