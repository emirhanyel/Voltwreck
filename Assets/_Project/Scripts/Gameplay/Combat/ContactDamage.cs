using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Combat
{
    /// <summary>
    /// Damages an <see cref="IDamageable"/> on a target layer while this body touches it,
    /// at most once per cooldown. Needs a non-trigger Collider2D and, on this object or the other,
    /// a Dynamic Rigidbody2D (Unity only reports contacts then).
    /// </summary>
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

        /// <summary>Sets the damage per hit and the seconds between hits. Also clears the cooldown.</summary>
        public void Configure(float damage, float cooldown)
        {
            _damage = damage;
            _cooldownDuration = cooldown;
            _cooldown.Start(0f);
        }

        private void FixedUpdate()
        {
            _cooldown.Tick(Time.fixedDeltaTime);
        }

        // Called by Unity every physics step while the two colliders touch.
        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!_cooldown.IsDone)
            {
                return;
            }

            Collider2D other = collision.collider;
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
