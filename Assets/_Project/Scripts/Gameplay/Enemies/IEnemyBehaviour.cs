using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// A part of an enemy's behaviour (movement, shooting, ...) that <see cref="Enemy"/> drives through
    /// the pooled life cycle. Implement it on a component of the enemy's root GameObject.
    /// </summary>
    /// <remarks>
    /// Only the life cycle goes through here; each behaviour keeps its own Update/FixedUpdate, active
    /// while it has a target. Different prefabs combine different behaviours, and Enemy doesn't
    /// need to know which ones.
    /// </remarks>
    public interface IEnemyBehaviour
    {
        /// <summary>One-time setup with the enemy's runtime stats, right after instantiation.</summary>
        void Initialize(EnemyStats stats);

        /// <summary>A fresh life starts: reset every per-life state and start acting on <paramref name="target"/>.</summary>
        void OnSpawn(Transform target);

        /// <summary>The enemy died or is going back to the pool: stop and clear per-life state.</summary>
        void OnDespawn();
    }
}
