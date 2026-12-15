using System;
using UnityEngine;

namespace Data.Quests
{
    [Serializable]
    public struct QuestLevelSettings
    {
        [SerializeField, Min(1)] private int _target;
        [SerializeField, Min(1)] private int _rewardPoints;

        public int Target => _target;
        public int RewardPoints => _rewardPoints;
    }
}
