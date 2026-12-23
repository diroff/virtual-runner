using DG.Tweening;
using UnityEngine;

namespace Common.Components.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class UIButtonInteractableDelay : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _delaySeconds = 2f;

        private CanvasGroup _group;
        private Tween _delay;
        private bool _wasInteractable;
        private bool _blockedRaycasts;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
        }

        private void OnEnable()
        {
            if (_delaySeconds <= 0f)
                return;

            _wasInteractable = _group.interactable;
            _blockedRaycasts = _group.blocksRaycasts;
            _group.interactable = false;
            _group.blocksRaycasts = false;
            _delay = DOVirtual.DelayedCall(_delaySeconds, Restore, true);
        }

        private void OnDisable()
        {
            if (_delay == null)
                return;

            _delay.Kill();
            Restore();
        }

        private void Restore()
        {
            _delay = null;
            _group.blocksRaycasts = _blockedRaycasts;
            _group.interactable = _wasInteractable;
        }
    }
}
