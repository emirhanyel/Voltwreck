using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// What the UI needs to know about one upgrade, without referencing gameplay types. Used for the cards
    /// of an <see cref="UpgradeOffer"/>, for a finished pick and for the run's results.
    /// </summary>
    public readonly struct UpgradeInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="id">Stable identifier, unique per upgrade.</param>
        /// <param name="name">Name to show.</param>
        /// <param name="description">Short effect text to show.</param>
        /// <param name="icon">White picture to show, or null.</param>
        /// <param name="tint">Color of the icon.</param>
        /// <param name="stacks">How many the player owns.</param>
        /// <param name="maxStacks">How many the player can own; 0 means no limit.</param>
        public UpgradeInfo(string id, string name, string description, Sprite icon, Color tint, int stacks,
            int maxStacks)
        {
            Id = id;
            Name = name;
            Description = description;
            Icon = icon;
            Tint = tint;
            Stacks = stacks;
            MaxStacks = maxStacks;
        }

        /// <summary>Stable identifier, unique per upgrade.</summary>
        public string Id { get; }

        /// <summary>Name to show.</summary>
        public string Name { get; }

        /// <summary>Short effect text to show.</summary>
        public string Description { get; }

        /// <summary>White picture to show, tinted with <see cref="Tint"/>. Can be null.</summary>
        public Sprite Icon { get; }

        /// <summary>Color of the icon.</summary>
        public Color Tint { get; }

        /// <summary>How many the player owns: before the pick on a card, after it in a finished pick.</summary>
        public int Stacks { get; }

        /// <summary>How many the player can own; 0 means no limit.</summary>
        public int MaxStacks { get; }

        /// <summary>True if the upgrade can be picked any number of times.</summary>
        public bool IsUnlimited => MaxStacks <= 0;
    }
}
