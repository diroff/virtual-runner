using Abstractions.Interfaces;
using Gameplay.Mechanics.PowerUps.Effects;
using Gameplay.Models.Events;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Progression.Handlers
{
    public sealed class ShieldDamageEventsHandler : MonoBehaviour
    {
        [SerializeField] private ShieldProtectionEffect[] _shieldEffects;

        [Inject] private IGameplayEvents _events;

        private void OnEnable()
        {
            foreach (var shield in _shieldEffects)
                shield.OnHitPrevented += HandleDamagePrevented;
        }

        private void OnDisable()
        {
            foreach (var shield in _shieldEffects)
                shield.OnHitPrevented -= HandleDamagePrevented;
        }

        private void HandleDamagePrevented(float amount, GameObject sender) =>
            _events.Publish(new ShieldDamagePrevented(amount, sender));
    }
}
