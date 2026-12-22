using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// Every number of the boss fight in one asset. HP, phase 1 speed, contact damage, score and prefab come from
    /// the base class, so the boss works with the normal <see cref="EnemyPool"/> and <see cref="Enemy"/>.
    /// </summary>
    /// <remarks>Create it with Voltwreck > Enemies > Set Up Boss, which also fills in the base values.</remarks>
    public sealed class BossConfigSO : EnemyDefinitionSO
    {
        [Header("Phases")]
        [Tooltip("Phase 2 starts below this fraction of the HP.")]
        [SerializeField, Range(0f, 1f)] private float _phaseTwoHealthRatio = 0.5f;

        [Tooltip("Move speed in phase 2, as a multiple of the normal move speed.")]
        [SerializeField, Min(0f)] private float _phaseTwoSpeedFactor = 1.55f;

        [Tooltip("Seconds the boss stands still without attacking when phase 2 starts.")]
        [SerializeField, Min(0f)] private float _phaseChangeSeconds = 1.2f;

        [Tooltip("Seconds of the white flash when phase 2 starts.")]
        [SerializeField, Min(0f)] private float _phaseFlashSeconds = 0.5f;

        [Tooltip("Sprite tint in phase 2. The phase 1 tint is on the prefab.")]
        [SerializeField] private Color _phaseTwoTint = new Color(1f, 0.2f, 0.25f, 1f);

        [Header("Attack rhythm")]
        [Tooltip("Seconds after spawning before the first attack.")]
        [SerializeField, Min(0f)] private float _spawnGraceSeconds = 1.5f;

        [Tooltip("Seconds between the end of an attack and the next wind-up.")]
        [SerializeField, Min(0f)] private float _attackGapSeconds = 0.6f;

        [Tooltip("How fast it stops for an attack, in units per second².")]
        [SerializeField, Min(0f)] private float _brakeAcceleration = 40f;

        [Header("Bullets")]
        [SerializeField, Min(0.1f)] private float _bulletSpeed = 7f;
        [SerializeField, Min(0f)] private float _bulletDamage = 10f;
        [SerializeField, Min(0.1f)] private float _bulletLifetime = 3.5f;

        [Tooltip("Radius of the bullets for the line-of-fire check. Set Up Boss copies it from the EnemyBullet prefab.")]
        [SerializeField, Min(0.01f)] private float _lineOfFireRadius = 0.15f;

        [Header("Phase 1: spread")]
        [SerializeField] private BossAttackTiming _spread = new BossAttackTiming(2.5f, 0.6f);
        [SerializeField, Min(1)] private int _spreadBullets = 3;

        [Tooltip("Degrees between neighbouring bullets.")]
        [SerializeField, Range(0f, 90f)] private float _spreadSpacing = 18f;

        [Header("Phase 1: summon Chasers")]
        [SerializeField] private BossAttackTiming _summonChasers = new BossAttackTiming(12f, 0.6f);
        [SerializeField, Min(0)] private int _chaserCount = 2;
        [SerializeField] private EnemyDefinitionSO _chaser;

        [Header("Phase 2: dash")]
        [SerializeField] private BossAttackTiming _dash = new BossAttackTiming(5f, 0.7f);

        [Tooltip("Starts a dash only when the player is at most this far away.")]
        [SerializeField, Min(0f)] private float _dashRange = 8f;
        [SerializeField, Min(0.1f)] private float _dashSpeed = 12f;
        [SerializeField, Min(0f)] private float _dashSeconds = 0.5f;
        [SerializeField, Min(0f)] private float _dashDamage = 25f;

        [Tooltip("Seconds it stands still after a dash: the player's punish window.")]
        [SerializeField, Min(0f)] private float _dashRecoverSeconds = 0.9f;

        [Header("Phase 2: ring")]
        [SerializeField] private BossAttackTiming _ring = new BossAttackTiming(4.5f, 0.8f);
        [SerializeField, Min(1)] private int _ringBullets = 12;

        [Header("Phase 2: summon Gunner")]
        [SerializeField] private BossAttackTiming _summonGunner = new BossAttackTiming(14f, 0.6f);
        [SerializeField, Min(0)] private int _gunnerCount = 1;
        [SerializeField] private EnemyDefinitionSO _gunner;

        [Header("Summons")]
        [Tooltip("Most summons alive at once.")]
        [SerializeField, Min(0)] private int _maxLivingSummons = 4;

        [Header("Death")]
        [Tooltip("Seconds of explosions between the kill and the victory panel. The run is already won.")]
        [SerializeField, Min(0f)] private float _deathSeconds = 1f;

        [Tooltip("Explosions spread over those seconds.")]
        [SerializeField, Min(1)] private int _deathExplosions = 5;

        public float PhaseTwoSpeedFactor => _phaseTwoSpeedFactor;
        public float PhaseFlashSeconds => _phaseFlashSeconds;
        public Color PhaseTwoTint => _phaseTwoTint;
        public float BrakeAcceleration => _brakeAcceleration;
        public float BulletSpeed => _bulletSpeed;
        public float BulletDamage => _bulletDamage;
        public float BulletLifetime => _bulletLifetime;
        public float LineOfFireRadius => _lineOfFireRadius;
        public int SpreadBullets => _spreadBullets;
        public float SpreadSpacing => _spreadSpacing;
        public int ChaserCount => _chaserCount;
        public EnemyDefinitionSO Chaser => _chaser;
        public float DashSpeed => _dashSpeed;
        public float DashDamage => _dashDamage;
        public int RingBullets => _ringBullets;
        public int GunnerCount => _gunnerCount;
        public EnemyDefinitionSO Gunner => _gunner;
        public int MaxLivingSummons => _maxLivingSummons;
        public float DeathSeconds => _deathSeconds;
        public int DeathExplosions => _deathExplosions;

        /// <summary>A fresh brain with this config's timings.</summary>
        public BossBrain CreateBrain()
        {
            return new BossBrain(new BossBrainSettings
            {
                PhaseTwoHealthRatio = _phaseTwoHealthRatio,
                SpawnGraceSeconds = _spawnGraceSeconds,
                AttackGapSeconds = _attackGapSeconds,
                PhaseChangeSeconds = _phaseChangeSeconds,
                DashRange = _dashRange,
                DashSeconds = _dashSeconds,
                DashRecoverSeconds = _dashRecoverSeconds,
                Spread = _spread,
                SummonChasers = _summonChasers,
                Dash = _dash,
                Ring = _ring,
                SummonGunner = _summonGunner,
            });
        }
    }
}
