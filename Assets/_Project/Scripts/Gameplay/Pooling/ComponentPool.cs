using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Pooling
{
    /// <summary>
    /// Scene-level pool of prefab instances, built on <see cref="ObjectPool{T}"/>. Reusing instances
    /// avoids Instantiate/Destroy (and their garbage) at runtime. Inactive instances are deactivated
    /// GameObjects parented under this pool.
    /// </summary>
    /// <remarks>
    /// Unity can't add a generic component to a GameObject, so make a concrete subclass per type,
    /// e.g. <c>ProjectilePool : ComponentPool&lt;Projectile&gt;</c>. Its serialized fields are saved
    /// on the subclass as if declared there.
    /// </remarks>
    /// <typeparam name="T">The component on the prefab's root.</typeparam>
    public abstract class ComponentPool<T> : MonoBehaviour where T : Component
    {
        [Tooltip("Initial size of the pool's internal storage.")]
        [SerializeField, Min(1)] private int _defaultCapacity = 32;

        [Tooltip("Inactive instances kept at most; extra ones released beyond this are destroyed.")]
        [SerializeField, Min(1)] private int _maxSize = 256;

        [Tooltip("Instances created up front in Awake, so the first uses don't instantiate.")]
        [SerializeField, Min(0)] private int _prewarmCount = 16;

        private ObjectPool<T> _pool;

        /// <summary>Instances currently taken from the pool and not yet released.</summary>
        public int CountActive => _pool != null ? _pool.CountActive : 0;

        /// <summary>The pool instances return themselves to. Valid from Awake on.</summary>
        protected IObjectPool<T> Pool => _pool;

        /// <summary>The prefab to instantiate. Null disables the pool (with an error).</summary>
        protected abstract T Prefab { get; }

        /// <summary>Takes an active instance from the pool, creating one if none is free.</summary>
        public T Get()
        {
            return _pool.Get();
        }

        /// <summary>Called once per instance right after it is created, e.g. to give it the pool.</summary>
        protected abstract void OnCreated(T instance);

        /// <summary>Called when an instance leaves the pool. The default activates it.</summary>
        protected virtual void OnTakeFromPool(T instance)
        {
            instance.gameObject.SetActive(true);
        }

        /// <summary>Called when an instance returns to the pool. The default deactivates it.</summary>
        protected virtual void OnReturnToPool(T instance)
        {
            instance.gameObject.SetActive(false);
        }

        protected virtual void Awake()
        {
            if (Prefab == null)
            {
                Debug.LogError($"{GetType().Name} on '{name}' has no prefab.", this);
                enabled = false;
                return;
            }

            // collectionCheck catches double releases, at an O(n) cost per release: debug builds only.
            _pool = new ObjectPool<T>(
                CreateInstance,
                OnTakeFromPool,
                OnReturnToPool,
                DestroyInstance,
                Debug.isDebugBuild,
                _defaultCapacity,
                _maxSize);

            Prewarm();
        }

        protected virtual void OnDestroy()
        {
            _pool?.Clear();
        }

        private void Prewarm()
        {
            // One-off allocation at load time, not in a hot path.
            var warm = new T[_prewarmCount];
            for (int i = 0; i < warm.Length; i++)
            {
                warm[i] = _pool.Get();
            }

            for (int i = 0; i < warm.Length; i++)
            {
                _pool.Release(warm[i]);
            }
        }

        private T CreateInstance()
        {
            T instance = Instantiate(Prefab, transform);
            OnCreated(instance);
            return instance;
        }

        private static void DestroyInstance(T instance)
        {
            if (instance != null)
            {
                Destroy(instance.gameObject);
            }
        }
    }
}
