using Game.Core.Events;
using Game.Core.Timing;
using Game.Gameplay.Combat;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// A straight-flying projectile that detects hits with a CircleCast each frame instead of
    /// physics contacts. It needs no Rigidbody2D or Collider2D.
    /// </summary>
    /// <remarks>
    /// Why a cast: by default a Kinematic Rigidbody2D gets no contacts or callbacks against static
    /// colliders (see Rigidbody2D.useFullKinematicContacts). Casting from the old to the new position
    /// also covers the whole path, so fast projectiles can't skip through thin walls at low framerates.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class Projectile : MonoBehaviour
    {
        // Enough to find the closest hit when the path touches several colliders in one frame.
        private const int MaxHitsPerCast = 4;

        [Tooltip("Layers the projectile stops on (walls, later enemies). Leave the player's layer out.")]
        [SerializeField] private LayerMask _hitMask;

        [Tooltip("Radius of the cast, in world units. Match the sprite's visible size.")]
        [SerializeField, Min(0.001f)] private float _radius = 0.1f;

        [Tooltip("Whether trigger colliders count as hits.")]
        [SerializeField] private bool _hitTriggers;

        [Tooltip("Optional. Raised on every hit (hit sparks). Leave empty for projectiles without hit effects.")]
        [SerializeField] private ProjectileHitEventChannelSO _hitChannel;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[MaxHitsPerCast];
        private readonly Countdown _lifetime = new Countdown();
        private ContactFilter2D _contactFilter;
        private IObjectPool<Projectile> _pool;
        private Vector2 _direction;
        private float _speed;
        private float _damage;
        private bool _isActive;

        /// <summary>Sets the pool this projectile returns to. Called once by <see cref="ProjectilePool"/>.</summary>
        public void Bind(IObjectPool<Projectile> pool)
        {
            _pool = pool;
        }

        /// <summary>Places the projectile and starts its flight.</summary>
        public void Launch(Vector2 position, Vector2 direction, float speed, float lifetime, float damage)
        {
            _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
            _speed = speed;
            _damage = damage;
            _lifetime.Start(lifetime);
            _isActive = true;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation(
                new Vector3(position.x, position.y, transform.position.z),
                Quaternion.Euler(0f, 0f, angle));
        }

        private void Awake()
        {
            BuildContactFilter();
        }

        private void OnValidate()
        {
            BuildContactFilter();
        }

        private void Update()
        {
            if (!_isActive)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            Vector3 current = transform.position;
            Vector2 origin = current;
            float step = ProjectileMotion.StepDistance(_speed, deltaTime);

            int hitCount = Physics2D.CircleCast(origin, _radius, _direction, _contactFilter, _hits, step);
            if (hitCount > 0)
            {
                OnHit(ClosestHit(hitCount));
                return;
            }

            Vector2 next = ProjectileMotion.Advance(origin, _direction, step);
            transform.position = new Vector3(next.x, next.y, current.z);

            if (_lifetime.Tick(deltaTime))
            {
                Despawn();
            }
        }

        private RaycastHit2D ClosestHit(int hitCount)
        {
            RaycastHit2D closest = _hits[0];
            for (int i = 1; i < hitCount; i++)
            {
                if (_hits[i].distance < closest.distance)
                {
                    closest = _hits[i];
                }
            }

            return closest;
        }

        private void OnHit(RaycastHit2D hit)
        {
            if (_hitChannel != null)
            {
                _hitChannel.Raise(new ProjectileHitInfo(hit.point, hit.normal));
            }

            if (hit.collider.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(_damage);
            }

            Despawn();
        }

        private void Despawn()
        {
            // Guard against releasing twice (the pool throws on double release in debug builds).
            if (!_isActive)
            {
                return;
            }

            _isActive = false;
            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void BuildContactFilter()
        {
            _contactFilter = new ContactFilter2D();
            _contactFilter.SetLayerMask(_hitMask);
            _contactFilter.useTriggers = _hitTriggers;
        }
    }
}
