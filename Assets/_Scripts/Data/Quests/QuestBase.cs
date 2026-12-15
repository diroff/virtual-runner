using System;
using Abstractions.Interfaces;
using Gameplay.Models.Quests;
using UnityEngine;

namespace Data.Quests
{
    public abstract class QuestBase : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private QuestScope _scope;

        [Header("Presentation")]
        [SerializeField] private string _descriptionFormat = "{0}";
        [SerializeField] private Sprite _icon;

        [Header("Difficulty")]
        [SerializeField] private QuestLevelSettings _easy;
        [SerializeField] private QuestLevelSettings _medium;
        [SerializeField] private QuestLevelSettings _hard;

        public string Id => _id;
        public QuestScope Scope => _scope;
        public string DescriptionFormat => _descriptionFormat;
        public Sprite Icon => _icon;
        public virtual Type RotationGroup => GetType();

        public QuestLevelSettings GetSettings(QuestDifficulty difficulty)
        {
            return difficulty switch
            {
                QuestDifficulty.Easy => _easy,
                QuestDifficulty.Medium => _medium,
                QuestDifficulty.Hard => _hard,
                _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
            };
        }

        public abstract QuestInstance CreateInstance(QuestEntryData entry, IGameplayEvents events);
    }
}
