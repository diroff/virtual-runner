using Gameplay.Mechanics.Lifecycle;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Components.View
{
    public sealed class RunTimerView : MonoBehaviour
    {
        [SerializeField] private RunTimer _timer;
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Slider _slider;

        private void OnEnable()
        {
            _timer.OnRemainingChanged += Render;
            Render(_timer.Remaining);
        }

        private void OnDisable()
        {
            _timer.OnRemainingChanged -= Render;
        }

        private void Render(int seconds)
        {
            if (_root.activeSelf != (seconds > 0))
                _root.SetActive(seconds > 0);

            _text.text = $"{seconds / 60:00}:{seconds % 60:00}";
            _slider?.SetValueWithoutNotify(seconds == 0 ? 0f : (float)seconds / _timer.Duration);
        }
    }
}
