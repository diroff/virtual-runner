using System;
using System.Collections.Generic;
using UnityEngine;

namespace Data.Quests
{
    [CreateAssetMenu(menuName = "Data/Quests/Catalog")]
    public sealed class QuestCatalog : ScriptableObject
    {
        [SerializeField] private QuestBase[] _definitions = Array.Empty<QuestBase>();

        public IReadOnlyList<QuestBase> Definitions => _definitions;
    }
}
