using System;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.Lifecycle
{
    public sealed class RunDuration : MonoBehaviour
    {
        private const int SAVE_DELAY_MS = 250;

        [SerializeField, Range(1, 10)] private int _minutes = 3;

        [Inject] private SaveLoadService _saveLoadService;

        private int _revision;

        public int Minutes => Mathf.Clamp(_saveLoadService.Data.Settings.TimeAttackMinutes ?? _minutes, 1, 10);
        public event Action<float> OnMinutesChanged;

        public void SetMinutes(int minutes)
        {
            minutes = Mathf.Clamp(minutes, 1, 10);
            if (Minutes == minutes)
                return;

            _saveLoadService.Data.Settings.TimeAttackMinutes = minutes;
            SaveSelectionAsync(++_revision).Forget();
            OnMinutesChanged?.Invoke(minutes);
        }

        private async UniTask SaveSelectionAsync(int revision)
        {
            await UniTask.Delay(SAVE_DELAY_MS, ignoreTimeScale: true);
            if (revision == _revision)
                await _saveLoadService.TrySaveAsync();
        }
    }
}
