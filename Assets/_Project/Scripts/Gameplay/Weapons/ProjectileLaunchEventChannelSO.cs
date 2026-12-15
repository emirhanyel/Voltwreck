using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Asks a scene <see cref="ChannelProjectileLauncher"/> to fire a projectile. Lets pooled prefabs
    /// (enemies) shoot without referencing a scene pool, which a prefab can't do.
    /// Lives in Gameplay: only gameplay code launches projectiles.
    /// </summary>
    [CreateAssetMenu(fileName = "ProjectileLaunchChannel", menuName = "Voltwreck/Events/Projectile Launch Channel")]
    public sealed class ProjectileLaunchEventChannelSO : EventChannelSO<ProjectileLaunchRequest>
    {
    }
}
