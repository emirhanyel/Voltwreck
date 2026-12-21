using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// The Charger's attack cycle: Approach -> WindUp -> Dash -> Recover -> Approach.
    /// Plain C#, driven with <see cref="Tick"/>, so it can be unit tested.
    /// </summary>
    /// <remarks>
    /// The dash direction is locked when the wind-up starts, toward where the target was then: the
    /// telegraph shows where the dash will go, and the player dodges by moving off that line.
    /// A started wind-up always ends in a dash (the telegraph is a promise).
    /// At most one phase change happens per tick; time left over in that tick is dropped.
    /// </remarks>
    public sealed class ChargerBrain
    {
        // Shorter than this, a vector to the target has no usable direction.
        private const float MinDirectionSqr = 1e-6f;

        private readonly Countdown _timer = new Countdown();
        private readonly Countdown _grace = new Countdown();
        private readonly float _triggerRange;
        private readonly float _windUpSeconds;
        private readonly float _dashSeconds;
        private readonly float _recoverSeconds;
        private readonly float _spawnGraceSeconds;

        /// <param name="triggerRange">Starts a wind-up when the target is at most this far (inclusive).</param>
        /// <param name="windUpSeconds">Telegraph duration before each dash.</param>
        /// <param name="dashSeconds">Longest dash duration (it can end earlier when interrupted).</param>
        /// <param name="recoverSeconds">Pause after each dash.</param>
        /// <param name="spawnGraceSeconds">Seconds after <see cref="Reset"/> before the first wind-up may start.</param>
        public ChargerBrain(float triggerRange, float windUpSeconds, float dashSeconds, float recoverSeconds, float spawnGraceSeconds)
        {
            _triggerRange = Mathf.Max(0f, triggerRange);
            _windUpSeconds = Mathf.Max(0f, windUpSeconds);
            _dashSeconds = Mathf.Max(0f, dashSeconds);
            _recoverSeconds = Mathf.Max(0f, recoverSeconds);
            _spawnGraceSeconds = Mathf.Max(0f, spawnGraceSeconds);
            Reset();
        }

        /// <summary>Direction used before any wind-up, or when the target sits exactly on the Charger.</summary>
        public static Vector2 DefaultDirection => Vector2.right;

        /// <summary>The current phase.</summary>
        public ChargerPhase Phase { get; private set; }

        /// <summary>Unit direction of the coming or current dash, locked at the start of each wind-up.</summary>
        public Vector2 DashDirection { get; private set; }

        /// <summary>0 when the wind-up starts (and outside it), approaching 1 at the moment of the dash.</summary>
        public float WindUpProgress =>
            Phase == ChargerPhase.WindUp && _windUpSeconds > 0f ? 1f - _timer.Remaining / _windUpSeconds : 0f;

        /// <summary>Strength of the warning visual: the wind-up progress, full during the dash, otherwise 0.</summary>
        public float TelegraphProgress => Phase == ChargerPhase.Dash ? 1f : WindUpProgress;

        /// <summary>Back to the just-spawned state: approaching, grace running. Call on every spawn and despawn.</summary>
        public void Reset()
        {
            Phase = ChargerPhase.Approach;
            DashDirection = DefaultDirection;
            _timer.Start(0f);
            _grace.Start(_spawnGraceSeconds);
        }

        /// <summary>Advances the cycle.</summary>
        /// <param name="deltaTime">Seconds elapsed.</param>
        /// <param name="toTarget">Vector from the Charger to its target.</param>
        /// <param name="dashInterrupted">The dash hit a wall or the target. Ignored outside <see cref="ChargerPhase.Dash"/>.</param>
        /// <param name="dashPathClear">No wall between the Charger and the target: a wind-up starts only then.</param>
        /// <returns>The phase after this tick.</returns>
        public ChargerPhase Tick(float deltaTime, Vector2 toTarget, bool dashInterrupted, bool dashPathClear = true)
        {
            switch (Phase)
            {
                case ChargerPhase.Approach:
                    bool graceDone = _grace.Tick(deltaTime);
                    if (graceDone && dashPathClear && toTarget.sqrMagnitude <= _triggerRange * _triggerRange)
                    {
                        LockDirection(toTarget);
                        Enter(ChargerPhase.WindUp, _windUpSeconds);
                    }

                    break;

                case ChargerPhase.WindUp:
                    if (_timer.Tick(deltaTime))
                    {
                        Enter(ChargerPhase.Dash, _dashSeconds);
                    }

                    break;

                case ChargerPhase.Dash:
                    if (dashInterrupted || _timer.Tick(deltaTime))
                    {
                        Enter(ChargerPhase.Recover, _recoverSeconds);
                    }

                    break;

                case ChargerPhase.Recover:
                    if (_timer.Tick(deltaTime))
                    {
                        // No new grace: after recovering it may attack again right away.
                        Enter(ChargerPhase.Approach, 0f);
                    }

                    break;
            }

            return Phase;
        }

        private void Enter(ChargerPhase phase, float duration)
        {
            Phase = phase;
            _timer.Start(duration);
        }

        private void LockDirection(Vector2 toTarget)
        {
            float sqr = toTarget.sqrMagnitude;
            if (sqr > MinDirectionSqr)
            {
                DashDirection = toTarget / Mathf.Sqrt(sqr);
            }
        }
    }
}
