using Game.Core.Events;
using Game.Core.Stats;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>
    /// Carries out what <see cref="BossBrain"/> decides: walks around walls with the <see cref="EnemyNavigator"/>,
    /// telegraphs, shoots through the enemy bullet channel, dashes, summons, and reports its death.
    /// </summary>
    /// <remarks>
    /// One component owns velocity and telegraph. The Charger's motor and the Gunner's shooter each run their own
    /// attack cycle, so they would fight over both; their parts are reused instead.
    /// The spread starts at the gun tips, or at the center when a wall is in between; the ring always at the center.
    /// </remarks>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyNavigator), typeof(BossSummoner))]
    [DisallowMultipleComponent]
    public sealed class BossController : MonoBehaviour, IEnemyBehaviour, IFacingSource
    {
        private const float FullTurnDegrees = 360f;

        [SerializeField] private BossConfigSO _config;
        [SerializeField] private Enemy _enemy;
        [SerializeField] private Health _health;
        [SerializeField] private ContactDamage _contactDamage;
        [SerializeField] private HitFlash _hitFlash;
        [SerializeField] private TelegraphCue _cue;

        [Tooltip("The boss's sprite, copied for the death moment.")]
        [SerializeField] private SpriteRenderer _renderer;

        [Tooltip("Where the spread starts: between the barrel tips, a child of the visual. Empty = the center.")]
        [SerializeField] private Transform _muzzle;

        [Tooltip("Layers that end a dash and that the muzzle must not shoot through (the Wall layer).")]
        [SerializeField] private LayerMask _wallMask;

        [Header("Raises")]
        [Tooltip("Enemy bullet channel, listened to by the scene's ChannelProjectileLauncher.")]
        [SerializeField] private ProjectileLaunchEventChannelSO _launchChannel;
        [SerializeField] private BossDefeatedEventChannelSO _defeated;
        [Tooltip("Optional. Raised when the wind-up of any attack starts, for the sound.")]
        [SerializeField] private VoidEventChannelSO _telegraphStarted;
        [Tooltip("Optional. Raised when the second phase starts, for the sound.")]
        [SerializeField] private VoidEventChannelSO _phaseTwoStarted;

        private Rigidbody2D _body;
        private EnemyNavigator _navigator;
        private BossSummoner _summoner;
        private DashWallProbe _wallProbe;
        private BossBrain _brain;
        private Stat _moveSpeed;
        private Stat _acceleration;
        private Stat _baseContactDamage;
        private Transform _target;
        private bool _hitTargetThisDash;

        /// <summary>What it is doing, for tests.</summary>
        internal BossState State => _brain.State;

        /// <summary>At the player, along a coming or running dash, or zero (keep the facing) while standing still.</summary>
        public Vector2 FacingDirection
        {
            get
            {
                if (_brain == null || _target == null)
                {
                    return Vector2.zero;
                }

                if (_brain.CurrentAttack == BossAttack.Dash)
                {
                    return _brain.DashDirection;
                }

                bool isAiming = _brain.State == BossState.Approach || _brain.State == BossState.WindUp;
                return isAiming ? (Vector2)_target.position - _body.position : Vector2.zero;
            }
        }

        public void Initialize(EnemyStats stats)
        {
            _body = GetComponent<Rigidbody2D>();
            _navigator = GetComponent<EnemyNavigator>();
            _summoner = GetComponent<BossSummoner>();
            if (_config == null || _enemy == null || _health == null || _contactDamage == null || _hitFlash == null
                || _cue == null || _renderer == null || _launchChannel == null || _defeated == null)
            {
                Debug.LogError($"{nameof(BossController)} on '{name}' has unassigned references.", this);
                return;
            }

            _moveSpeed = stats.MoveSpeed;
            _acceleration = stats.Acceleration;
            _baseContactDamage = stats.ContactDamage;
            _wallProbe = new DashWallProbe(_body, _wallMask);
            _navigator.SetLineOfFireRadius(_config.LineOfFireRadius);
            _brain = _config.CreateBrain();

            _contactDamage.DamageDealt -= OnDamageDealt;
            _contactDamage.DamageDealt += OnDamageDealt;
            _enemy.Died -= OnDied;
            _enemy.Died += OnDied;
        }

        public void OnSpawn(Transform target)
        {
            ResetState();
            _target = target;
        }

        public void OnDespawn()
        {
            _target = null;
            ResetState();
        }

        private void ResetState()
        {
            if (_brain == null)
            {
                return;
            }

            _brain.Reset();
            _hitTargetThisDash = false;
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
            _contactDamage.SetDamage(_baseContactDamage.Value);
            _cue.ResetBaseColor();
            _cue.Clear();
        }

        private void OnDestroy()
        {
            if (_contactDamage != null)
            {
                _contactDamage.DamageDealt -= OnDamageDealt;
            }

            if (_enemy != null)
            {
                _enemy.Died -= OnDied;
            }
        }

        private void FixedUpdate()
        {
            if (_brain == null || _target == null)
            {
                return;
            }

            Step(Time.fixedDeltaTime);
        }

        /// <summary>One physics step. EditMode tests call it directly, because FixedUpdate doesn't run there.</summary>
        internal void Step(float deltaTime)
        {
            Vector2 targetPosition = _target.position;
            Vector2 toTarget = targetPosition - _body.position;
            _navigator.UpdateNavigation(targetPosition, deltaTime);

            BossState previousState = _brain.State;
            BossPhase previousPhase = _brain.Phase;
            bool interrupted = previousState == BossState.Dash
                && (_hitTargetThisDash || _wallProbe.IsWallAhead(_brain.DashDirection, _config.DashSpeed * deltaTime));

            BossAttack attack = _brain.Tick(deltaTime, new BossSenses(
                _health.Model.Current / _health.Model.Max, toTarget, _navigator.HasLineOfFire, _navigator.HasClearPath,
                _summoner.HasRoom, interrupted));

            if (_brain.Phase != previousPhase)
            {
                _hitFlash.Flash(_config.PhaseFlashSeconds);
                _cue.SetBaseColor(_config.PhaseTwoTint);
                if (_phaseTwoStarted != null)
                {
                    _phaseTwoStarted.Raise();
                }
            }

            if (_brain.State != previousState)
            {
                _contactDamage.SetDamage(
                    BossContactRule.Damage(_brain.State, _baseContactDamage.Value, _config.DashDamage));
                if (_brain.State == BossState.WindUp && _telegraphStarted != null)
                {
                    _telegraphStarted.Raise();
                }
            }

            // Before the shot: it resets the wind-up scale, which also moves the muzzle.
            _cue.SetProgress(_brain.TelegraphProgress);
            Perform(attack, toTarget);
            _body.linearVelocity = interrupted ? Vector2.zero : VelocityNow(deltaTime);
        }

        private void Perform(BossAttack attack, Vector2 toTarget)
        {
            switch (attack)
            {
                case BossAttack.Spread:
                    FireFan(MuzzleOrigin.Resolve(_body.position, _muzzle, _wallMask), toTarget, _config.SpreadBullets, _config.SpreadSpacing);
                    break;

                case BossAttack.Ring:
                    FireRing(toTarget, _config.RingBullets);
                    break;

                case BossAttack.SummonChasers:
                    _summoner.Summon(_config.Chaser, _config.ChaserCount);
                    break;

                case BossAttack.SummonGunner:
                    _summoner.Summon(_config.Gunner, _config.GunnerCount);
                    break;

                case BossAttack.Dash:
                    _hitTargetThisDash = false;
                    break;
            }
        }

        // One bullet always flies at the player, so standing still is never safe. The fan puts an even number of
        // bullets on both sides of the aim, so the aim turns by half a step (the second of a pair).
        private void FireRing(Vector2 aim, int count)
        {
            float spacing = FullTurnDegrees / count;
            FireFan(_body.position, count % 2 == 0 ? SpreadPattern.Direction(aim, 1, 2, spacing) : aim, count, spacing);
        }

        private void FireFan(Vector2 origin, Vector2 aim, int count, float spacing)
        {
            for (int i = 0; i < count; i++)
            {
                _launchChannel.Raise(new ProjectileLaunchRequest(
                    origin,
                    SpreadPattern.Direction(aim, i, count, spacing),
                    _config.BulletSpeed,
                    _config.BulletLifetime,
                    _config.BulletDamage));
            }
        }

        private Vector2 VelocityNow(float deltaTime)
        {
            switch (_brain.State)
            {
                case BossState.Approach:
                    float speed = _moveSpeed.Value * (_brain.Phase == BossPhase.Two ? _config.PhaseTwoSpeedFactor : 1f);
                    Vector2 desired = ChaserSteering.DesiredVelocity(_body.position, _navigator.Waypoint, speed);
                    desired = _navigator.Refine(desired, speed, out _);
                    return ChaserSteering.Steer(_body.linearVelocity, desired, _acceleration.Value, deltaTime);

                case BossState.Dash:
                    return _brain.DashDirection * _config.DashSpeed;

                default: // brake to a stop
                    return ChaserSteering.Steer(_body.linearVelocity, Vector2.zero, _config.BrakeAcceleration, deltaTime);
            }
        }

        private void OnDamageDealt()
        {
            if (_brain != null && _brain.State == BossState.Dash)
            {
                _hitTargetThisDash = true; // consumed on the next physics step
            }
        }

        private void OnDied(Enemy enemy)
        {
            _defeated.Raise(new BossDefeatedInfo(
                _body.position, _navigator.BodyRadius, _config.DeathSeconds, _config.DeathExplosions, _renderer,
                _enemy.Definition.ShardColor));
        }
    }
}
