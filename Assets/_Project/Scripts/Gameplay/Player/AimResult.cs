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

        /// <summary>True when the aim input itself fires: a stick pushed far enough, or an aiming finger.</summary>
        public bool AutoFire { get; }
    }
}
