using System;
using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Combat
{
    /// <summary>
    /// Damages an <see cref="IDamageable"/> on a target layer while this body touches it,
    /// at most once per cooldown. Needs a non-trigger Collider2D and, on this object or the other,
    /// a Dynamic Rigidbody2D (Unity only reports contacts then).
    /// </summary>
    /// <remarks>
    /// Checks both the first contact (OnCollisionEnter2D) and every following step (OnCollisionStay2D):
    /// a fast body can touch and separate within one physics step, and then Stay never fires.
    /// The cooldown keeps Enter + Stay on the same step from hitting twice.
    /// Zero damage is skipped entirely, so a harmless touch never starts the cooldown.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ContactDamage : MonoBehaviour
    {
        [Tooltip("Layers that take contact damage (the Player layer).")]
        [SerializeField] private LayerMask _targetMask;

        private readonly Countdown _cooldown = new Countdown();
        private float _damage;
        private float _cooldownDuration;

        // Cache of the last lookup: an enemy usually touches the same collider every step.
        private Collider2D _cachedCollider;
        private IDamageable _cachedDamageable;

        /// <summary>Raised right after this component damaged a target.</summary>
        public event Action DamageDealt;

        /// <summary>Sets the damage per hit and the seconds between hits. Also clears the cooldown.</summary>
        public void Configure(float damage, float cooldown)
        {
            _damage = damage;
            _cooldownDuration = cooldown;
            _cooldown.Start(0f);
        }

        /// <summary>Changes the damage per hit and keeps the running cooldown (unlike <see cref="Configure"/>).</summary>
        public void SetDamage(float damage)
        {
            _damage = damage;
        }

        private void FixedUpdate()
        {
            Tick(Time.fixedDeltaTime);
        }

        /// <summary>Runs the cooldown. EditMode tests call it directly, because FixedUpdate doesn't run there.</summary>
        internal void Tick(float deltaTime)
        {
            _cooldown.Tick(deltaTime);
        }

        // Called by Unity on the physics step the two colliders start touching.
        private void OnCollisionEnter2D(Collision2D collision)
        {
            TryDamage(collision.collider);
        }

        // Called by Unity every physics step while the two colliders touch.
        private void OnCollisionStay2D(Collision2D collision)
        {
            TryDamage(collision.collider);
        }

        /// <summary>Damages the owner of a touching collider if it is a target and the cooldown is over.</summary>
        internal void TryDamage(Collider2D other)
        {
            if (_damage <= 0f || !_cooldown.IsDone)
            {
                return;
            }

            if ((_targetMask.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            IDamageable target = Resolve(other);
            if (target == null)
            {
                return;
            }

            target.TakeDamage(_damage);
            _cooldown.Start(_cooldownDuration);
            DamageDealt?.Invoke();
        }

        private IDamageable Resolve(Collider2D other)
        {
            if (other != _cachedCollider)
            {
                _cachedCollider = other;
                _cachedDamageable = other.TryGetComponent(out IDamageable damageable) ? damageable : null;
            }

            return _cachedDamageable;
        }
    }
}
