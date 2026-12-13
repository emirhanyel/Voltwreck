using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// TEMPORARY (until the wave system): spawns an enemy every few seconds at the next spawn point,
    /// round-robin, while fewer than a maximum are alive.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class DebugEnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyPool _pool;

        [Tooltip("What the enemies chase (the player).")]
        [SerializeField] private Transform _target;

        [Tooltip("Positions used in order, then from the start again.")]
        [SerializeField] private Transform[] _spawnPoints;

        [Tooltip("Seconds between spawns.")]
        [SerializeField, Min(0.05f)] private float _interval = 2f;

        [Tooltip("No spawn while this many enemies from the pool are alive.")]
        [SerializeField, Min(1)] private int _maxAlive = 15;

        private readonly Countdown _countdown = new Countdown();
        private int _nextPoint;

        private void Start()
        {
            if (_pool == null || _target == null || _spawnPoints == null || _spawnPoints.Length == 0)
            {
                Debug.LogError($"{nameof(DebugEnemySpawner)} on '{name}' has unassigned references.", this);
                enabled = false;
                return;
            }

            _countdown.Start(_interval);
        }

        private void Update()
        {
            if (!_countdown.Tick(Time.deltaTime))
            {
                return;
            }

            _countdown.Start(_interval);
            if (_pool.CountActive >= _maxAlive)
            {
                return;
            }

            Transform point = _spawnPoints[_nextPoint];
            _nextPoint = (_nextPoint + 1) % _spawnPoints.Length;
            if (point != null)
            {
                _pool.Spawn(point.position, _target);
            }
        }
    }
}
