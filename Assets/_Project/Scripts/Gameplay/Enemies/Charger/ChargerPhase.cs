namespace Game.Gameplay.Enemies
{
    /// <summary>The steps of a <see cref="ChargerBrain"/>'s attack cycle, in order.</summary>
    public enum ChargerPhase
    {
        /// <summary>Walks toward the target until it is close enough to attack.</summary>
        Approach,

        /// <summary>Stands still and telegraphs; the dash direction is already locked.</summary>
        WindUp,

        /// <summary>Rushes in the locked direction. The only phase that deals contact damage.</summary>
        Dash,

        /// <summary>Stands still after the dash: the player's window to punish it.</summary>
        Recover
    }
}
