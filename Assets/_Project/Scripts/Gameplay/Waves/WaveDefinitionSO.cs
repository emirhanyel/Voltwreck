using UnityEngine;

namespace Game.Gameplay.Waves
{
    /// <summary>Designer-tuned data for one wave: which enemies, how fast they come, how many at once.</summary>
    [CreateAssetMenu(fileName = "WaveDefinition", menuName = "Voltwreck/Wave Definition")]
    public sealed class WaveDefinitionSO : ScriptableObject
    {
        [Tooltip("Enemy types and counts. Types are mixed together in a seeded random order.")]
        [SerializeField] private WaveEntry[] _entries = new WaveEntry[0];

        [Tooltip("Seconds between two spawns.")]
        [SerializeField, Min(0.05f)] private float _spawnInterval = 1f;

        [Tooltip("Most enemies of this wave alive at once. Spawning pauses at this cap.")]
        [SerializeField, Min(1)] private int _maxAlive = 10;

        [Tooltip("Announced as BOSS, and never cleared if an enemy of it can't be spawned (a missing boss is not a win).")]
        [SerializeField] private bool _isBossWave;

        /// <summary>Whether this is the boss wave.</summary>
        public bool IsBossWave => _isBossWave;

        /// <summary>Builds the validated runtime copy read by <see cref="WaveScheduler"/>.</summary>
        public WaveSpec CreateSpec()
        {
            return new WaveSpec(_entries ?? new WaveEntry[0], _spawnInterval, _maxAlive, _isBossWave);
        }
    }
}
