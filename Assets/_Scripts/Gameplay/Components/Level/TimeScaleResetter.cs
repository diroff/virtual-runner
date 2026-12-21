using UnityEngine;

namespace Gameplay.Components.Level
{
    [DefaultExecutionOrder(-1000)]
    public sealed class TimeScaleResetter : MonoBehaviour
    {
        private void Awake()
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }
}
