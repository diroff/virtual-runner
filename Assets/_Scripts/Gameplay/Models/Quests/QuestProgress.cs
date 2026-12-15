using Data.Quests;

namespace Gameplay.Models.Quests
{
    public readonly struct QuestProgress
    {
        public QuestBase Definition { get; }
        public QuestDifficulty Difficulty { get; }
        public int Target { get; }
        public int RewardPoints { get; }
        public double Progress { get; }
        public bool IsCompleted { get; }
        public bool IsAvailable => Definition != null;

        internal QuestProgress(QuestBase definition, QuestEntryData entry)
        {
            Definition = definition;
            Difficulty = entry.Difficulty;
            Target = entry.Target;
            RewardPoints = entry.RewardPoints;
            Progress = entry.Progress;
            IsCompleted = entry.IsCompleted;
        }
    }
}
