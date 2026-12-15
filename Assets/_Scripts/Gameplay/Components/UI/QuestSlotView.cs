using System;
using Abstractions.Interfaces;
using Data.Quests;
using Gameplay.Models.Quests;
using Reflex.Attributes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Components.UI
{
    public sealed class QuestSlotView : MonoBehaviour
    {
        [SerializeField] private QuestDifficulty _difficulty;

        [Header("Optional References")]
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private TMP_Text _rewardText;

        [SerializeField] private Slider _progressSlider;
        [SerializeField] private Image _progressFill;
        [SerializeField] private Image _icon;
        [SerializeField] private GameObject _completedRoot;

        [Header("Formats")]
        [SerializeField] private string _progressFormat = "{0}/{1}";
        [SerializeField] private string _rewardFormat = "+{0}";

        [Inject] private IQuestBoard _quests;

        private void OnEnable()
        {
            _quests.OnBatchChanged += Refresh;
            _quests.OnQuestChanged += HandleQuestChanged;
            Refresh();
        }

        private void OnDisable()
        {
            _quests.OnBatchChanged -= Refresh;
            _quests.OnQuestChanged -= HandleQuestChanged;
        }

        private void Refresh()
        {
            var quest = _quests.GetQuest(_difficulty);
            if (!quest.IsAvailable)
                return;

            if (_descriptionText != null)
                _descriptionText.text = string.Format(quest.Definition.DescriptionFormat, quest.Target);
            if (_rewardText != null)
                _rewardText.text = string.Format(_rewardFormat, quest.RewardPoints);
            if (_icon != null)
                _icon.sprite = quest.Definition.Icon;

            UpdateProgress(quest);
        }

        private void HandleQuestChanged(QuestProgress quest)
        {
            if (quest.Difficulty == _difficulty)
                UpdateProgress(quest);
        }

        private void UpdateProgress(QuestProgress quest)
        {
            if (_progressText != null)
                _progressText.text = string.Format(_progressFormat, Math.Floor(quest.Progress), quest.Target);

            float progress = (float)(quest.Progress / quest.Target);
            if (_progressSlider != null)
                _progressSlider.SetValueWithoutNotify(Mathf.Lerp(_progressSlider.minValue, _progressSlider.maxValue, progress));
            if (_progressFill != null)
                _progressFill.fillAmount = progress;
            if (_completedRoot != null)
                _completedRoot.SetActive(quest.IsCompleted);
        }
    }
}
