using Gameplay.Components.Health;
using UnityEngine;

namespace Gameplay.Mechanics.Lifecycle
{
    public class GameplayClassicLevelFinisher : GameplayLevelFinisher
    {
        private HealthComponent _playerHealth;

        protected virtual void Awake()
        {
            _playerHealth = Player.GetComponentInChildren<HealthComponent>();
            _playerHealth.OnDied += OnPlayerDied;
        }

        protected virtual void OnDestroy()
        {
            if (_playerHealth != null)
                _playerHealth.OnDied -= OnPlayerDied;
        }

        private void OnPlayerDied(GameObject gameObject, GameObject killer)
        {
            ExecuteFinishAsync().Forget();
        }
    }
}