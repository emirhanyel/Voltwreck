using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised each time a projectile hits an enemy or a wall. Only projectile prefabs that have this
    /// channel assigned raise it, so enemy bullets can stay silent.
    /// </summary>
    [CreateAssetMenu(fileName = "ProjectileHitChannel", menuName = "Voltwreck/Events/Projectile Hit Channel")]
    public sealed class ProjectileHitEventChannelSO : EventChannelSO<ProjectileHitInfo>
    {
    }
}
