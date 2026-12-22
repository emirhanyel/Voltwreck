using Game.Core.Events;
using Game.Gameplay.Combat;
using UnityEngine;

namespace Game.Gameplay.Enemies.Boss
{
    /// <summary>Publishes the boss's HP on a channel while it is alive, down to 0, for the HUD's boss bar.</summary>
    [DisallowMultipleComponent]
    public sealed class BossHealthPublisher : MonoBehaviour, IEnemyBehaviour
    {
        [SerializeField] private Health _health;
        [SerializeField] private HealthChangedEventChannelSO _healthChanged;

        // Prewarming the pool also changes HP; the bar must not appear then.
        private bool _isActive;

        public void Initialize(EnemyStats stats)
        {
            if (_health == null || _healthChanged == null)
            {
                Debug.LogError($"{nameof(BossHealthPublisher)} on '{name}' has unassigned references.", this);
                return;
            }

            _health.Changed -= OnChanged;
            _health.Changed += OnChanged;
        }

        public void OnSpawn(Transform target)
        {
            _isActive = _healthChanged != null;
            OnChanged(_health.Model.Current, _health.Model.Max);
        }

        public void OnDespawn()
        {
            _isActive = false;
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.Changed -= OnChanged;
            }
        }

        private void OnChanged(float current, float max)
        {
            if (_isActive)
            {
                _healthChanged.Raise(new HealthInfo(current, max));
            }
        }
    }
}
