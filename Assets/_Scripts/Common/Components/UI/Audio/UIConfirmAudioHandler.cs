using Abstractions.UI;

namespace Common.Components.UI
{
    public sealed class UIConfirmAudioHandler : UIAudioHandlerBase
    {
        protected override void PlayAudio()
        {
            AudioEffectsService.PlayUIConfirm();
        }
    }
}
