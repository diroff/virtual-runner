using System;
using System.Linq;
using Abstractions.Interfaces;
using Cysharp.Threading.Tasks;
using Data.Quests;
using Gameplay.Models.Events;
using Gameplay.Models.Quests;

namespace Services
{
    public sealed class QuestService : IQuestBoard, IQuestRewards, IService
    {
        private const float SAVE_INTERVAL = 2f;

        private readonly SaveLoadService _saveLoadService;
        private readonly IGameplayEvents _events;
        private readonly QuestRotation _rotation;
        private readonly QuestInstance[] _quests = new QuestInstance[3];
        private QuestSaveData _data;
        private long _changeRevision;
        private long _savedRevision;
        private bool _isSaveScheduled;
        private bool _isRunning;

        public long RewardPoints => _data?.RewardPoints ?? 0;

        public event Action OnBatchChanged;
        public event Action<QuestProgress> OnQuestChanged;
        public event Action<QuestProgress> OnQuestCompleted;
        public event Action<long> OnRewardPointsChanged;

        public QuestService(SaveLoadService saveLoadService, IGameplayEvents events, QuestCatalog catalog)
        {
            _saveLoadService = saveLoadService;
            _events = events;
            _rotation = new QuestRotation(catalog.Definitions);
        }

        public async UniTask Initialize()
        {
            if (_data != null)
                return;

            _events.Subscribe<RunStarted>(HandleRunStarted);
            _events.Subscribe<RunStopped>(HandleRunStopped);
            _events.Subscribe<RunCheckpointRequested>(HandleCheckpoint);
            _saveLoadService.OnLoaded += HandleLoaded;
            HandleLoaded();
            await FlushAsync();
        }

        public QuestProgress GetQuest(QuestDifficulty difficulty)
        {
            return _quests[(int)difficulty]?.Progress ?? default;
        }

        private void HandleLoaded()
        {
            ClearInstances();
            _data = _saveLoadService.Data.Quests ??= new QuestSaveData();
            _savedRevision = ++_changeRevision;
            _data.RewardPoints = Math.Max(0, _data.RewardPoints);

            if (!_rotation.IsValidBatch(_data))
            {
                _data.Rotation = _rotation.CreateOrder();
                _data.NextBatchIndex = 0;
                CreateNextBatch();
                RequestSave();
            }
            else
                CreateInstances();

            OnBatchChanged?.Invoke();
            OnRewardPointsChanged?.Invoke(RewardPoints);
        }

        private void HandleRunStarted(RunStarted run)
        {
            if (_isRunning)
                return;

            _isRunning = true;
            foreach (var quest in _quests)
            {
                if (run.IsNewRun)
                    quest.BeginRun();
                quest.StartListening();
            }
        }

        private void HandleRunStopped(RunStopped run)
        {
            _isRunning = false;
            foreach (var quest in _quests)
                quest.StopListening();

            FlushAsync().Forget();
        }

        private void HandleCheckpoint(RunCheckpointRequested checkpoint) => FlushAsync().Forget();

        private void HandleQuestChanged(QuestInstance quest, bool displayChanged)
        {
            if (quest.IsCompleted)
            {
                Complete(quest.Progress);
                return;
            }

            RequestSave();
            if (displayChanged)
                OnQuestChanged?.Invoke(quest.Progress);
        }

        private void Complete(QuestProgress completed)
        {
            _data.RewardPoints += completed.RewardPoints;
            bool batchCompleted = _quests.All(quest => quest.IsCompleted);
            if (batchCompleted)
                CreateNextBatch();

            RequestSave();
            FlushAsync().Forget();
            OnRewardPointsChanged?.Invoke(RewardPoints);
            OnQuestChanged?.Invoke(completed);
            OnQuestCompleted?.Invoke(completed);
            if (batchCompleted)
                OnBatchChanged?.Invoke();
        }

        private void CreateNextBatch()
        {
            ClearInstances();
            if (_data.NextBatchIndex == _rotation.Count)
            {
                _data.Rotation = _rotation.CreateOrder();
                _data.NextBatchIndex = 0;
            }

            _data.Active = _rotation.CreateBatch(_data.Rotation, _data.NextBatchIndex++);
            CreateInstances();
        }

        private void CreateInstances()
        {
            foreach (var entry in _data.Active)
            {
                var quest = _rotation.GetDefinition(entry.DefinitionId).CreateInstance(entry, _events);
                _quests[(int)entry.Difficulty] = quest;
                quest.OnChanged += HandleQuestChanged;
                if (_isRunning)
                    quest.StartListening();
            }
        }

        private void ClearInstances()
        {
            for (int i = 0; i < _quests.Length; i++)
            {
                var quest = _quests[i];
                if (quest == null)
                    continue;

                quest.StopListening();
                quest.OnChanged -= HandleQuestChanged;
                _quests[i] = null;
            }
        }

        private void RequestSave()
        {
            _changeRevision++;
            if (!_isSaveScheduled)
                SavePendingAsync().Forget();
        }

        private async UniTask SavePendingAsync()
        {
            _isSaveScheduled = true;
            try
            {
                while (_savedRevision != _changeRevision)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(SAVE_INTERVAL), ignoreTimeScale: true);
                    if (!await FlushAsync())
                        return;
                }
            }
            finally
            {
                _isSaveScheduled = false;
            }
        }

        private async UniTask<bool> FlushAsync()
        {
            long revision = _changeRevision;
            if (_savedRevision == revision)
                return true;

            if (!await _saveLoadService.TrySaveAsync())
                return false;

            _savedRevision = Math.Max(_savedRevision, revision);
            return true;
        }
    }
}
