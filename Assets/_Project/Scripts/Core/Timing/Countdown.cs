namespace Game.Core.Timing
{
    /// <summary>
    /// A timer that counts down from a duration to zero, advanced manually with <see cref="Tick"/>.
    /// Plain C# so it can be unit tested and driven by any update loop.
    /// </summary>
    /// <remarks>Allocates nothing after construction; reuse an instance by calling <see cref="Start"/> again.</remarks>
    public sealed class Countdown
    {
        /// <summary>Seconds left before the countdown is done. Never negative.</summary>
        public float Remaining { get; private set; }

        /// <summary>True when the countdown has reached zero (or was never started).</summary>
        public bool IsDone => Remaining <= 0f;

        /// <summary>Restarts the countdown with the given duration. A duration of zero or less is done immediately.</summary>
        /// <param name="duration">Seconds to count down.</param>
        public void Start(float duration)
        {
            Remaining = duration > 0f ? duration : 0f;
        }

        /// <summary>Advances the countdown.</summary>
        /// <param name="deltaTime">Seconds elapsed. Negative values are ignored.</param>
        /// <returns>True if the countdown is done after this tick.</returns>
        public bool Tick(float deltaTime)
        {
            if (deltaTime > 0f && Remaining > 0f)
            {
                Remaining -= deltaTime;
                if (Remaining < 0f)
                {
                    Remaining = 0f;
                }
            }

            return IsDone;
        }
    }
}
