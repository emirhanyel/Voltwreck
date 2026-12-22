using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Thin Unity adapter around <see cref="NavigationSteering"/>: answers its wall and neighbour queries
    /// with non-allocating Physics2D calls and resets it on each spawn. The enemy's motor drives it from
    /// FixedUpdate (<see cref="UpdateNavigation"/>, then <see cref="Refine"/>); it has no update of its own.
    /// </summary>
    /// <remarks>
    /// Sizes are read from the colliders (this body's CircleCollider2D, the target's), so the same component
    /// and config work for small enemies and the boss.
    /// </remarks>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    [DisallowMultipleComponent]
    public sealed class EnemyNavigator : MonoBehaviour, IEnemyBehaviour, IWallQuery, INeighbourQuery
    {
        // Enough for a cast that grazes one wall before reaching the blocking one.
        private const int MaxWallHits = 8;

        // Strict casts ignore only walls they move along or away from; this absorbs float error.
        private const float StrictGrazeTolerance = 0.001f;

        // Most neighbours considered for separation, plus one slot for this enemy's own collider.
        private const int MaxNeighbours = 8;

        [SerializeField] private NavigationConfigSO _config;

        [Tooltip("Layers enemies walk around (the Wall layer).")]
        [SerializeField] private LayerMask _wallMask;

        [Tooltip("Layers of the other enemies, for separation (the Enemy layer).")]
        [SerializeField] private LayerMask _enemyMask;

        private readonly RaycastHit2D[] _wallHits = new RaycastHit2D[MaxWallHits];
        private readonly Collider2D[] _neighbourHits = new Collider2D[MaxNeighbours + 1];
        private ContactFilter2D _wallFilter;
        private ContactFilter2D _enemyFilter;
        private Rigidbody2D _body;
        private CircleCollider2D _collider;
        private NavigationSteering _steering;
        private System.Random _random;
        private float _grazeTolerance;
        private float _defaultTargetRadius;
        private float _checkInterval;
        private float _lineOfFireRadius;
        private Vector2 _lastGoal;

        /// <summary>Where to steer this step: the goal, or a corner around the wall in the way.</summary>
        public Vector2 Waypoint => _steering != null ? _steering.Waypoint : _lastGoal;

        /// <summary>No wall between the body and the target. True when navigation isn't set up.</summary>
        public bool HasClearPath => _steering == null || _steering.HasClearPath;

        /// <summary>No wall in the way of a shot at the target. True when navigation isn't set up.</summary>
        public bool HasLineOfFire => _steering == null || _steering.HasLineOfFire;

        /// <summary>The body radius used for navigation, in world units.</summary>
        public float BodyRadius => _steering != null ? _steering.BodyRadius : 0f;

        /// <summary>
        /// Turns on <see cref="HasLineOfFire"/> for shots of this radius (0 = off). Can be called before or
        /// after the navigator is set up.
        /// </summary>
        public void SetLineOfFireRadius(float radius)
        {
            _lineOfFireRadius = radius;
            _steering?.SetLineOfFireRadius(radius);
        }

        public void Initialize(EnemyStats stats)
        {
        }

        public void OnSpawn(Transform target)
        {
            if (_steering == null)
            {
                return;
            }

            _steering.SetBodyRadius(ScaledRadius(_collider));
            _steering.SetTargetRadius(TargetRadius(target));

            float angle = (float)(_random.NextDouble() * 2.0 * System.Math.PI);
            _steering.Reset(
                (float)_random.NextDouble() * _checkInterval,
                new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)),
                _random.Next(2) == 0 ? -1 : 1);
        }

        public void OnDespawn()
        {
        }

        /// <summary>Checks the route to <paramref name="goal"/> when due. Call once per physics step, before reading the results.</summary>
        public void UpdateNavigation(Vector2 goal, float deltaTime)
        {
            _lastGoal = goal;
            _steering?.Update(deltaTime, _body.position, goal);
        }

        /// <summary>
        /// Adds separation to <paramref name="desired"/>, limits it to <paramref name="speed"/> and slides it
        /// along a wall ahead.
        /// </summary>
        /// <param name="blocked">True at a dead end; the result is then zero.</param>
        public Vector2 Refine(Vector2 desired, float speed, out bool blocked)
        {
            if (_steering == null)
            {
                blocked = false;
                return Vector2.ClampMagnitude(desired, speed);
            }

            return _steering.Refine(_body.position, desired, speed, out blocked);
        }

        /// <summary>
        /// Sets the navigator up from code. Awake calls it with the serialized values; EditMode tests call it
        /// directly (Awake doesn't run there).
        /// </summary>
        /// <param name="seed">Seed of the first check's delay, for repeatable tests. Null = different per enemy.</param>
        internal void Configure(NavigationSettings settings, LayerMask wallMask, LayerMask enemyMask, int? seed = null)
        {
            _body = GetComponent<Rigidbody2D>();
            _collider = GetComponent<CircleCollider2D>();
            _wallMask = wallMask;
            _enemyMask = enemyMask;
            _grazeTolerance = settings.GrazeTolerance;
            _defaultTargetRadius = settings.DefaultTargetRadius;
            _checkInterval = settings.CheckInterval;

            _wallFilter = new ContactFilter2D();
            _wallFilter.SetLayerMask(wallMask);
            _wallFilter.useTriggers = false;

            _enemyFilter = new ContactFilter2D();
            _enemyFilter.SetLayerMask(enemyMask);
            _enemyFilter.useTriggers = false;

            // Seeded per instance so enemies spawned in the same frame check on different frames.
            _random = new System.Random(seed ?? unchecked((System.Environment.TickCount * 397) ^ GetInstanceID()));

            _steering = new NavigationSteering(settings, this, this, MaxNeighbours);
            _steering.SetBodyRadius(ScaledRadius(_collider));
            _steering.SetLineOfFireRadius(_lineOfFireRadius);
        }

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError($"{nameof(EnemyNavigator)} on '{name}' has no config; it will move straight at its target.", this);
                _body = GetComponent<Rigidbody2D>();
                return;
            }

            Configure(_config.ToSettings(), _wallMask, _enemyMask);
        }

        bool IWallQuery.CircleCast(Vector2 origin, float radius, Vector2 direction, float distance, out WallHit hit, bool strict)
        {
            float tolerance = strict ? StrictGrazeTolerance : _grazeTolerance;
            int count = Physics2D.CircleCast(origin, radius, direction, _wallFilter, _wallHits, distance);

            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                RaycastHit2D candidate = _wallHits[i];

                // Only walls the cast moves into count: not one touched from behind, not a graze.
                if (Vector2.Dot(candidate.normal, direction) > -tolerance || candidate.distance >= bestDistance)
                {
                    continue;
                }

                best = i;
                bestDistance = candidate.distance;
            }

            if (best < 0)
            {
                hit = default;
                return false;
            }

            RaycastHit2D blocking = _wallHits[best];
            Bounds bounds = blocking.collider.bounds;
            hit = new WallHit(blocking.point, blocking.normal, blocking.distance,
                new Rect(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
            return true;
        }

        int INeighbourQuery.FindNeighbours(Vector2 position, float radius, Vector2[] positions, float[] radii)
        {
            int found = Physics2D.OverlapCircle(position, radius, _enemyFilter, _neighbourHits);

            int written = 0;
            for (int i = 0; i < found && written < positions.Length; i++)
            {
                Collider2D other = _neighbourHits[i];
                if (other == _collider)
                {
                    continue;
                }

                Bounds bounds = other.bounds;
                positions[written] = bounds.center;
                radii[written] = Mathf.Max(bounds.extents.x, bounds.extents.y);
                written++;
            }

            return written;
        }

        private float TargetRadius(Transform target)
        {
            if (target != null && target.TryGetComponent(out CircleCollider2D targetCollider))
            {
                return ScaledRadius(targetCollider);
            }

            return _defaultTargetRadius;
        }

        private static float ScaledRadius(CircleCollider2D circle)
        {
            Vector3 scale = circle.transform.lossyScale;
            return circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
        }
    }
}
