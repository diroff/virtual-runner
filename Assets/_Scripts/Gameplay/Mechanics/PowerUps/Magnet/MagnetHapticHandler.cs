using Abstractions.Interfaces;
using Data.Haptics;
using Gameplay.Mechanics.PowerUps.Effects;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Magnet
{
    public sealed class MagnetHapticHandler : MonoBehaviour
    {
        [SerializeField] private MagnetBeamEffect _magnet;
        [SerializeField] private HapticHand _hand = HapticHand.Left;
        [SerializeField, Range(0f, 1f)] private float _amplitude = 0.16f;

        [Inject] private IHapticsService _haptics;

        private void OnEnable()
        {
            _magnet.OnBeamActiveChanged += HandleBeamActiveChanged;
            HandleBeamActiveChanged(_magnet.IsBeamActive);
        }

        private void OnDisable()
        {
            _magnet.OnBeamActiveChanged -= HandleBeamActiveChanged;
            _haptics.StopLoop(this);
        }

        private void HandleBeamActiveChanged(bool isActive)
        {
            if (isActive)
                _haptics.StartLoop(this, _hand, _amplitude);
            else
                _haptics.StopLoop(this);
        }
    }
}
