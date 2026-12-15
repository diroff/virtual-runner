using System;
using Abstractions.Interfaces;
using Gameplay.Models.Quests;

namespace Data.Quests
{
    public abstract class EventQuestBase<T> : QuestBase
    {
        public override Type RotationGroup => typeof(T);

        public sealed override QuestInstance CreateInstance(QuestEntryData entry, IGameplayEvents events)
        {
            return new EventQuestInstance<T>(this, entry, events, GetAmount);
        }

        protected abstract double GetAmount(T value);
    }
}
