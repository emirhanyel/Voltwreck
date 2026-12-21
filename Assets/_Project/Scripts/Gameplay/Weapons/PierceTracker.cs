using System.Collections.Generic;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Remembers which targets one projectile hit in its current flight, so it damages each of them once, and
    /// how many more it may pass through. Reused by pooled projectiles.
    /// </summary>
    public sealed class PierceTracker
    {
        private const int DefaultCapacity = 4;

        private readonly List<object> _hits = new List<object>(DefaultCapacity);
        private int _remaining;

        /// <summary>Starts a new flight.</summary>
        /// <param name="pierce">Targets to pass through before the one that stops it. Negative counts as 0.</param>
        public void Reset(int pierce)
        {
            _hits.Clear();
            _remaining = pierce > 0 ? pierce : 0;
        }

        /// <summary>False for a target this flight already passed through (compared by reference).</summary>
        public bool CanHit(object target)
        {
            for (int i = 0; i < _hits.Count; i++)
            {
                if (ReferenceEquals(_hits[i], target))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Records a hit.</summary>
        /// <returns>True if the projectile flies on, false if this target stops it.</returns>
        public bool RegisterHit(object target)
        {
            if (_remaining <= 0)
            {
                return false;
            }

            _remaining--;
            _hits.Add(target);
            return true;
        }
    }
}
