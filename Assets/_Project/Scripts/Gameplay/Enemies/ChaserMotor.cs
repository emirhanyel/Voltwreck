using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Steers a Dynamic Rigidbody2D toward a target using <see cref="ChaserSteering"/>.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class ChaserMotor : MonoBehaviour, IEnemyBehaviour, IFacingSource
    {
        [Tooltip("Slower than this (units per second), it faces the target instead of its movement.")]
        [SerializeField, Min(0f)] private float _minFacingSpeed = 0.3f;

        private Rigidbody2D _body;
        private Stat _moveSpeed;
        private Stat _acceleration;
        private Transform _target;

        /// <summary>The movement direction, or toward the target when nearly stopped.</summary>
        public Vector2 FacingDirection => _target == null
            ? Vector2.zero
            : FacingMath.DirectionOrFallback(_body.linearVelocity, (Vector2)_target.position - _body.position, _minFacingSpeed);

        /// <summary>Takes the speed stats. Until then it doesn't move the body.</summary>
        public void Initialize(EnemyStats stats)
        {
            _moveSpeed = stats.MoveSpeed;
            _acceleration = stats.Acceleration;
        }

        public void OnSpawn(Transform target)
        {
            Stop();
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
            if (_moveSpeed == null || _target == null)
            {
                return;
            }

            Vector2 desired = ChaserSteering.DesiredVelocity(_body.position, _target.position, _moveSpeed.Value);
            _body.linearVelocity = ChaserSteering.Steer(_body.linearVelocity, desired, _acceleration.Value, Time.fixedDeltaTime);
        }

        // Editor-only: called when the component is added or "Reset" is clicked.
        // Configures the body for a top-down chaser so the prefab setup can't get it wrong.
        private void Reset()
        {
            EnemyBodySetup.Configure(GetComponent<Rigidbody2D>());
        }
    }
}
