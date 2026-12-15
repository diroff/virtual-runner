using System;
using Data.Quests;
using Gameplay.Models.Quests;

namespace Abstractions.Interfaces
{
    public interface IQuestBoard
    {
        event Action OnBatchChanged;
        event Action<QuestProgress> OnQuestChanged;
        event Action<QuestProgress> OnQuestCompleted;

        QuestProgress GetQuest(QuestDifficulty difficulty);
    }
}
