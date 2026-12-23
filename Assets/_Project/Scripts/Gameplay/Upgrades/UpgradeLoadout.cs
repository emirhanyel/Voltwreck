using System;
using System.Collections.Generic;
using Game.Core.Events;

namespace Game.Gameplay.Upgrades
{
    /// <summary>
    /// The upgrades of one run as plain C#: how many of each the player owns, and the open offer. It only does
    /// the bookkeeping; <see cref="UpgradeApplier"/> applies the effects.
    /// </summary>
    public sealed class UpgradeLoadout
    {
        private readonly IReadOnlyList<UpgradeDefinitionSO> _upgrades;
        private readonly int[] _stacks;
        private readonly int _offerSize;
        private readonly UpgradeOfferPicker _picker;
        private readonly List<int> _offered = new List<int>();

        /// <summary>Creates a loadout with no upgrades owned.</summary>
        /// <param name="upgrades">Every upgrade of the run, without nulls.</param>
        /// <param name="offerSize">Cards per offer.</param>
        /// <param name="seed">Seed of the offers.</param>
        public UpgradeLoadout(IReadOnlyList<UpgradeDefinitionSO> upgrades, int offerSize, int seed)
        {
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _stacks = new int[upgrades.Count];
            _offerSize = offerSize;
            _picker = new UpgradeOfferPicker(seed);
        }

        /// <summary>True from an offer with at least one card until its pick.</summary>
        public bool HasOpenOffer => _offered.Count > 0;

        /// <summary>Makes a new offer, replacing an open one. It has no cards if nothing is eligible.</summary>
        /// <param name="health">The player's HP: decides if healing is offered, and is shown with the cards.</param>
        public UpgradeOffer CreateOffer(HealthInfo health)
        {
            _picker.Pick(_upgrades, _stacks, health, _offerSize, _offered);

            // A few times per run, while the game is about to freeze: allocating is fine.
            var cards = new UpgradeInfo[_offered.Count];
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i] = CreateInfo(_offered[i]);
            }

            return new UpgradeOffer(cards, health);
        }

        /// <summary>
        /// Takes a card of the open offer, which closes it. Fails without an open offer (e.g. a second click)
        /// or for an index outside it.
        /// </summary>
        /// <param name="cardIndex">Index in the offer's cards.</param>
        /// <param name="upgrade">The picked upgrade, or null.</param>
        /// <param name="info">Its data with the new stack count.</param>
        public bool TryPick(int cardIndex, out UpgradeDefinitionSO upgrade, out UpgradeInfo info)
        {
            if (cardIndex < 0 || cardIndex >= _offered.Count)
            {
                upgrade = null;
                info = default;
                return false;
            }

            int index = _offered[cardIndex];
            _offered.Clear();
            _stacks[index]++;
            upgrade = _upgrades[index];
            info = CreateInfo(index);
            return true;
        }

        private UpgradeInfo CreateInfo(int index)
        {
            UpgradeDefinitionSO upgrade = _upgrades[index];
            return new UpgradeInfo(upgrade.Id, upgrade.DisplayName, upgrade.Description, upgrade.Icon,
                upgrade.IconTint, _stacks[index], upgrade.MaxStacks);
        }
    }
}
