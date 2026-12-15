using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Coins")]
    public sealed class CoinQuest : EventQuestBase<CoinsCollected>
    {
        protected override double GetAmount(CoinsCollected value) => value.Amount;
    }
}
