using System;
using Data.Quests;

namespace Gameplay.Models.Quests
{
    public abstract class QuestInstance
    {
        private readonly QuestEntryData _entry;

        public QuestBase Definition { get; }
        public QuestProgress Progress => new(Definition, _entry);
        public bool IsCompleted => _entry.IsCompleted;
        public bool IsListening { get; private set; }

        public event Action<QuestInstance, bool> OnChanged;

        protected QuestInstance(QuestBase definition, QuestEntryData entry)
        {
            Definition = definition;
            _entry = entry;
        }

        public void StartListening()
        {
            if (IsListening || IsCompleted)
                return;

            IsListening = true;
            Subscribe();
        }

        public void StopListening()
        {
            if (!IsListening)
                return;

            IsListening = false;
            Unsubscribe();
        }

        public void BeginRun()
        {
            if (Definition.Scope != QuestScope.SingleRun || IsCompleted || _entry.Progress == 0)
                return;

            _entry.Progress = 0;
            OnChanged?.Invoke(this, true);
        }

        protected void Advance(double amount)
        {
            if (!IsListening || IsCompleted || amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
                return;

            double previous = _entry.Progress;
            _entry.Progress = Math.Min(_entry.Target, previous + amount);
            if (previous == _entry.Progress)
                return;

            _entry.IsCompleted = _entry.Progress == _entry.Target;
            if (IsCompleted)
                StopListening();

            OnChanged?.Invoke(this, IsCompleted || Math.Floor(previous) != Math.Floor(_entry.Progress));
        }

        protected abstract void Subscribe();
        protected abstract void Unsubscribe();
    }
}
