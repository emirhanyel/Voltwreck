using System;
using System.Collections.Generic;

namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="UpgradeOfferedEventChannelSO"/>: the upgrades to choose from, and the player's HP
    /// to help the choice. The answer is the index of a card.
    /// </summary>
    public readonly struct UpgradeOffer
    {
        private readonly IReadOnlyList<UpgradeInfo> _cards;

        /// <summary>Creates the payload.</summary>
        /// <param name="cards">The choices, in display order.</param>
        /// <param name="health">The player's HP when the offer was made.</param>
        public UpgradeOffer(IReadOnlyList<UpgradeInfo> cards, HealthInfo health)
        {
            _cards = cards;
            Health = health;
        }

        /// <summary>The choices, in display order. Never null.</summary>
        public IReadOnlyList<UpgradeInfo> Cards => _cards ?? Array.Empty<UpgradeInfo>();

        /// <summary>The player's HP when the offer was made.</summary>
        public HealthInfo Health { get; }
    }
}
