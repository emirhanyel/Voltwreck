using System;
using Game.Core.Stats;

namespace Game.Gameplay.Combat
{
    /// <summary>
    /// Hit points of one character, as plain C# so it can be unit tested. The maximum comes from a
    /// <see cref="Stat"/> so upgrades can raise it; <see cref="Health"/> adapts it to Unity.
    /// </summary>
    /// <remarks>
    /// When the max stat changes while alive: an increase adds the same amount to current HP
    /// ("+20 max HP" also heals 20), a decrease only clamps current HP to the new max.
    /// Call <see cref="Dispose"/> when done, to unsubscribe from the stat.
    /// </remarks>
    public sealed class HealthModel : IDisposable
    {
        private readonly Stat _maxHealth;
        private float _max;
        private bool _disposed;

        /// <summary>Raised with (current, max) whenever either changes.</summary>
        public event Action<float, float> Changed;

        /// <summary>Raised with the damage actually applied, when it is above zero.</summary>
        public event Action<float> Damaged;

        /// <summary>Raised once when current HP reaches zero. Raised again only after <see cref="ResetToFull"/>.</summary>
        public event Action Died;

        /// <summary>Creates a model at full health.</summary>
        /// <param name="maxHealth">Stat holding the maximum HP. Not owned: it may outlive this model.</param>
        public HealthModel(Stat maxHealth)
        {
            _maxHealth = maxHealth ?? throw new ArgumentNullException(nameof(maxHealth));
            _max = _maxHealth.Value;
            Current = _max;
            _maxHealth.OnValueChanged += OnMaxChanged;
        }

        /// <summary>Current HP, between 0 and <see cref="Max"/>.</summary>
        public float Current { get; private set; }

        /// <summary>Maximum HP (the stat's current value).</summary>
        public float Max => _max;

        /// <summary>True once current HP has reached zero.</summary>
        public bool IsDead => Current <= 0f;

        /// <summary>Removes HP. Ignored when dead or when <paramref name="amount"/> is not positive.</summary>
        /// <returns>The HP actually removed (less than <paramref name="amount"/> on overkill).</returns>
        public float TakeDamage(float amount)
        {
            if (IsDead || !(amount > 0f))
            {
                return 0f;
            }

            float applied = amount < Current ? amount : Current;
            Current -= applied;
            Damaged?.Invoke(applied);
            Changed?.Invoke(Current, _max);

            if (IsDead)
            {
                Died?.Invoke();
            }

            return applied;
        }

        /// <summary>Restores HP up to <see cref="Max"/>. Ignored when dead or when <paramref name="amount"/> is not positive.</summary>
        /// <returns>The HP actually restored.</returns>
        public float Heal(float amount)
        {
            if (IsDead || !(amount > 0f))
            {
                return 0f;
            }

            float missing = _max - Current;
            float applied = amount < missing ? amount : missing;
            if (applied <= 0f)
            {
                return 0f;
            }

            Current += applied;
            Changed?.Invoke(Current, _max);
            return applied;
        }

        /// <summary>Sets current HP to max, reviving if dead. Used when a pooled enemy respawns.</summary>
        public void ResetToFull()
        {
            _max = _maxHealth.Value;
            Current = _max;
            Changed?.Invoke(Current, _max);
        }

        /// <summary>Unsubscribes from the max HP stat. Safe to call more than once.</summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _maxHealth.OnValueChanged -= OnMaxChanged;
        }

        private void OnMaxChanged(float newMax)
        {
            float delta = newMax - _max;
            _max = newMax;

            if (!IsDead)
            {
                if (delta > 0f)
                {
                    Current += delta;
                }

                if (Current > _max)
                {
                    Current = _max;
                }
            }

            Changed?.Invoke(Current, _max);
        }
    }
}
