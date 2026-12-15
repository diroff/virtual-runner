using Reflex.Attributes;
using Services;
using UnityEngine;

namespace Abstractions.UI
{
    [DisallowMultipleComponent]
    public abstract class UIAudioHandlerBase : MonoBehaviour
    {
        [SerializeField] private UIButtonBase _button;

        [Inject] protected AudioEffectsService AudioEffectsService;

        protected virtual void Reset()
        {
            if (_button == null)
                _button = GetComponentInParent<UIButtonBase>(true);
        }

        protected virtual void OnEnable()
        {
            if (_button == null)
                _button = GetComponentInParent<UIButtonBase>(true);

            _button.OnClickStarted += PlayAudio;
        }

        protected virtual void OnDisable()
        {
            _button.OnClickStarted -= PlayAudio;
        }

        protected abstract void PlayAudio();
    }
}
