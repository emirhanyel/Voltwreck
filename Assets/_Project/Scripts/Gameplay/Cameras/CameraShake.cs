using Game.Core.Events;
using Game.Gameplay.Effects;
using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Turns kills and player damage into a camera offset. It never moves the camera itself:
    /// <see cref="CameraFollow"/> asks for the offset, so the two can't fight over the Transform.
    /// </summary>
    /// <remarks>
    /// Ticked with scaled time: it holds while paused and continues after. When the run ends the shake
    /// is cleared and stays off, so the Game Over screen is still. Restart reloads the scene, which resets it.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class CameraShake : MonoBehaviour
    {
        [SerializeField] private GameFeelConfigSO _config;

        [Header("Listens to")]
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private HealthChangedEventChannelSO _playerHealthChanged;
        [SerializeField] private RunEndedEventChannelSO _runEnded;

        private readonly TraumaShake _shake = new TraumaShake();
        private readonly HealthDropDetector _playerDamage = new HealthDropDetector();
        private bool _hasRunEnded;

        /// <summary>Advances the shake and returns the offset to add to the camera position.</summary>
        public Vector2 Advance(float deltaTime)
        {
            if (!isActiveAndEnabled)
            {
                return Vector2.zero;
            }

            _shake.Tick(deltaTime, _config.TraumaDecay, _config.ShakeFrequency);
            return _shake.Offset(_config.ShakeMaxOffset);
        }

        /// <summary>Shakes as much as a kill does, for extra explosions.</summary>
        public void AddKillShake()
        {
            AddTrauma(_config.KillTrauma);
        }

        private void Awake()
        {
            if (_config == null || _enemyKilled == null || _playerHealthChanged == null || _runEnded == null)
            {
                Debug.LogError($"{nameof(CameraShake)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _enemyKilled.OnEventRaised += OnEnemyKilled;
            _playerHealthChanged.OnEventRaised += OnPlayerHealthChanged;
            _runEnded.OnEventRaised += OnRunEnded;
        }

        private void OnDisable()
        {
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }

            if (_playerHealthChanged != null)
            {
                _playerHealthChanged.OnEventRaised -= OnPlayerHealthChanged;
            }

            if (_runEnded != null)
            {
                _runEnded.OnEventRaised -= OnRunEnded;
            }

            _shake.Clear();
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            AddKillShake();
        }

        private void OnPlayerHealthChanged(HealthInfo health)
        {
            if (_playerDamage.Observe(health))
            {
                AddTrauma(_config.PlayerHitTrauma);
            }
        }

        private void OnRunEnded(RunSummary summary)
        {
            _hasRunEnded = true;
            _shake.Clear();
        }

        // The kill that wins the run can reach this listener after RunEnded did, hence the flag.
        private void AddTrauma(float amount)
        {
            if (!_hasRunEnded)
            {
                _shake.AddTrauma(amount);
            }
        }
    }
}
