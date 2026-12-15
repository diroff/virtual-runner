using Abstractions.Interfaces;
using Data.Haptics;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Components.Health.View
{
    public sealed class DamageHapticHandler : MonoBehaviour
    {
        [SerializeField] private HealthComponent _health;
        [SerializeField] private HapticPulse _pulse = new(0.75f, 0.18f);

        [Inject] private IHapticsService _haptics;

        private void OnEnable()
        {
            _health.OnDamage += HandleDamage;
        }

        private void OnDisable()
        {
            _health.OnDamage -= HandleDamage;
        }

        private void HandleDamage(GameObject sender)
        {
            _haptics.Play(HapticHand.Both, _pulse);
        }
    }
}
