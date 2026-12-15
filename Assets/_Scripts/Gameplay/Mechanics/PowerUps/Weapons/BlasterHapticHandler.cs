using Abstractions.Interfaces;
using Data.Haptics;
using Reflex.Attributes;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Weapons
{
    public sealed class BlasterHapticHandler : MonoBehaviour
    {
        [SerializeField] private BlasterBase _blaster;
        [SerializeField] private HapticPulse _pulse = new(0.6f, 0.07f);

        [Inject] private IHapticsService _haptics;

        private void OnEnable()
        {
            _blaster.OnShot += HandleShot;
        }

        private void OnDisable()
        {
            _blaster.OnShot -= HandleShot;
        }

        private void HandleShot()
        {
            _haptics.Play(HapticHand.Right, _pulse);
        }
    }
}
