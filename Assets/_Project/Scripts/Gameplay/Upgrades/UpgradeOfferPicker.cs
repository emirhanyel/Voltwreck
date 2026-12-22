using System;
using System.Collections.Generic;
using Game.Core.Events;

namespace Game.Gameplay.Upgrades
{
    /// <summary>
    /// Picks the random upgrades of an offer: all different, only ones that would do something, and at least one
    /// damage upgrade while one is available. The same seed and state give the same offer.
    /// </summary>
    public sealed class UpgradeOfferPicker
    {
        // Absorbs float error, so HP healed back to the maximum counts as full.
        private const float FullHealthTolerance = 0.01f;

        private readonly Random _random;
        private readonly List<int> _candidates = new List<int>();

        /// <summary>Creates the picker.</summary>
        public UpgradeOfferPicker(int seed)
        {
            _random = new Random(seed);
        }

        /// <summary>
        /// Whether an upgrade may be offered: not at its stack limit, and not a mere heal while HP is full.
        /// </summary>
        public static bool IsEligible(UpgradeDefinitionSO upgrade, int stacks, HealthInfo health)
        {
            if (upgrade.MaxStacks > 0 && stacks >= upgrade.MaxStacks)
            {
                return false;
            }

            return upgrade.Effect.Kind != UpgradeEffectKind.Heal || health.Max - health.Current > FullHealthTolerance;
        }

        /// <summary>Fills <paramref name="result"/> with indices of random eligible upgrades, all different.</summary>
        /// <param name="upgrades">Every upgrade of the run.</param>
        /// <param name="stacks">How many of each the player owns, in the same order.</param>
        /// <param name="health">The player's HP.</param>
        /// <param name="count">How many to pick. Fewer are returned if fewer are eligible.</param>
        /// <param name="result">Cleared first.</param>
        public void Pick(IReadOnlyList<UpgradeDefinitionSO> upgrades, IReadOnlyList<int> stacks, HealthInfo health,
            int count, List<int> result)
        {
            result.Clear();
            _candidates.Clear();
            for (int i = 0; i < upgrades.Count; i++)
            {
                if (IsEligible(upgrades[i], stacks[i], health))
                {
                    _candidates.Add(i);
                }
            }

            // Draws without putting back, so nothing can repeat.
            while (result.Count < count && _candidates.Count > 0)
            {
                int drawn = _random.Next(_candidates.Count);
                result.Add(_candidates[drawn]);
                _candidates.RemoveAt(drawn);
            }

            GuaranteeDamageUpgrade(upgrades, result);
        }

        // Offers that already have one stay as drawn. Otherwise a random damage upgrade replaces a random card, so
        // its place on the screen gives nothing away. The candidates are now the ones that weren't drawn.
        private void GuaranteeDamageUpgrade(IReadOnlyList<UpgradeDefinitionSO> upgrades, List<int> result)
        {
            for (int i = 0; i < result.Count; i++)
            {
                if (upgrades[result[i]].IsDamageUpgrade)
                {
                    return;
                }
            }

            for (int i = _candidates.Count - 1; i >= 0; i--)
            {
                if (!upgrades[_candidates[i]].IsDamageUpgrade)
                {
                    _candidates.RemoveAt(i);
                }
            }

            if (result.Count > 0 && _candidates.Count > 0)
            {
                result[_random.Next(result.Count)] = _candidates[_random.Next(_candidates.Count)];
            }
        }
    }
}
