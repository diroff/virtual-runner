using Abstractions.Interfaces;
using Abstractions.UI;
using Data.Haptics;
using Reflex.Attributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Common.Components.UI.Haptics
{
    [DisallowMultipleComponent]
    public sealed class UIButtonHoverHapticHandler : MonoBehaviour
    {
        [SerializeField] private UIButtonBase _button;
        [SerializeField] private HapticPulse _pulse = new(0.18f, 0.025f);

        [Inject] private IHapticsService _haptics;

        private void Reset()
        {
            if (_button == null)
                _button = GetComponentInParent<UIButtonBase>(true);
        }

        private void OnEnable()
        {
            if (_button == null)
                _button = GetComponentInParent<UIButtonBase>(true);

            _button.OnPointerEntered += HandlePointerEntered;
        }

        private void OnDisable()
        {
            _button.OnPointerEntered -= HandlePointerEntered;
        }

        private void HandlePointerEntered(PointerEventData eventData)
        {
            if (eventData is not TrackedDeviceEventData trackedData ||
                trackedData.interactor is not IXRInteractor interactor)
                return;

            switch (interactor.handedness)
            {
                case InteractorHandedness.Left:
                    _haptics.Play(HapticHand.Left, _pulse);
                    break;
                case InteractorHandedness.Right:
                    _haptics.Play(HapticHand.Right, _pulse);
                    break;
            }
        }
    }
}
