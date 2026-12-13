using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Steers a Dynamic Rigidbody2D toward a target using <see cref="ChaserSteering"/>.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class ChaserMotor : MonoBehaviour
    {
        private Rigidbody2D _body;
        private Stat _moveSpeed;
        private Stat _acceleration;
        private Transform _target;

        /// <summary>World position of the body (the physics position, not the interpolated Transform).</summary>
        public Vector2 Position => _body.position;

        /// <summary>Gives the motor its stats. Until then it doesn't move the body.</summary>
        public void Initialize(Stat moveSpeed, Stat acceleration)
        {
            _moveSpeed = moveSpeed;
            _acceleration = acceleration;
        }

        /// <summary>Sets what to chase. Null stops steering (the body coasts and is slowed by damping).</summary>
        public void SetTarget(Transform target)
        {
            _target = target;
        }

        /// <summary>Clears all velocity, e.g. when taken from or returned to a pool.</summary>
        public void Stop()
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
            var body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            // A sleeping body stops reporting OnCollisionStay2D, which contact damage relies on.
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }
    }
}
