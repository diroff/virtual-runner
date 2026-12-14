using System;
using System.Collections.Generic;
using Data.PowerUps;

namespace Gameplay.Models
{
    public sealed class PowerUpProgression
    {
        private Dictionary<string, int> _levels;

        public event Action<string, int> OnLevelChanged;

        public PowerUpProgression(Dictionary<string, int> levels)
        {
            _levels = levels;
        }

        public void ReplaceLevels(Dictionary<string, int> levels)
        {
            if (ReferenceEquals(_levels, levels))
                return;

            var previousLevels = _levels;
            _levels = levels;
            var ids = new HashSet<string>(previousLevels.Keys);
            ids.UnionWith(_levels.Keys);

            foreach (string id in ids)
            {
                int previous = previousLevels.GetValueOrDefault(id, 1);
                int current = _levels.GetValueOrDefault(id, 1);
                if (previous != current)
                    OnLevelChanged?.Invoke(id, current);
            }
        }

        public int GetLevel(PowerUpDefinition definition)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.Id))
                return 1;

            return Math.Max(1, Math.Min(_levels.GetValueOrDefault(definition.Id, 1), definition.MaxLevel));
        }

        public bool TrySetLevel(PowerUpDefinition definition, int level)
        {
            if (definition == null || string.IsNullOrWhiteSpace(definition.Id) ||
                level < 1 || level > definition.MaxLevel)
                return false;

            int previousLevel = GetLevel(definition);
            if (previousLevel == level)
                return false;

            _levels[definition.Id] = level;
            OnLevelChanged?.Invoke(definition.Id, level);
            return true;
        }
    }
}
