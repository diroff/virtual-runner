using System;
using UnityEngine;

namespace Abstractions.Interfaces
{
    public interface IProjectileDestructionSource
    {
        event Action<GameObject, GameObject> OnTargetDestroyed;
    }
}
