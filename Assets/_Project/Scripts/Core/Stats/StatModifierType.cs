namespace Game.Core.Stats
{
    /// <summary>
    /// How a <see cref="StatModifier"/> is applied. Stages are always evaluated in this order:
    /// <c>(base + Σ Flat) × (1 + Σ PercentAdd) × Π (1 + PercentMult)</c>.
    /// </summary>
    public enum StatModifierType
    {
        /// <summary>Added to the base value. A value of 5 means +5.</summary>
        Flat = 0,

        /// <summary>Summed with other PercentAdd modifiers, then applied once. 0.1 means +10%.</summary>
        PercentAdd = 1,

        /// <summary>Each one multiplies the result separately (compounding). 0.5 means ×1.5.</summary>
        PercentMult = 2,
    }
}
