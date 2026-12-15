using Abstractions.Interfaces;
using Reflex.Attributes;
using TMPro;
using UnityEngine;

namespace Gameplay.Components.View
{
    public sealed class QuestPointsTextView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        [Inject] private IQuestRewards _quests;

        private void OnEnable()
        {
            _quests.OnRewardPointsChanged += UpdateText;
            UpdateText(_quests.RewardPoints);
        }

        private void OnDisable()
        {
            _quests.OnRewardPointsChanged -= UpdateText;
        }

        private void UpdateText(long points)
        {
            _text.text = points.ToString();
        }
    }
}
