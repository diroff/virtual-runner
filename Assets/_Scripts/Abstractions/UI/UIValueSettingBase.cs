using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Abstractions.UI
{
    public abstract class UIValueSettingBase : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _valueText;

        [Header("Settings")]
        [SerializeField, Min(0.001f)] private float _step = 0.05f;
        [SerializeField] private string _valueFormat = "{0:P0}";

        protected abstract float Value { get; }

        protected virtual void Reset()
        {
            if (_slider == null)
                _slider = GetComponentInChildren<Slider>(true);
        }

        protected virtual void OnEnable()
        {
            Subscribe();
            _slider.onValueChanged.AddListener(ChangeValue);
            Refresh(Value);
        }

        protected virtual void OnDisable()
        {
            _slider.onValueChanged.RemoveListener(ChangeValue);
            Unsubscribe();
        }

        public void Increase() => ChangeValue(Value + _step);
        public void Decrease() => ChangeValue(Value - _step);

        protected abstract void Subscribe();
        protected abstract void Unsubscribe();
        protected abstract void SetValue(float value);

        protected void Refresh(float value)
        {
            _slider.SetValueWithoutNotify(value);
            if (_valueText != null)
                _valueText.text = string.Format(_valueFormat, value);
        }

        private void ChangeValue(float value)
        {
            value = Mathf.Clamp(value, _slider.minValue, _slider.maxValue);
            if (_slider.wholeNumbers)
                value = Mathf.Round(value);
            SetValue(value);
            if (!Mathf.Approximately(_slider.value, Value))
                Refresh(Value);
        }
    }
}
