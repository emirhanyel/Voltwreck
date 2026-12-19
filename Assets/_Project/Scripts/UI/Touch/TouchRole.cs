namespace Game.UI.Touch
{
    /// <summary>What a finger controls from the moment it goes down until it is lifted.</summary>
    public enum TouchRole
    {
        /// <summary>Nothing: it started on UI, while the game was frozen, or every role was taken.</summary>
        Ignored,

        /// <summary>Drives the floating move stick.</summary>
        Move,

        /// <summary>Aims at the touched point and fires.</summary>
        Aim,
    }
}
