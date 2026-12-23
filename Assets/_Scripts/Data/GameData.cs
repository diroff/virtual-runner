using System;
using System.Collections.Generic;
using Data.Quests;

namespace Data
{
    [Serializable]
    public class GameData
    {
        public ProgressData Progress = new();
        public SettingsData Settings = new();
        public PowerUpProgressData PowerUps = new();
        public long WalletBalance;
        public QuestSaveData Quests = new();
    }

    [Serializable]
    public class ProgressData
    {
        public string LastReachedLevelName = string.Empty;
    }

    [Serializable]
    public class SettingsData
    {
        public float MusicVolume = 1f;
        public float SfxVolume = 1f;
        public int? TimeAttackMinutes;
    }
}
namespace Data
{
    [Serializable]
    public class PowerUpProgressData
    {
        public Dictionary<string, int> Levels = new();
    }
}
