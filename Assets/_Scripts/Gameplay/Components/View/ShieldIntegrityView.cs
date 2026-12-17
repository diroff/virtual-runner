using DG.Tweening;
using Gameplay.Mechanics.PowerUps.Lifetimes;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class ShieldIntegrityView : MonoBehaviour
    {
        private static readonly int INTEGRITY_ID = Shader.PropertyToID("_Integrity");
        private static readonly int IMPACT_ID = Shader.PropertyToID("_Impact");

        [Header("References")]
        [SerializeField] private ChargePowerUpLifetime _lifetime;
        [SerializeField] private Renderer[] _renderers;

        [Header("Settings")]
        [SerializeField, Min(0f)] private float _transitionDuration = 0.25f;
        [SerializeField] private Ease _ease = Ease.OutQuad;

        [Header("Impact")]
        [SerializeField, Range(0f, 1f)] private float _impactPeak = 1f;
        [SerializeField, Min(0f)] private float _impactDuration = 0.18f;
        [SerializeField] private Ease _impactEase = Ease.OutQuad;

        private MaterialPropertyBlock _properties;
        private Sequence _animation;
        private float _integrity;
        private float _targetIntegrity;
        private float _impact;

        private void Reset()
        {
            if (_lifetime == null)
                _lifetime = GetComponentInParent<ChargePowerUpLifetime>(true);
            if (_renderers == null || _renderers.Length == 0)
                _renderers = GetComponentsInChildren<Renderer>(true);
        }

        private void Awake()
        {
            _properties = new MaterialPropertyBlock();
        }

        private void OnEnable()
        {
            _lifetime.OnChanged += HandleChanged;
            _targetIntegrity = GetIntegrity();
            _integrity = _targetIntegrity;
            _impact = 0f;
            ApplyProperties();
            SetVisible(_integrity > 0f);
        }

        private void OnDisable()
        {
            _lifetime.OnChanged -= HandleChanged;
            _animation?.Kill();
            _animation = null;
            SetVisible(false);
        }

        private float GetIntegrity()
        {
            return _lifetime.IsRunning && _lifetime.InitialCapacity > 0
                ? Mathf.Clamp01((float)_lifetime.Charges / _lifetime.InitialCapacity)
                : 0f;
        }

        private void HandleChanged()
        {
            float target = GetIntegrity();
            if (Mathf.Approximately(target, _targetIntegrity))
                return;

            bool damaged = target < _targetIntegrity;
            _targetIntegrity = target;
            _animation?.Kill();
            _animation = null;

            if (target > 0f || _integrity > 0f)
                SetVisible(true);

            if (damaged)
                _impact = _impactPeak;
            ApplyProperties();

            if (_transitionDuration <= 0f && _impactDuration <= 0f)
            {
                _integrity = target;
                _impact = 0f;
                CompleteTransition();
                return;
            }

            _animation = DOTween.Sequence().Pause()
                .Join(DOTween.To(() => _integrity, value => _integrity = value,
                    target, _transitionDuration).SetEase(_ease))
                .Join(DOTween.To(() => _impact, value => _impact = value,
                    0f, _impactDuration).SetEase(_impactEase))
                .OnUpdate(ApplyProperties)
                .OnComplete(CompleteTransition);
            _animation.Play();
        }

        private void CompleteTransition()
        {
            _animation = null;
            _integrity = _targetIntegrity;
            _impact = 0f;
            ApplyProperties();
            if (_targetIntegrity <= 0f)
                SetVisible(false);
        }

        private void ApplyProperties()
        {
            foreach (var renderer in _renderers)
            {
                renderer.GetPropertyBlock(_properties);
                _properties.SetFloat(INTEGRITY_ID, _integrity);
                _properties.SetFloat(IMPACT_ID, _impact);
                renderer.SetPropertyBlock(_properties);
            }
        }

        private void SetVisible(bool visible)
        {
            foreach (var renderer in _renderers)
                renderer.enabled = visible;
        }
    }
}
