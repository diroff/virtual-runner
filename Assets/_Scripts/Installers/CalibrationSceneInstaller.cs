using Gameplay.Mechanics.Calibration;
using Reflex.Core;
using UnityEngine;

namespace Installers
{
    public sealed class CalibrationSceneInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private PlayerCalibrationSession _session;

        public void InstallBindings(ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterValue(_session);
        }
    }
}
