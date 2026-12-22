namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>The two halves of the boss fight.</summary>
    public enum BossPhase
    {
        /// <summary>Full HP down to the phase limit.</summary>
        One,

        /// <summary>Below the phase limit: faster, with other attacks.</summary>
        Two
    }
}
