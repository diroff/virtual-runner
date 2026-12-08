using Gameplay.Components.Audio;
using UnityEngine;

namespace Gameplay.Components.Health.View
{
    public class HealthChangeHandler : MonoBehaviour
    {
        [SerializeField] private HealthComponent _health;
        [SerializeField] private AudioPlayer _hitAudioPlayer;

        private float _lastValue;

        private void OnEnable()
        {
            _health.OnHealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            _health.OnHealthChanged -= OnHealthChanged;
        }

        private void OnHealthChanged(float current, float maxHealth)
        {
            if (_lastValue == 0)
                return;

            if (current > _lastValue)
                return;

            _hitAudioPlayer?.PlayOneShot();
        }
    }
}