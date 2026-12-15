using Abstractions.Interfaces;
using Data.Haptics;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Effects
{
    public sealed class ShieldHapticHandler : MonoBehaviour
    {
        [SerializeField] private ShieldProtectionEffect _shield;
        [SerializeField] private HapticPulse _pulse = new(0.4f, 0.1f);

        [Inject] private IHapticsService _haptics;

        private void Reset()
        {
            if (_shield == null)
                _shield = GetComponentInParent<ShieldProtectionEffect>(true);
        }

        private void OnEnable() => _shield.OnHitPrevented += HandleHitPrevented;
        private void OnDisable() => _shield.OnHitPrevented -= HandleHitPrevented;

        private void HandleHitPrevented(float amount, GameObject sender)
        {
            _haptics.Play(HapticHand.Both, _pulse);
        }
    }
}
