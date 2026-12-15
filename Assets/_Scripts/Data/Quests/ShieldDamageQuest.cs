using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Shield Damage")]
    public sealed class ShieldDamageQuest : EventQuestBase<ShieldDamagePrevented>
    {
        protected override double GetAmount(ShieldDamagePrevented value) => value.Amount;
    }
}
