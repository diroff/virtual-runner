using System.Globalization;
using Data.PowerUps;
using Gameplay.Models;
using Reflex.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Mechanics.UI
{
    public sealed class PowerUpShopItemView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PowerUpShopItemData _data;
        [SerializeField] private UIPowerUpUpgradeButton _upgradeButton;
        [SerializeField] private TMP_Text _levelText;

        [Header("Optional References")]
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _durationText;
        [SerializeField] private TMP_Text _chargesText;

        [Header("Formats")]
        [SerializeField] private string _levelFormat = "{0}/{1}";
        [SerializeField] private string _durationFormat = "{0:0.#}";
        [SerializeField] private string _chargesFormat = "{0}";

        [Inject] private PowerUpProgression _progression;

        private void OnEnable()
        {
            _upgradeButton.Bind(_data.Definition);
            _progression.OnLevelChanged += HandleLevelChanged;
            RefreshPresentation();
            RefreshLevel();
        }

        private void OnDisable()
        {
            _progression.OnLevelChanged -= HandleLevelChanged;
        }

        private void HandleLevelChanged(string id, int level)
        {
            if (id == _data.Definition.Id)
                RefreshLevel();
        }

        private void RefreshPresentation()
        {
            if (_nameText != null)
                _nameText.text = _data.DisplayName;

            if (_icon != null)
                _icon.sprite = _data.Icon;
        }

        private void RefreshLevel()
        {
            var definition = _data.Definition;
            int level = _progression.GetLevel(definition);
            _levelText.text = string.Format(_levelFormat, level, definition.MaxLevel);

            if (definition.MaxLevel == 0)
                return;

            var settings = definition.GetSettings(level);
            if (_durationText != null)
                _durationText.text = string.Format(CultureInfo.InvariantCulture, _durationFormat, settings.Duration);

            if (_chargesText != null)
                _chargesText.text = string.Format(_chargesFormat, settings.Charges);
        }
    }
}
