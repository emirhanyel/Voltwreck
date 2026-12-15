using System;
using Game.Core.Timing;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// A strafe direction (+1 or -1) that flips after a random interval, so strafing enemies don't
    /// circle the player predictably. Plain C#; randomness is injected so tests can seed it.
    /// </summary>
    public sealed class GunnerStrafe
    {
        private readonly Countdown _untilFlip = new Countdown();
        private readonly Random _random;
        private readonly float _minInterval;
        private readonly float _maxInterval;

        /// <param name="minInterval">Shortest seconds between flips.</param>
        /// <param name="maxInterval">Longest seconds between flips. Values below <paramref name="minInterval"/> are raised to it.</param>
        /// <param name="random">Source of the starting sign and the intervals.</param>
        public GunnerStrafe(float minInterval, float maxInterval, Random random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _minInterval = minInterval > 0f ? minInterval : 0f;
            _maxInterval = maxInterval > _minInterval ? maxInterval : _minInterval;
            Sign = 1;
        }

        /// <summary>Current strafe direction: +1 or -1.</summary>
        public int Sign { get; private set; }

        /// <summary>Seconds until the next flip.</summary>
        public float TimeUntilFlip => _untilFlip.Remaining;

        /// <summary>Picks a random starting direction and interval. Call on every spawn.</summary>
        public void Reset()
        {
            Sign = _random.Next(2) == 0 ? -1 : 1;
            StartInterval();
        }

        /// <summary>Advances time and flips the direction when the interval ends.</summary>
        /// <returns>True if the direction flipped during this tick.</returns>
        public bool Tick(float deltaTime)
        {
            if (deltaTime <= 0f || !_untilFlip.Tick(deltaTime))
            {
                return false;
            }

            Sign = -Sign;
            StartInterval();
            return true;
        }

        private void StartInterval()
        {
            float t = (float)_random.NextDouble();
            _untilFlip.Start(_minInterval + (_maxInterval - _minInterval) * t);
        }
    }
}
