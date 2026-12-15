using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// When a ranged enemy shoots: a grace period after spawn, then for each shot a telegraphed
    /// wind-up followed by a cooldown. Plain C#, driven with <see cref="Tick"/>.
    /// </summary>
    /// <remarks>
    /// A wind-up only starts while the target is in range, but once started it always ends in a shot,
    /// even if the target leaves range: the telegraph is a promise the player can learn to read.
    /// The shot is aimed by the caller at the moment <see cref="Tick"/> returns true.
    /// </remarks>
    public sealed class GunnerFireController
    {
        private readonly Countdown _cooldown = new Countdown();
        private readonly Countdown _windUp = new Countdown();
        private readonly float _cooldownSeconds;
        private readonly float _windUpSeconds;
        private readonly float _spawnGraceSeconds;

        /// <param name="cooldownSeconds">Seconds from one shot until the next wind-up may start.</param>
        /// <param name="windUpSeconds">Telegraph duration before each shot.</param>
        /// <param name="spawnGraceSeconds">Seconds after <see cref="Reset"/> before the first wind-up may start.</param>
        public GunnerFireController(float cooldownSeconds, float windUpSeconds, float spawnGraceSeconds)
        {
            _cooldownSeconds = Mathf.Max(0f, cooldownSeconds);
            _windUpSeconds = Mathf.Max(0f, windUpSeconds);
            _spawnGraceSeconds = Mathf.Max(0f, spawnGraceSeconds);
            Reset();
        }

        /// <summary>True while the telegraph is playing.</summary>
        public bool IsWindingUp { get; private set; }

        /// <summary>0 when the wind-up starts (or none is playing), 1 at the moment of the shot.</summary>
        public float WindUpProgress =>
            IsWindingUp && _windUpSeconds > 0f ? 1f - _windUp.Remaining / _windUpSeconds : 0f;

        /// <summary>Back to the just-spawned state: no wind-up, grace period running. Call on every spawn and despawn.</summary>
        public void Reset()
        {
            IsWindingUp = false;
            _windUp.Start(0f);
            _cooldown.Start(_spawnGraceSeconds);
        }

        /// <summary>Advances the timers.</summary>
        /// <param name="deltaTime">Seconds elapsed.</param>
        /// <param name="targetInRange">Whether a new wind-up may start this tick.</param>
        /// <returns>True on the tick the shot should be fired (at most one per tick).</returns>
        public bool Tick(float deltaTime, bool targetInRange)
        {
            if (IsWindingUp)
            {
                if (!_windUp.Tick(deltaTime))
                {
                    return false;
                }

                IsWindingUp = false;
                _cooldown.Start(_cooldownSeconds);
                return true;
            }

            if (!_cooldown.Tick(deltaTime) || !targetInRange)
            {
                return false;
            }

            IsWindingUp = true;
            _windUp.Start(_windUpSeconds);

            // A zero wind-up fires right away instead of waiting a tick.
            if (_windUp.IsDone)
            {
                IsWindingUp = false;
                _cooldown.Start(_cooldownSeconds);
                return true;
            }

            return false;
        }

        /// <summary>Whether <paramref name="target"/> is within <paramref name="range"/> of <paramref name="position"/> (inclusive).</summary>
        public static bool IsInRange(Vector2 position, Vector2 target, float range)
        {
            return (target - position).sqrMagnitude <= range * range;
        }
    }
}
