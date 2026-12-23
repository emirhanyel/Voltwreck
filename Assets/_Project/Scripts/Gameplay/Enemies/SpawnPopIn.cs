using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Pops the enemy's visual in when it spawns. The collider has its full size from the start.</summary>
    /// <remarks>Uses scaled time, so it waits while the game is paused.</remarks>
    [DisallowMultipleComponent]
    public sealed class SpawnPopIn : MonoBehaviour, IEnemyBehaviour
    {
        [SerializeField] private VisualScaler _scaler;

        [SerializeField, Min(0f)] private float _duration = 0.2f;

        [Tooltip("Scale factor in the first frame.")]
        [SerializeField, Range(0f, 1f)] private float _startScale = 0.2f;

        private float _elapsed;
        private bool _isPlaying;

        public void Initialize(EnemyStats stats)
        {
            if (_scaler == null)
            {
                Debug.LogError($"{nameof(SpawnPopIn)} on '{name}' has unassigned references.", this);
            }
        }

        public void OnSpawn(Transform target)
        {
            _elapsed = 0f;
            _isPlaying = _scaler != null;
            Apply();
        }

        public void OnDespawn()
        {
            _elapsed = _duration;
            Apply();
        }

        /// <summary>Advances the pop-in. Does nothing once it is over.</summary>
        internal void Step(float deltaTime)
        {
            if (_isPlaying)
            {
                _elapsed += deltaTime;
                Apply();
            }
        }

        private void Update()
        {
            Step(Time.deltaTime);
        }

        private void Apply()
        {
            if (_scaler == null)
            {
                return;
            }

            _scaler.SetSpawnFactor(PopInCurve.Scale(_elapsed, _duration, _startScale));
            _isPlaying = _elapsed < _duration;
        }
    }
}
