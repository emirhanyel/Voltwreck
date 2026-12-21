using Game.Core.Events;
using UnityEngine;

namespace Game.UI.Popups
{
    /// <summary>Shows a "+N" where each enemy dies.</summary>
    [DisallowMultipleComponent]
    public sealed class ScorePopupSpawner : MonoBehaviour
    {
        [SerializeField] private EnemyKilledEventChannelSO _enemyKilled;
        [SerializeField] private ScorePopupPool _pool;

        private void Awake()
        {
            if (_enemyKilled == null || _pool == null)
            {
                Debug.LogError($"{nameof(ScorePopupSpawner)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _enemyKilled.OnEventRaised += OnEnemyKilled;
        }

        private void OnDisable()
        {
            if (_enemyKilled != null)
            {
                _enemyKilled.OnEventRaised -= OnEnemyKilled;
            }
        }

        private void OnEnemyKilled(EnemyKilledInfo info)
        {
            if (info.ScoreValue > 0)
            {
                _pool.Get().Play(info.Position, info.ScoreValue);
            }
        }
    }
}
