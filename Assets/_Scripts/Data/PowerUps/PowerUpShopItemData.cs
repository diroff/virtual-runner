using UnityEngine;

namespace Data.PowerUps
{
    [CreateAssetMenu(menuName = "Data/Power Ups/Shop Item")]
    public sealed class PowerUpShopItemData : ScriptableObject
    {
        [SerializeField] private PowerUpDefinition _definition;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _icon;

        public PowerUpDefinition Definition => _definition;
        public string DisplayName => _displayName;
        public Sprite Icon => _icon;
    }
}
