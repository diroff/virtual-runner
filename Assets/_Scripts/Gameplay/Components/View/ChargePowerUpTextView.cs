using System.Globalization;
using Gameplay.Mechanics.PowerUps.Lifetimes;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class ChargePowerUpTextView : MonoBehaviour
    {
        [SerializeField] private ChargePowerUpLifetime _lifetime;
        [SerializeField] private TMP_Text _text;

        private int _displayedCharges;

        private void OnEnable()
        {
            _displayedCharges = -1;
            _lifetime.OnChanged += UpdateText;
            UpdateText();
        }

        private void OnDisable()
        {
            _lifetime.OnChanged -= UpdateText;
        }

        private void UpdateText()
        {
            var charges = _lifetime.Charges;
            if (_displayedCharges == charges)
                return;

            _displayedCharges = charges;
            _text.text = charges.ToString(CultureInfo.InvariantCulture);
        }
    }
}
