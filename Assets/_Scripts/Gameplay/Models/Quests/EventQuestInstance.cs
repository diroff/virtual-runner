using System;
using Abstractions.Interfaces;
using Data.Quests;

namespace Gameplay.Models.Quests
{
    internal sealed class EventQuestInstance<T> : QuestInstance
    {
        private readonly IGameplayEvents _events;
        private readonly Func<T, double> _getAmount;

        public EventQuestInstance(QuestBase definition, QuestEntryData entry, IGameplayEvents events,
            Func<T, double> getAmount) : base(definition, entry)
        {
            _events = events;
            _getAmount = getAmount;
        }

        protected override void Subscribe() => _events.Subscribe<T>(HandleEvent);
        protected override void Unsubscribe() => _events.Unsubscribe<T>(HandleEvent);

        private void HandleEvent(T value) => Advance(_getAmount(value));
    }
}
