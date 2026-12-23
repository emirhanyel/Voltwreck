using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>Where a character is on the screen, so UI can make room for it without referencing gameplay.</summary>
    public readonly struct ScreenPositionInfo
    {
        /// <summary>Creates the payload of a character that is in the scene.</summary>
        /// <param name="position">Its center in screen pixels, from the bottom-left corner.</param>
        public ScreenPositionInfo(Vector2 position)
        {
            Position = position;
            IsPresent = true;
        }

        /// <summary>The character left the scene.</summary>
        public static ScreenPositionInfo Gone => default;

        /// <summary>Its center in screen pixels. Meaningless while <see cref="IsPresent"/> is false.</summary>
        public Vector2 Position { get; }

        /// <summary>False when there is no such character right now.</summary>
        public bool IsPresent { get; }
    }
}
