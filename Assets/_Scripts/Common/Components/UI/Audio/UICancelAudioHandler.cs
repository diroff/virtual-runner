using Abstractions.UI;

namespace Common.Components.UI
{
    public sealed class UICancelAudioHandler : UIAudioHandlerBase
    {
        protected override void PlayAudio()
        {
            AudioEffectsService.PlayUICancel();
        }
    }
}
