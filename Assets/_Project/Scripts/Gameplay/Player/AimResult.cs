using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>The outcome of one aim resolution.</summary>
    public readonly struct AimResult
    {
        public AimResult(Vector2 direction, bool autoFire)
        {
            Direction = direction;
            AutoFire = autoFire;
        }

        /// <summary>Normalized aim direction.</summary>
        public Vector2 Direction { get; }

        /// <summary>True when the aim stick is pushed far enough to fire on its own.</summary>
        public bool AutoFire { get; }
    }
}
