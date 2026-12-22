namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>What the boss is doing right now; see <see cref="BossBrain"/>.</summary>
    public enum BossState
    {
        /// <summary>Walks toward the player and waits for the next attack.</summary>
        Approach,

        /// <summary>Stands still and telegraphs <see cref="BossBrain.CurrentAttack"/>.</summary>
        WindUp,

        /// <summary>Rushes in the locked direction.</summary>
        Dash,

        /// <summary>Stands still after a dash: the player's window to punish it.</summary>
        Recover,

        /// <summary>Stands still between the phases, without attacking.</summary>
        PhaseChange
    }
}
