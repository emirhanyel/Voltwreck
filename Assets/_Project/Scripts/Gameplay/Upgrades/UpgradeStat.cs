namespace Game.Gameplay.Upgrades
{
    /// <summary>Which player stat an upgrade changes. Saved in assets by number: add new ones at the end.</summary>
    public enum UpgradeStat
    {
        /// <summary>Shots per second.</summary>
        FireRate = 0,

        /// <summary>Damage per projectile hit.</summary>
        Damage = 1,

        /// <summary>Hit points. An increase also adds the same amount to current HP (see HealthModel).</summary>
        MaxHealth = 2,

        /// <summary>World units per second.</summary>
        MoveSpeed = 3,

        /// <summary>Projectiles per shot.</summary>
        ProjectileCount = 4,

        /// <summary>Enemies a projectile passes through.</summary>
        Pierce = 5,

        /// <summary>HP restored by each kill.</summary>
        HealthPerKill = 6,
    }
}
