using Game.Core.Events;
using Game.Core.Stats;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies.Navigation;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Drives a Dynamic Rigidbody2D through the <see cref="ChargerBrain"/> cycle: chases slowly, stops and
    /// telegraphs, dashes in the locked direction, then recovers. Boosts <see cref="ContactDamage"/> only
    /// while dashing. It approaches around walls, and only winds up when the <see cref="EnemyNavigator"/> sees
    /// no wall between it and the player.
    /// </summary>
    /// <remarks>
    /// Walls are detected with a <see cref="DashWallProbe"/> ahead of the dash instead of OnCollisionEnter2D: the cast also sees a wall it already touches
    /// when the dash starts (Enter wouldn't fire again), and it stops the dash before the physics solver
    /// turns a shallow hit into a slide along the wall. It sweeps the body's own collider shape, so no
    /// radius is duplicated here. A hit on the player is reported by <see cref="ContactDamage.DamageDealt"/>
    /// and also ends the dash.
    /// </remarks>
    [RequireComponent(typeof(Rigidbody2D), typeof(EnemyNavigator))]
    [DisallowMultipleComponent]
    public sealed class ChargerMotor : MonoBehaviour, IEnemyBehaviour, IFacingSource
    {
        [SerializeField] private ChargerConfigSO _config;

        [Tooltip("Wind-up and dash visual.")]
        [SerializeField] private TelegraphCue _cue;

        [Tooltip("Gets the dash damage while dashing. The definition's contact damage applies otherwise.")]
        [SerializeField] private ContactDamage _contactDamage;

        [Tooltip("Layers that end a dash (the Wall layer).")]
        [SerializeField] private LayerMask _wallMask;

        [Tooltip("Optional. Raised when a wind-up starts, for the sound.")]
        [SerializeField] private VoidEventChannelSO _windUpStarted;

        private Rigidbody2D _body;
        private EnemyNavigator _navigator;
        private DashWallProbe _wallProbe;
        private ChargerBrain _brain;
        private Stat _moveSpeed;
        private Stat _acceleration;
        private Stat _baseContactDamage;
        private Transform _target;
        private bool _hitTargetThisDash;

        /// <summary>
        /// Toward the target while approaching, along the locked dash during the wind-up and dash, and
        /// zero (keep the facing) while recovering.
        /// </summary>
        public Vector2 FacingDirection
        {
            get
            {
                if (_brain == null || _target == null)
                {
                    return Vector2.zero;
                }

                switch (_brain.Phase)
                {
                    case ChargerPhase.Approach:
                        return (Vector2)_target.position - _body.position;

                    case ChargerPhase.WindUp:
                    case ChargerPhase.Dash:
                        return _brain.DashDirection;

                    default: // Recover
                        return Vector2.zero;
                }
            }
        }

        public void Initialize(EnemyStats stats)
        {
            if (_config == null || _contactDamage == null)
            {
                Debug.LogError($"{nameof(ChargerMotor)} on '{name}' has unassigned references.", this);
                return;
            }

            _moveSpeed = stats.MoveSpeed;
            _acceleration = stats.Acceleration;
            _baseContactDamage = stats.ContactDamage;
            _brain = _config.CreateBrain();

            _wallProbe = new DashWallProbe(_body, _wallMask);

            _contactDamage.DamageDealt -= OnDamageDealt;
            _contactDamage.DamageDealt += OnDamageDealt;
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
            _brain?.Reset();
            _hitTargetThisDash = false;
            Stop();

            if (_cue != null)
            {
                _cue.Clear();
            }

            if (_contactDamage != null && _baseContactDamage != null)
            {
                _contactDamage.SetDamage(_baseContactDamage.Value);
            }
        }

        private void Stop()
        {
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _navigator = GetComponent<EnemyNavigator>();
        }

        private void OnDestroy()
        {
            if (_contactDamage != null)
            {
                _contactDamage.DamageDealt -= OnDamageDealt;
            }
        }

        private void FixedUpdate()
        {
            if (_brain == null || _target == null)
            {
                return;
            }

            float deltaTime = Time.fixedDeltaTime;
            Vector2 targetPosition = _target.position;
            Vector2 toTarget = targetPosition - _body.position;
            _navigator.UpdateNavigation(targetPosition, deltaTime);

            ChargerPhase previous = _brain.Phase;
            bool interrupted = previous == ChargerPhase.Dash
                && (_hitTargetThisDash || _wallProbe.IsWallAhead(_brain.DashDirection, _config.DashSpeed * deltaTime));
            ChargerPhase phase = _brain.Tick(deltaTime, toTarget, interrupted, _navigator.HasClearPath);

            if (phase != previous)
            {
                OnPhaseChanged(previous, phase);
            }

            if (interrupted && phase == ChargerPhase.Recover)
            {
                Stop(); // a blocked dash stops dead instead of skidding into the wall or the player
            }
            else
            {
                _body.linearVelocity = VelocityFor(phase, deltaTime);
            }

            if (_cue != null)
            {
                _cue.SetProgress(_brain.TelegraphProgress);
            }
        }

        private void OnPhaseChanged(ChargerPhase previous, ChargerPhase phase)
        {
            if (phase == ChargerPhase.Dash)
            {
                _hitTargetThisDash = false;
                _contactDamage.SetDamage(_config.DashDamage);
            }
            else if (previous == ChargerPhase.Dash)
            {
                _hitTargetThisDash = false;
                _contactDamage.SetDamage(_baseContactDamage.Value);
            }

            if (phase == ChargerPhase.WindUp && _windUpStarted != null)
            {
                _windUpStarted.Raise();
            }
        }

        private Vector2 VelocityFor(ChargerPhase phase, float deltaTime)
        {
            switch (phase)
            {
                case ChargerPhase.Approach:
                    float speed = _moveSpeed.Value;
                    Vector2 desired = ChaserSteering.DesiredVelocity(_body.position, _navigator.Waypoint, speed);
                    desired = _navigator.Refine(desired, speed, out _);
                    return ChaserSteering.Steer(_body.linearVelocity, desired, _acceleration.Value, deltaTime);

                case ChargerPhase.Dash:
                    return _brain.DashDirection * _config.DashSpeed;

                default: // WindUp, Recover: brake to a stop
                    return ChaserSteering.Steer(_body.linearVelocity, Vector2.zero, _config.BrakeAcceleration, deltaTime);
            }
        }

        private void OnDamageDealt()
        {
            if (_brain != null && _brain.Phase == ChargerPhase.Dash)
            {
                _hitTargetThisDash = true; // consumed on the next physics step
            }
        }

        // Editor-only: called when the component is added or "Reset" is clicked.
        private void Reset()
        {
            Rigidbody2D body = GetComponent<Rigidbody2D>();
            EnemyBodySetup.Configure(body);
            // A 14 u/s body: continuous detection keeps it from tunnelling through thin colliders.
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            _cue = GetComponent<TelegraphCue>();
            _contactDamage = GetComponent<ContactDamage>();
        }
    }
}
