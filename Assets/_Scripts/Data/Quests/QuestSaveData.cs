using System;
using System.Collections.Generic;

namespace Data.Quests
{
    [Serializable]
    public sealed class QuestSaveData
    {
        public List<string> Rotation = new();
        public int NextBatchIndex;
        public List<QuestEntryData> Active = new();
        public long RewardPoints;
    }

    [Serializable]
    public sealed class QuestEntryData
    {
        public string DefinitionId;
        public QuestDifficulty Difficulty;
        public int Target;
        public int RewardPoints;
        public double Progress;
        public bool IsCompleted;
    }
}
