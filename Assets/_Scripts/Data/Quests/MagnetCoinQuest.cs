using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Magnet Coins")]
    public sealed class MagnetCoinQuest : EventQuestBase<MagnetCoinCollected>
    {
        protected override double GetAmount(MagnetCoinCollected value) => 1;
    }
}
