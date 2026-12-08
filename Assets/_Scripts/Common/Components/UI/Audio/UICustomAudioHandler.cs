using Abstractions.UI;
using UnityEngine;

namespace Common.Components.UI
{
    public sealed class UICustomAudioHandler : UIAudioHandlerBase
    {
        [SerializeField] private AudioClip _clip;

        protected override void PlayAudio()
        {
            AudioEffectsService.PlayCustomSound(_clip);
        }
    }
}
