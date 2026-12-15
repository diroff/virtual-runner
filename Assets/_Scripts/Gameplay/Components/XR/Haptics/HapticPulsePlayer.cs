using Abstractions.Interfaces;
using Data.Haptics;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Components.XR.Haptics
{
    public sealed class HapticPulsePlayer : MonoBehaviour
    {
        [SerializeField] private HapticHand _hand = HapticHand.Right;
        [SerializeField] private HapticPulse _pulse = new(0.4f, 0.08f);

        [Inject] private IHapticsService _haptics;

        public void Play()
        {
            _haptics.Play(_hand, _pulse);
        }
    }
}
