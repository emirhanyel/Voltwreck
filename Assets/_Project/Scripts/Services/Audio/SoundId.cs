namespace Game.Services.Audio
{
    /// <summary>
    /// Every sound effect. The file name is the id in snake case, e.g. BossPhase2 is <c>boss_phase2.wav</c>.
    /// </summary>
    /// <remarks>Saved as numbers in the sound library: add new ids at the end, never renumber.</remarks>
    public enum SoundId
    {
        /// <summary>The player fired, however many projectiles.</summary>
        PlayerShot = 0,

        /// <summary>A Gunner or the boss fired, however many bullets.</summary>
        EnemyShot = 1,

        /// <summary>A projectile hit something.</summary>
        Hit = 2,

        /// <summary>An enemy died.</summary>
        Explosion = 3,

        /// <summary>The boss died.</summary>
        BossExplosion = 4,

        /// <summary>The player lost HP.</summary>
        PlayerHurt = 5,

        /// <summary>A Charger prepares its dash.</summary>
        DashWindup = 6,

        /// <summary>The boss prepares an attack.</summary>
        BossTelegraph = 7,

        /// <summary>The boss entered its second phase.</summary>
        BossPhase2 = 8,

        /// <summary>A wave started.</summary>
        WaveStart = 9,

        /// <summary>The upgrade screen opened.</summary>
        UpgradeOpen = 10,

        /// <summary>An upgrade was picked.</summary>
        UpgradePick = 11,

        /// <summary>A button was clicked.</summary>
        UiClick = 12,

        /// <summary>The run was won.</summary>
        Victory = 13,

        /// <summary>The run was lost.</summary>
        GameOver = 14,
    }
}
