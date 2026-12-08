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
            _button = GetComponent<UIButtonBase>();
        }

        protected virtual void OnEnable()
        {
            _button.OnClickStarted += PlayAudio;
        }

        protected virtual void OnDisable()
        {
            _button.OnClickStarted -= PlayAudio;
        }

        protected abstract void PlayAudio();
    }
}
