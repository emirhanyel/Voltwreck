namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>The boss's attacks. When several are equally due, the one listed first wins.</summary>
    public enum BossAttack
    {
        None,

        /// <summary>Phase 1: a fan of bullets at the player.</summary>
        Spread,

        /// <summary>Phase 1: calls Chasers.</summary>
        SummonChasers,

        /// <summary>Phase 2: a rush in a straight line.</summary>
        Dash,

        /// <summary>Phase 2: bullets in every direction.</summary>
        Ring,

        /// <summary>Phase 2: calls a Gunner.</summary>
        SummonGunner
    }
}
