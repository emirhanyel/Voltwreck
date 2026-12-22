using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>What <see cref="BossBrain"/> needs to know about the world in one tick.</summary>
    public readonly struct BossSenses
    {
        public BossSenses(float healthRatio, Vector2 toTarget, bool hasLineOfFire, bool hasClearPath, bool canSummon,
            bool dashInterrupted)
        {
            HealthRatio = healthRatio;
            ToTarget = toTarget;
            HasLineOfFire = hasLineOfFire;
            HasClearPath = hasClearPath;
            CanSummon = canSummon;
            DashInterrupted = dashInterrupted;
        }

        /// <summary>HP left, 0..1.</summary>
        public float HealthRatio { get; }

        /// <summary>Vector from the boss to the player.</summary>
        public Vector2 ToTarget { get; }

        /// <summary>No wall in the way of a bullet.</summary>
        public bool HasLineOfFire { get; }

        /// <summary>No wall in the way of the boss's body.</summary>
        public bool HasClearPath { get; }

        /// <summary>Fewer summons alive than the cap.</summary>
        public bool CanSummon { get; }

        /// <summary>The dash hit a wall or the player. Ignored outside a dash.</summary>
        public bool DashInterrupted { get; }
    }
}
