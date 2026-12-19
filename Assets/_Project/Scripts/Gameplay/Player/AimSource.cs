namespace Game.Gameplay.Player
{
    /// <summary>Which input currently drives the aim.</summary>
    public enum AimSource
    {
        /// <summary>The gamepad right stick.</summary>
        Stick,

        /// <summary>The mouse position.</summary>
        Pointer,

        /// <summary>A finger held on the screen. Aims at the touched point and fires.</summary>
        Touch,
    }
}
