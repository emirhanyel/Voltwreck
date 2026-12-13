using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Scene-level pool of <see cref="Projectile"/>s, shared by every weapon that references it.
    /// Pooling avoids Instantiate/Destroy (and their garbage) for every shot.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProjectilePool : MonoBehaviour
    {
        [SerializeField] private Projectile _prefab;

        [Tooltip("Initial size of the pool's internal storage.")]
        [SerializeField, Min(1)] private int _defaultCapacity = 32;

        [Tooltip("Inactive projectiles kept at most; extra ones released beyond this are destroyed.")]
        [SerializeField, Min(1)] private int _maxSize = 256;

        [Tooltip("Projectiles created up front in Awake, so the first shots don't instantiate.")]
        [SerializeField, Min(0)] private int _prewarmCount = 16;

        private ObjectPool<Projectile> _pool;

        /// <summary>Takes an active projectile from the pool. Call <see cref="Projectile.Launch"/> on it.</summary>
        public Projectile Get()
        {
            return _pool.Get();
        }

        private void Awake()
        {
            // collectionCheck catches double releases, at an O(n) cost per release: debug builds only.
            _pool = new ObjectPool<Projectile>(
                CreateProjectile,
                OnGet,
                OnRelease,
                OnDestroyProjectile,
                Debug.isDebugBuild,
                _defaultCapacity,
                _maxSize);

            Prewarm();
        }

        private void OnDestroy()
        {
            _pool?.Clear();
        }

        private void Prewarm()
        {
            // One-off allocation at load time, not in a hot path.
            var warm = new Projectile[_prewarmCount];
            for (int i = 0; i < warm.Length; i++)
            {
                warm[i] = _pool.Get();
            }

            for (int i = 0; i < warm.Length; i++)
            {
                _pool.Release(warm[i]);
            }
        }

        private Projectile CreateProjectile()
        {
            Projectile projectile = Instantiate(_prefab, transform);
            projectile.Bind(_pool);
            return projectile;
        }

        private static void OnGet(Projectile projectile)
        {
            projectile.gameObject.SetActive(true);
        }

        private static void OnRelease(Projectile projectile)
        {
            projectile.gameObject.SetActive(false);
        }

        private static void OnDestroyProjectile(Projectile projectile)
        {
            if (projectile != null)
            {
                Destroy(projectile.gameObject);
            }
        }
    }
}
