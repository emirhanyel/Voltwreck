using UnityEngine;

namespace Game.Gameplay.Waves
{
    /// <summary>The waves of one run, in order, and the pause between them.</summary>
    [CreateAssetMenu(fileName = "WaveSet", menuName = "Voltwreck/Wave Set")]
    public sealed class WaveSetSO : ScriptableObject
    {
        [Tooltip("Played in order. Clearing the last one wins the run.")]
        [SerializeField] private WaveDefinitionSO[] _waves = new WaveDefinitionSO[0];

        [Tooltip("Seconds between a wave's last kill and the upgrade pick, so the last explosion is seen.")]
        [SerializeField, Min(0f)] private float _clearDelaySeconds = 0.8f;

        [Tooltip("Seconds between the upgrade pick and the next wave.")]
        [SerializeField, Min(0f)] private float _intermissionSeconds = 3f;

        /// <summary>Seconds between a wave's last kill and the upgrade pick.</summary>
        public float ClearDelaySeconds => _clearDelaySeconds;

        /// <summary>Seconds between the upgrade pick and the next wave.</summary>
        public float IntermissionSeconds => _intermissionSeconds;

        /// <summary>
        /// Builds the runtime copies of the waves, skipping (and logging) empty slots. Allocates: call once at load.
        /// </summary>
        public WaveSpec[] CreateSpecs()
        {
            if (_waves == null)
            {
                return new WaveSpec[0];
            }

            int valid = 0;
            for (int i = 0; i < _waves.Length; i++)
            {
                if (_waves[i] != null)
                {
                    valid++;
                }
                else
                {
                    Debug.LogError($"{nameof(WaveSetSO)} '{name}' has an empty slot at index {i}; it is skipped.", this);
                }
            }

            var specs = new WaveSpec[valid];
            int next = 0;
            for (int i = 0; i < _waves.Length; i++)
            {
                if (_waves[i] != null)
                {
                    specs[next++] = _waves[i].CreateSpec();
                }
            }

            return specs;
        }
    }
}
