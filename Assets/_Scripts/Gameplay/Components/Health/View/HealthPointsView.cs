using System.Collections.Generic;
using Abstractions.Components.View;
using Gameplay.Components.Health;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class HealthPointsView : BaseHealthView
    {
        [Header("References")]
        [SerializeField] private Transform _container;
        [SerializeField] private HealthPointView _pointPrefab;

        [Header("Settings")]
        [SerializeField, Min(0.01f)] private float _healthPerPoint = 1f;

        private readonly List<HealthPointView> _points = new();

        private void Reset()
        {
            if (Health == null)
                Health = GetComponentInParent<HealthComponent>(true);
            if (_container == null)
                _container = transform;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            InitializeHealthView();
        }

        protected override void InitializeHealthView()
        {
            Render(Health.CurrentHealth, Health.MaxHealth, false);
        }

        protected override void UpdateHealthView(float currentValue, float maxValue)
        {
            Render(currentValue, maxValue, true);
        }

        private void Render(float currentValue, float maxValue, bool animated)
        {
            int capacity = Mathf.Max(0, Mathf.CeilToInt(maxValue / _healthPerPoint));
            int filled = Mathf.Clamp(Mathf.CeilToInt(currentValue / _healthPerPoint), 0, capacity);

            while (_points.Count < capacity)
            {
                var point = Instantiate(_pointPrefab, _container);
                point.SetState(false, false, false);
                _points.Add(point);
            }

            for (int i = 0; i < _points.Count; i++)
                _points[i].SetState(i < capacity, i < filled, animated);
        }
    }
}
