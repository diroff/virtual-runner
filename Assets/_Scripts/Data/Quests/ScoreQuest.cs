using Gameplay.Models.Events;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Score")]
    public sealed class ScoreQuest : EventQuestBase<ScoreEarned>
    {
        protected override double GetAmount(ScoreEarned value) => value.Amount;
    }
}
