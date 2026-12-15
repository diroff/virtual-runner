using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Power Ups")]
    public sealed class PowerUpQuest : EventQuestBase<PowerUpCollected>
    {
        protected override double GetAmount(PowerUpCollected value) => 1;
    }
}
