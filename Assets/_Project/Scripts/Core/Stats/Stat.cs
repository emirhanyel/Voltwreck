using System;
using System.Collections.Generic;

namespace Game.Core.Stats
{
    /// <summary>
    /// A numeric value (move speed, fire rate, max HP...) built from a base value and a list of
    /// <see cref="StatModifier"/>s. Final value:
    /// <c>(base + Σ Flat) × (1 + Σ PercentAdd) × Π (1 + PercentMult)</c>.
    /// </summary>
    /// <remarks>
    /// The final value is cached and recalculated only after a change. While nobody listens to
    /// <see cref="OnValueChanged"/> recalculation is lazy (on the next read of <see cref="Value"/>);
    /// with listeners it happens right after the change, so the event can report the new value.
    /// Not thread-safe; reading <see cref="Value"/> does not allocate.
    /// </remarks>
    public sealed class Stat
    {
        private const int DefaultModifierCapacity = 8;

        private readonly List<StatModifier> _modifiers = new List<StatModifier>(DefaultModifierCapacity);
        private float _baseValue;
        private float _value;
        private bool _isDirty = true;

        /// <summary>
        /// Raised with the new final value when it actually changes (exact comparison).
        /// A change that leaves the value the same, such as adding a Flat 0 modifier, does not raise it.
        /// </summary>
        public event Action<float> OnValueChanged;

        /// <summary>Creates a stat with the given base value and no modifiers.</summary>
        public Stat(float baseValue)
        {
            _baseValue = baseValue;
        }

        /// <summary>The value before modifiers. Setting it marks the stat dirty.</summary>
        public float BaseValue
        {
            get => _baseValue;
            set
            {
                if (value == _baseValue)
                {
                    return;
                }

                bool notify = OnValueChanged != null;
                float previous = notify ? Value : 0f;
                _baseValue = value;
                MarkDirty(notify, previous);
            }
        }

        /// <summary>The final value with all modifiers applied. Recalculated only when dirty.</summary>
        public float Value
        {
            get
            {
                if (_isDirty)
                {
                    _value = Calculate();
                    _isDirty = false;
                    RecalculationCount++;
                }

                return _value;
            }
        }

        /// <summary>The active modifiers, in the order they were added. Read-only view.</summary>
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;

        /// <summary>How many times the final value was computed. For tests only.</summary>
        internal int RecalculationCount { get; private set; }

        /// <summary>Adds a modifier. The same modifier may be added more than once (it stacks).</summary>
        public void AddModifier(StatModifier modifier)
        {
            bool notify = OnValueChanged != null;
            float previous = notify ? Value : 0f;
            _modifiers.Add(modifier);
            MarkDirty(notify, previous);
        }

        /// <summary>Removes one modifier equal to <paramref name="modifier"/>.</summary>
        /// <returns>True if a modifier was removed.</returns>
        public bool RemoveModifier(StatModifier modifier)
        {
            int index = _modifiers.IndexOf(modifier);
            if (index < 0)
            {
                return false;
            }

            bool notify = OnValueChanged != null;
            float previous = notify ? Value : 0f;
            _modifiers.RemoveAt(index);
            MarkDirty(notify, previous);
            return true;
        }

        /// <summary>
        /// Removes every modifier whose <see cref="StatModifier.Source"/> is <paramref name="source"/>
        /// (compared by reference), e.g. when an upgrade or buff ends.
        /// </summary>
        /// <returns>The number of modifiers removed.</returns>
        /// <exception cref="ArgumentNullException">If <paramref name="source"/> is null: modifiers
        /// without a source are not removed in bulk, to avoid removing them by mistake.</exception>
        public int RemoveAllFromSource(object source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            bool notify = OnValueChanged != null;
            float previous = notify ? Value : 0f;
            int removed = 0;

            // Backwards so RemoveAt does not shift the elements we have yet to visit.
            for (int i = _modifiers.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_modifiers[i].Source, source))
                {
                    _modifiers.RemoveAt(i);
                    removed++;
                }
            }

            if (removed > 0)
            {
                MarkDirty(notify, previous);
            }

            return removed;
        }

        private void MarkDirty(bool notify, float previous)
        {
            _isDirty = true;
            if (!notify)
            {
                return;
            }

            float current = Value;
            if (current != previous)
            {
                OnValueChanged?.Invoke(current);
            }
        }

        private float Calculate()
        {
            float flatSum = 0f;
            float percentAddSum = 0f;
            float percentMultProduct = 1f;

            // Single pass. Order of the list doesn't matter: sums and products are order-independent.
            for (int i = 0; i < _modifiers.Count; i++)
            {
                StatModifier modifier = _modifiers[i];
                switch (modifier.Type)
                {
                    case StatModifierType.Flat:
                        flatSum += modifier.Value;
                        break;
                    case StatModifierType.PercentAdd:
                        percentAddSum += modifier.Value;
                        break;
                    case StatModifierType.PercentMult:
                        percentMultProduct *= 1f + modifier.Value;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(modifier), modifier.Type, "Unknown modifier type.");
                }
            }

            return (_baseValue + flatSum) * (1f + percentAddSum) * percentMultProduct;
        }
    }
}
