using System.Globalization;
using Gameplay.Mechanics.PowerUps.Lifetimes;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class TimedPowerUpTextView : MonoBehaviour
    {
        private const int TENTHS_PER_SECOND = 10;

        [SerializeField] private TimedPowerUpLifetime _lifetime;
        [SerializeField] private TMP_Text _text;

        private int _displayedTenths;

        private void OnEnable()
        {
            _displayedTenths = -1;
            _lifetime.OnChanged += UpdateText;
            _lifetime.OnTick += UpdateText;
            UpdateText();
        }

        private void OnDisable()
        {
            _lifetime.OnChanged -= UpdateText;
            _lifetime.OnTick -= UpdateText;
        }

        private void UpdateText()
        {
            var tenths = Mathf.CeilToInt(_lifetime.Remaining * TENTHS_PER_SECOND);
            if (_displayedTenths == tenths)
                return;

            _displayedTenths = tenths;
            _text.text = (tenths / (double)TENTHS_PER_SECOND).ToString("F1", CultureInfo.InvariantCulture);
        }
    }
}
