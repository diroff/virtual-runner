using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.Components.View
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HealthPointView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image _image;
        [SerializeField] private Sprite _filledSprite;
        [SerializeField] private Sprite _emptySprite;

        [Header("Settings")]
        [SerializeField, Min(0f)] private float _duration = 0.2f;
        [SerializeField, Range(0.1f, 1f)] private float _fillScale = 0.8f;
        [SerializeField, Min(1f)] private float _emptyScale = 1.15f;
        [SerializeField] private Ease _ease = Ease.OutQuad;

        private CanvasGroup _canvasGroup;
        private Vector3 _baseScale;
        private Sequence _animation;
        private bool _initialized;
        private bool _visible;
        private bool _filled;

        private void Reset()
        {
            if (_image == null)
                _image = GetComponentInChildren<Image>(true);
        }

        private void Awake()
        {
            Initialize();
        }

        private void OnDisable()
        {
            _animation?.Kill();
            _animation = null;
            if (_initialized)
                transform.localScale = _baseScale;
        }

        public void SetState(bool visible, bool filled, bool animated)
        {
            Initialize();
            if (animated && _visible == visible && _filled == filled)
                return;

            bool wasVisible = _visible;
            _visible = visible;
            _filled = filled;
            _animation?.Kill();
            _animation = null;
            Sprite targetSprite = filled ? _filledSprite : _emptySprite;

            if (!animated || _duration <= 0f || (!visible && !gameObject.activeSelf))
            {
                _image.sprite = targetSprite;
                _canvasGroup.alpha = visible ? 1f : 0f;
                transform.localScale = _baseScale;
                gameObject.SetActive(visible);
                return;
            }

            if (visible && !gameObject.activeSelf)
            {
                _canvasGroup.alpha = 0f;
                transform.localScale = _baseScale * _fillScale;
                gameObject.SetActive(true);
            }

            _animation = DOTween.Sequence().Pause()
                .Append(_canvasGroup.DOFade(visible ? 1f : 0f, _duration).SetEase(_ease));

            if (visible && wasVisible && _image.sprite != targetSprite)
            {
                float halfDuration = _duration * 0.5f;
                _animation.Insert(0f, transform.DOScale(_baseScale * (filled ? _fillScale : _emptyScale),
                    halfDuration).SetEase(_ease));
                _animation.InsertCallback(halfDuration, () => _image.sprite = targetSprite);
                _animation.Insert(halfDuration, transform.DOScale(_baseScale, halfDuration).SetEase(_ease));
            }
            else
            {
                if (visible)
                    _image.sprite = targetSprite;
                _animation.Join(transform.DOScale(visible ? _baseScale : _baseScale * _fillScale,
                    _duration).SetEase(_ease));
            }

            _animation.OnComplete(() =>
            {
                _animation = null;
                if (!visible)
                {
                    _image.sprite = targetSprite;
                    gameObject.SetActive(false);
                }
            });
            _animation.Play();
        }

        private void Initialize()
        {
            if (_initialized)
                return;

            _initialized = true;
            _canvasGroup = GetComponent<CanvasGroup>();
            _baseScale = transform.localScale;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            _image.raycastTarget = false;
        }
    }
}
