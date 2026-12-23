using Game.Core.Events;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Input;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>
    /// Composition root for the player: builds the runtime stats from the config and drives the
    /// other player components in a fixed order each frame (input, then move, then aim, then fire),
    /// so nothing depends on Unity's undefined Update order between components.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerConfigSO _config;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Weapon _weapon;
        [SerializeField] private Health _health;

        [Tooltip("Optional. Turns the hull sprite toward the move direction.")]
        [SerializeField] private PlayerHull _hull;

        [Tooltip("Raised once when the player's HP reaches zero.")]
        [SerializeField] private VoidEventChannelSO _playerDied;

        [Tooltip("Raised with the player's (current, max) HP at start and on every change, for the HUD.")]
        [SerializeField] private HealthChangedEventChannelSO _healthChanged;

        [Tooltip("Raised on every kill, for upgrades that heal per kill. Optional: without it they do nothing.")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;

        [Tooltip("Raised when the boss dies. The run is won then, so the player takes no more damage. Optional.")]
        [SerializeField] private BossDefeatedEventChannelSO _bossDefeated;

        /// <summary>Runtime stats; upgrades add modifiers here. Null before Awake.</summary>
        public PlayerStats Stats { get; private set; }

        /// <summary>The player's HP. Null before Awake.</summary>
        public HealthModel HealthModel => _health != null ? _health.Model : null;

        private void Awake()
        {
            if (_config == null || _input == null || _motor == null || _aim == null || _weapon == null || _health == null)
            {
                Debug.LogError($"{nameof(PlayerController)} on '{name}' has unassigned references.", this);
                enabled = false;
                return;
            }

            Stats = PlayerStats.FromConfig(_config);
            _motor.Initialize(Stats.MoveSpeed);
            _aim.Initialize(_config.AimDeadzone, _config.AutoFireThreshold);
            _weapon.Initialize(Stats.Weapon);
            _health.Initialize(Stats.MaxHealth);
            _health.Died += OnDied;
            _health.Changed += OnHealthChanged;
        }

        private void OnEnable()
        {
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised += OnEnemyKilled;
            }

            if (_bossDefeated != null)
            {
                _bossDefeated.OnEventRaised += OnBossDefeated;
            }
        }

        private void OnDisable()
        {
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }

            if (_bossDefeated != null)
            {
                _bossDefeated.OnEventRaised -= OnBossDefeated;
            }
        }

        private void Start()
        {
            // Start runs after every OnEnable in the scene, so the HUD is already listening.
            HealthModel model = _health.Model;
            OnHealthChanged(model.Current, model.Max);
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Died -= OnDied;
                _health.Changed -= OnHealthChanged;
            }
        }

        private void Update()
        {
            // Frozen (paused or game over, time scale 0): ignore input. Otherwise the click that resumes
            // the game would fire a shot, because a ready weapon fires even with deltaTime 0.
            if (Time.deltaTime <= 0f)
            {
                _motor.SetMoveInput(Vector2.zero);
                return;
            }

            Vector2 move = _input.Move;
            _motor.SetMoveInput(move);
            if (_hull != null)
            {
                _hull.Tick(move, Time.deltaTime);
            }

            _aim.Tick(_input.AimStick, _input.LastAimInputWasPointer, _input.PointerScreenPosition,
                _input.AimTouch, move);
            _weapon.Tick(Time.deltaTime, _input.FireHeld || _aim.AutoFire);
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            // 0 without the upgrade; the model ignores that, and a dead player.
            _health.Model.Heal(Stats.HealthPerKill.Value);
        }

        private void OnBossDefeated(BossDefeatedInfo info)
        {
            _health.IsInvulnerable = true; // until the scene reloads
        }

        private void OnDied()
        {
            // Placeholder until the game-over flow: stop reading input, stop moving, stop firing.
            _input.enabled = false;
            _motor.SetMoveInput(Vector2.zero);
            enabled = false;

            if (_playerDied != null)
            {
                _playerDied.Raise();
            }

            Debug.Log("Player died.", this);
        }

        private void OnHealthChanged(float current, float max)
        {
            if (_healthChanged != null)
            {
                _healthChanged.Raise(new HealthInfo(current, max));
            }
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _input = GetComponent<PlayerInputReader>();
            _motor = GetComponent<PlayerMotor>();
            _aim = GetComponent<PlayerAim>();
            _weapon = GetComponentInChildren<Weapon>();
            _health = GetComponent<Health>();
            _hull = GetComponent<PlayerHull>();
        }
    }
}
