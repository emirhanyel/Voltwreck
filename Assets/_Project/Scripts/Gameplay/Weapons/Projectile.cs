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
    /// A piercing projectile flies on through damageable targets, but never through walls.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class Projectile : MonoBehaviour
    {
        // Enough for every collider the path touches in one frame, including targets being passed through.
        private const int MaxHitsPerCast = 8;

        [Tooltip("Layers the projectile stops on (walls, later enemies). Leave the player's layer out.")]
        [SerializeField] private LayerMask _hitMask;

        [Tooltip("Radius of the cast, in world units. Match the sprite's visible size.")]
        [SerializeField, Min(0.001f)] private float _radius = 0.1f;

        [Tooltip("Whether trigger colliders count as hits.")]
        [SerializeField] private bool _hitTriggers;

        [Tooltip("Optional. Raised on every hit (hit sparks). Leave empty for projectiles without hit effects.")]
        [SerializeField] private ProjectileHitEventChannelSO _hitChannel;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[MaxHitsPerCast];
        private readonly PierceTracker _pierce = new PierceTracker();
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
        /// <param name="position">World start position.</param>
        /// <param name="direction">Flight direction; normalized here.</param>
        /// <param name="speed">World units per second.</param>
        /// <param name="lifetime">Seconds before it disappears if nothing stops it.</param>
        /// <param name="damage">Damage per target hit.</param>
        /// <param name="pierce">How many targets it passes through before the one that stops it.</param>
        public void Launch(Vector2 position, Vector2 direction, float speed, float lifetime, float damage, int pierce = 0)
        {
            _direction = direction.sqrMagnitude > 0f ? direction.normalized : Vector2.right;
            _speed = speed;
            _damage = damage;
            _pierce.Reset(pierce);
            _lifetime.Start(lifetime);
            _isActive = true;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.SetPositionAndRotation(
                new Vector3(position.x, position.y, transform.position.z),
                Quaternion.Euler(0f, 0f, angle));
        }

        /// <summary>True while flying.</summary>
        internal bool IsFlying => _isActive;

        /// <summary>Sets what it hits from code, for EditMode tests (Awake doesn't run there).</summary>
        internal void Configure(LayerMask hitMask, float radius)
        {
            _hitMask = hitMask;
            _radius = radius;
            BuildContactFilter();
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
            if (_isActive)
            {
                Step(Time.deltaTime);
            }
        }

        /// <summary>One frame of flight: checks the path ahead, then moves.</summary>
        internal void Step(float deltaTime)
        {
            Vector3 current = transform.position;
            Vector2 origin = current;
            float step = ProjectileMotion.StepDistance(_speed, deltaTime);

            int hitCount = Physics2D.CircleCast(origin, _radius, _direction, _contactFilter, _hits, step);
            if (ProcessHits(hitCount))
            {
                Despawn();
                return;
            }

            Vector2 next = ProjectileMotion.Advance(origin, _direction, step);
            transform.position = new Vector3(next.x, next.y, current.z);

            if (_lifetime.Tick(deltaTime))
            {
                Despawn();
            }
        }

        // Handles this frame's hits from near to far. Returns true if one of them stops the projectile.
        private bool ProcessHits(int hitCount)
        {
            for (int i = 0; i < hitCount; i++)
            {
                MoveClosestTo(i, hitCount);
                RaycastHit2D hit = _hits[i];

                // Still inside a target it already hit in an earlier frame.
                if (!_pierce.CanHit(hit.collider))
                {
                    continue;
                }

                if (_hitChannel != null)
                {
                    _hitChannel.Raise(new ProjectileHitInfo(hit.point, hit.normal));
                }

                if (!hit.collider.TryGetComponent(out IDamageable damageable))
                {
                    return true; // a wall
                }

                bool fliesOn = _pierce.RegisterHit(hit.collider);
                damageable.TakeDamage(_damage);
                if (!fliesOn)
                {
                    return true;
                }
            }

            return false;
        }

        // One step of a selection sort: puts the closest of the hits from index on at that index.
        private void MoveClosestTo(int index, int hitCount)
        {
            int closest = index;
            for (int i = index + 1; i < hitCount; i++)
            {
                if (_hits[i].distance < _hits[closest].distance)
                {
                    closest = i;
                }
            }

            RaycastHit2D swap = _hits[index];
            _hits[index] = _hits[closest];
            _hits[closest] = swap;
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
