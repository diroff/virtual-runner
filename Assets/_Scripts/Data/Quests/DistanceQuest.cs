using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Distance")]
    public sealed class DistanceQuest : EventQuestBase<DistanceAdvanced>
    {
        protected override double GetAmount(DistanceAdvanced value) => value.Meters;
    }
}
