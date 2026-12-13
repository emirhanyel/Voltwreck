using System;

namespace Game.Core.Stats
{
    /// <summary>
    /// An immutable change applied to a <see cref="Stat"/>. Value type, so creating one does not allocate.
    /// Percent values are fractions: 0.1 means 10%.
    /// </summary>
    public readonly struct StatModifier : IEquatable<StatModifier>
    {
        /// <summary>How this modifier is applied.</summary>
        public StatModifierType Type { get; }

        /// <summary>The amount: an absolute amount for Flat, a fraction for the percent types.</summary>
        public float Value { get; }

        /// <summary>
        /// Optional owner of this modifier (an upgrade, a buff...). Used by
        /// <see cref="Stat.RemoveAllFromSource"/> and compared by reference. May be null.
        /// </summary>
        public object Source { get; }

        /// <summary>Creates a modifier.</summary>
        /// <param name="type">How the modifier is applied.</param>
        /// <param name="value">Amount (absolute for Flat, fraction for percent types).</param>
        /// <param name="source">Optional owner, compared by reference.</param>
        public StatModifier(StatModifierType type, float value, object source = null)
        {
            Type = type;
            Value = value;
            Source = source;
        }

        /// <summary>Creates a <see cref="StatModifierType.Flat"/> modifier.</summary>
        public static StatModifier Flat(float value, object source = null) =>
            new StatModifier(StatModifierType.Flat, value, source);

        /// <summary>Creates a <see cref="StatModifierType.PercentAdd"/> modifier (0.1 = +10%).</summary>
        public static StatModifier PercentAdd(float value, object source = null) =>
            new StatModifier(StatModifierType.PercentAdd, value, source);

        /// <summary>Creates a <see cref="StatModifierType.PercentMult"/> modifier (0.5 = ×1.5).</summary>
        public static StatModifier PercentMult(float value, object source = null) =>
            new StatModifier(StatModifierType.PercentMult, value, source);

        /// <summary>Equal when type and value match and the source is the same reference.</summary>
        public bool Equals(StatModifier other) =>
            Type == other.Type && Value.Equals(other.Value) && ReferenceEquals(Source, other.Source);

        /// <inheritdoc />
        public override bool Equals(object obj) => obj is StatModifier other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = (int)Type;
                hash = (hash * 397) ^ Value.GetHashCode();
                hash = (hash * 397) ^ (Source == null
                    ? 0
                    : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Source));
                return hash;
            }
        }

        /// <summary>Equality operator, see <see cref="Equals(StatModifier)"/>.</summary>
        public static bool operator ==(StatModifier left, StatModifier right) => left.Equals(right);

        /// <summary>Inequality operator, see <see cref="Equals(StatModifier)"/>.</summary>
        public static bool operator !=(StatModifier left, StatModifier right) => !left.Equals(right);
    }
}
