namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Timings and limits for <see cref="BossBrain"/>, built by <see cref="BossConfigSO.CreateBrain"/>.</summary>
    public sealed class BossBrainSettings
    {
        /// <summary>Phase 2 starts below this HP ratio.</summary>
        public float PhaseTwoHealthRatio { get; set; }

        /// <summary>Seconds after spawning before the first attack.</summary>
        public float SpawnGraceSeconds { get; set; }

        /// <summary>Seconds between the end of an attack and the next wind-up.</summary>
        public float AttackGapSeconds { get; set; }

        /// <summary>Seconds without attacks between the phases.</summary>
        public float PhaseChangeSeconds { get; set; }

        /// <summary>Starts a dash only when the player is at most this far away.</summary>
        public float DashRange { get; set; }

        /// <summary>Longest dash.</summary>
        public float DashSeconds { get; set; }

        /// <summary>Pause after a dash.</summary>
        public float DashRecoverSeconds { get; set; }

        public BossAttackTiming Spread { get; set; }
        public BossAttackTiming SummonChasers { get; set; }
        public BossAttackTiming Dash { get; set; }
        public BossAttackTiming Ring { get; set; }
        public BossAttackTiming SummonGunner { get; set; }
    }
}
