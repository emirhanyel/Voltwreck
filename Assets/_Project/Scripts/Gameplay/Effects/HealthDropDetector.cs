using Game.Core.Events;

namespace Game.Gameplay.Effects
{
    /// <summary>
    /// Finds real damage in a stream of <see cref="HealthInfo"/>: the first value, healing, and HP
    /// clamped by a lower maximum don't count.
    /// </summary>
    public sealed class HealthDropDetector
    {
        private HealthInfo _last;
        private bool _hasLast;

        /// <summary>Records the new health and returns true if it dropped because of damage.</summary>
        public bool Observe(HealthInfo health)
        {
            bool damaged = _hasLast && health.Current < _last.Current && health.Max >= _last.Max;
            _last = health;
            _hasLast = true;
            return damaged;
        }
    }
}
