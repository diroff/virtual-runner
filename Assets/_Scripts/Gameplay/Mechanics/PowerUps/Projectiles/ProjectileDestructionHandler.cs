using System;
using System.Collections.Generic;
using Abstractions.Interfaces;
using Gameplay.Models.Events;
using Reflex.Attributes;
using Services;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Projectiles
{
    public sealed class ProjectileDestructionHandler : MonoBehaviour
    {
        [Inject] private PoolService _poolService;
        [Inject] private PowerUpContext _context;
        [Inject] private IGameplayEvents _events;

        private readonly HashSet<IProjectileDestructionSource> _sources = new();

        public event Action<GameObject, GameObject> OnTargetDestroyed;

        private void OnEnable()
        {
            _poolService.SubscribeToCreated<IProjectileDestructionSource>(HandleCreated);
        }

        private void OnDisable()
        {
            _poolService.UnsubscribeFromCreated<IProjectileDestructionSource>(HandleCreated);
            foreach (var source in _sources)
                source.OnTargetDestroyed -= HandleDestroyed;

            _sources.Clear();
        }

        private void HandleCreated(IProjectileDestructionSource source)
        {
            if (_sources.Add(source))
                source.OnTargetDestroyed += HandleDestroyed;
        }

        private void HandleDestroyed(GameObject target, GameObject sender)
        {
            OnTargetDestroyed?.Invoke(target, sender);
            if (sender == _context.Player)
                _events.Publish(new PlayerProjectileTargetDestroyed(target, sender));
        }
    }
}
