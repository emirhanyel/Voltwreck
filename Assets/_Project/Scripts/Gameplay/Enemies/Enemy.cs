using Game.Core.Events;
using Game.Gameplay.Combat;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Composition root of a pooled enemy: builds its stats from the definition once, wires the
    /// components, resets them on each <see cref="Spawn"/>, and on death raises the kill event and
    /// returns to the pool.
    /// </summary>
    /// <remarks>
    /// Milestone 1 has one enemy type, so this references <see cref="ChaserMotor"/> directly. A second
    /// movement style will introduce a motor interface here.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class Enemy : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private ChaserMotor _motor;
        [SerializeField] private ContactDamage _contactDamage;
        [SerializeField] private HitFlash _hitFlash;

        [Tooltip("Raised on death with the position and score value.")]
        [SerializeField] private EnemyKilledEventChannelSO _killedChannel;

        private EnemyDefinitionSO _definition;
        private IObjectPool<Enemy> _pool;
        private bool _isAlive;

        /// <summary>Runtime stats, or null before <see cref="Initialize"/>.</summary>
        public EnemyStats Stats { get; private set; }

        /// <summary>The definition this enemy was built from.</summary>
        public EnemyDefinitionSO Definition => _definition;

        /// <summary>
        /// One-time setup, called by <see cref="EnemyPool"/> right after instantiation.
        /// The pool owns the definition, so the prefab can't disagree with it.
        /// </summary>
        public void Initialize(EnemyDefinitionSO definition, IObjectPool<Enemy> pool)
        {
            if (_health == null || _motor == null || _contactDamage == null)
            {
                Debug.LogError($"{nameof(Enemy)} on '{name}' has unassigned references.", this);
                return;
            }

            _definition = definition;
            _pool = pool;
            Stats = EnemyStats.FromDefinition(definition);

            _health.Initialize(Stats.MaxHealth);
            _health.Died -= OnDied;
            _health.Died += OnDied;
            _motor.Initialize(Stats.MoveSpeed, Stats.Acceleration);
        }

        /// <summary>
        /// Makes a freshly taken enemy ready to fight. The pool has already placed and activated it.
        /// </summary>
        public void Spawn(Transform target)
        {
            if (Stats == null)
            {
                return;
            }

            _health.ResetToFull();
            _motor.Stop();
            _motor.SetTarget(target);
            _contactDamage.Configure(Stats.ContactDamage.Value, _definition.ContactDamageCooldown);
            if (_hitFlash != null)
            {
                _hitFlash.ResetFlash();
            }

            _isAlive = true;
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Died -= OnDied;
            }
        }

        private void OnDied()
        {
            // Guard: the pool throws on double release (debug builds).
            if (!_isAlive)
            {
                return;
            }

            _isAlive = false;
            if (_killedChannel != null)
            {
                _killedChannel.Raise(new EnemyKilledInfo(_motor.Position, _definition.ScoreValue));
            }

            _motor.SetTarget(null);
            _motor.Stop();

            if (_pool != null)
            {
                _pool.Release(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _health = GetComponent<Health>();
            _motor = GetComponent<ChaserMotor>();
            _contactDamage = GetComponent<ContactDamage>();
            _hitFlash = GetComponent<HitFlash>();
        }
    }
}
