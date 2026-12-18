using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Keeps a Dynamic Rigidbody2D inside a distance band around the target and strafes sideways
    /// there, using <see cref="GunnerSteering"/>, <see cref="GunnerStrafe"/> and
    /// <see cref="ChaserSteering.Steer"/> for inertia.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class GunnerMotor : MonoBehaviour, IEnemyBehaviour, IFacingSource
    {
        [SerializeField] private GunnerConfigSO _config;

        private Rigidbody2D _body;
        private GunnerStrafe _strafe;
        private Stat _moveSpeed;
        private Stat _acceleration;
        private Transform _target;

        /// <summary>Always toward the target, also while strafing.</summary>
        public Vector2 FacingDirection =>
            _target == null ? Vector2.zero : (Vector2)_target.position - _body.position;

        public void Initialize(EnemyStats stats)
        {
            if (_config == null)
            {
                Debug.LogError($"{nameof(GunnerMotor)} on '{name}' has no config.", this);
                return;
            }

            _moveSpeed = stats.MoveSpeed;
            _acceleration = stats.Acceleration;

            // Seeded per instance so Gunners spawned in the same frame don't flip in sync.
            var random = new System.Random(unchecked((System.Environment.TickCount * 397) ^ GetInstanceID()));
            _strafe = new GunnerStrafe(_config.StrafeFlipMinSeconds, _config.StrafeFlipMaxSeconds, random);
        }

        public void OnSpawn(Transform target)
        {
            Stop();
            _strafe?.Reset();
            _target = target;
        }

        public void OnDespawn()
        {
            _target = null;
            Stop();
        }

        private void Stop()
        {
            _body.linearVelocity = Vector2.zero;
            _body.angularVelocity = 0f;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (_strafe == null || _target == null)
            {
                return;
            }

            float deltaTime = Time.fixedDeltaTime;
            _strafe.Tick(deltaTime);

            float speed = _moveSpeed.Value;
            Vector2 desired = GunnerSteering.DesiredVelocity(
                _body.position, _target.position, _config.MinDistance, _config.MaxDistance,
                speed, speed * _config.StrafeSpeedFactor, _strafe.Sign);
            _body.linearVelocity = ChaserSteering.Steer(_body.linearVelocity, desired, _acceleration.Value, deltaTime);
        }

        // Editor-only: called when the component is added or "Reset" is clicked.
        private void Reset()
        {
            EnemyBodySetup.Configure(GetComponent<Rigidbody2D>());
        }
    }
}
