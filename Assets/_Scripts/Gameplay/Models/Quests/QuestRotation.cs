using System;
using System.Collections.Generic;
using System.Linq;
using Data.Quests;

namespace Gameplay.Models.Quests
{
    internal sealed class QuestRotation
    {
        private readonly Dictionary<string, QuestBase> _definitions;
        private readonly Random _random = new();

        public int Count => _definitions.Count;

        public QuestRotation(IReadOnlyList<QuestBase> definitions)
        {
            if (definitions.Count < 3 || definitions.Any(definition => definition == null ||
                string.IsNullOrWhiteSpace(definition.Id)))
                throw new InvalidOperationException("Quest catalog requires at least three valid definitions.");

            _definitions = definitions.ToDictionary(definition => definition.Id);
            if (definitions.GroupBy(definition => definition.RotationGroup).Any(group => group.Count() > Count / 3))
                throw new InvalidOperationException("Quest catalog cannot form batches with three different quest groups.");

            foreach (var definition in definitions)
                ValidateSettings(definition);
        }

        public QuestBase GetDefinition(string id) => _definitions[id];

        public bool Contains(string id) => id != null && _definitions.ContainsKey(id);

        public List<string> CreateOrder()
        {
            var candidates = _definitions.Values.ToList();
            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int index = _random.Next(i + 1);
                (candidates[i], candidates[index]) = (candidates[index], candidates[i]);
            }

            var order = new List<QuestBase>(Count);
            if (!TryArrange(candidates, order))
                throw new InvalidOperationException("Unable to arrange quest catalog without duplicate quest groups.");

            return order.Select(definition => definition.Id).ToList();
        }

        public bool IsValidOrder(List<string> order)
        {
            if (order == null || order.Count != Count || order.Distinct().Count() != Count || !order.All(Contains))
                return false;

            return HasDistinctNeighbours(order.Select(GetDefinition).ToList());
        }

        public bool IsValidBatch(QuestSaveData data)
        {
            if (!IsValidOrder(data.Rotation) || data.NextBatchIndex < 1 ||
                data.NextBatchIndex > Count || data.Active == null || data.Active.Count != 3)
                return false;

            var expected = CreateBatch(data.Rotation, data.NextBatchIndex - 1);
            for (int i = 0; i < expected.Count; i++)
            {
                var entry = data.Active[i];
                if (entry == null || entry.DefinitionId != expected[i].DefinitionId || entry.Difficulty != expected[i].Difficulty ||
                    entry.Target <= 0 || entry.RewardPoints <= 0 || double.IsNaN(entry.Progress) ||
                    entry.Progress < 0 || entry.Progress > entry.Target || entry.IsCompleted != (entry.Progress == entry.Target))
                    return false;
            }

            return !data.Active.All(entry => entry.IsCompleted);
        }

        public List<QuestEntryData> CreateBatch(List<string> order, int batchIndex)
        {
            var batch = new QuestEntryData[3];
            int start = batchIndex * 3;
            int difficultyOffset = Count % 3 == 0 ? start / Count : 0;

            for (int i = 0; i < batch.Length; i++)
            {
                var definition = GetDefinition(order[(start + i) % Count]);
                var difficulty = (QuestDifficulty)((i + difficultyOffset) % 3);
                var settings = definition.GetSettings(difficulty);
                batch[(int)difficulty] = new QuestEntryData
                {
                    DefinitionId = definition.Id,
                    Difficulty = difficulty,
                    Target = settings.Target,
                    RewardPoints = settings.RewardPoints
                };
            }

            return batch.ToList();
        }

        private static bool TryArrange(List<QuestBase> candidates, List<QuestBase> order)
        {
            if (order.Count == candidates.Count)
                return HasDistinctNeighbours(order);

            var triedGroups = new HashSet<Type>();
            foreach (var candidate in candidates)
            {
                if (order.Contains(candidate) || HasRecentGroup(order, candidate.RotationGroup) ||
                    !triedGroups.Add(candidate.RotationGroup) ||
                    ConflictsWithStart(order, candidate.RotationGroup, candidates.Count))
                    continue;

                order.Add(candidate);
                if (TryArrange(candidates, order))
                    return true;
                order.RemoveAt(order.Count - 1);
            }

            return false;
        }

        private static bool ConflictsWithStart(List<QuestBase> order, Type group, int count)
        {
            if (order.Count == count - 2 && order[0].RotationGroup == group)
                return true;

            return order.Count == count - 1 &&
                   (order[0].RotationGroup == group || order[1].RotationGroup == group);
        }

        private static bool HasRecentGroup(List<QuestBase> order, Type group)
        {
            int count = order.Count;
            return (count > 0 && order[count - 1].RotationGroup == group) ||
                   (count > 1 && order[count - 2].RotationGroup == group);
        }

        private static bool HasDistinctNeighbours(List<QuestBase> order)
        {
            for (int i = 0; i < order.Count; i++)
            {
                var group = order[i].RotationGroup;
                if (group == order[(i + 1) % order.Count].RotationGroup || group == order[(i + 2) % order.Count].RotationGroup)
                    return false;
            }

            return true;
        }

        private static void ValidateSettings(QuestBase definition)
        {
            for (int i = 0; i < 3; i++)
            {
                var settings = definition.GetSettings((QuestDifficulty)i);
                if (settings.Target <= 0 || settings.RewardPoints <= 0)
                    throw new InvalidOperationException($"Quest {definition.Id} has invalid difficulty settings.");
            }
        }
    }
}
