using Gameplay.Components.Audio;
using UnityEngine;

namespace Gameplay.Mechanics.PowerUps.Weapons
{
    public class BlasterView : MonoBehaviour
    {
        [SerializeField] private BlasterBase _blaster;
        [SerializeField] private ParticleSystem _shotEffect;
        [SerializeField] private AudioPlayer _shotAudioPlayer;

        private void OnEnable()
        {
            _blaster.OnShot += OnShot;
        }

        private void OnDisable()
        {
            _blaster.OnShot -= OnShot;
        }

        private void OnShot()
        {
            _shotEffect?.Play();
            _shotAudioPlayer?.Play();
        }
    }
}