using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// The only writer of the visual child's scale. Effects (telegraph, spawn pop-in) each set their own factor and
    /// this multiplies them, so they can't overwrite each other.
    /// </summary>
    /// <remarks>It scales a child, never the root: scaling the root would scale its collider too.</remarks>
    [DisallowMultipleComponent]
    public sealed class VisualScaler : MonoBehaviour
    {
        [Tooltip("Child holding the sprite. Never the root or anything with a collider.")]
        [SerializeField] private Transform _visual;

        private Vector3 _baseScale;
        private float _telegraphFactor = 1f;
        private float _spawnFactor = 1f;
        private bool _isInitialized;
        private bool _canScale;

        /// <summary>Sets the factor of the attack warning. 1 = none.</summary>
        public void SetTelegraphFactor(float factor)
        {
            _telegraphFactor = factor;
            Apply();
        }

        /// <summary>Sets the factor of the spawn pop-in. 1 = none.</summary>
        public void SetSpawnFactor(float factor)
        {
            _spawnFactor = factor;
            Apply();
        }

        private void Apply()
        {
            // On first use instead of in Awake: nothing has changed the scale before that.
            if (!_isInitialized)
            {
                Initialize();
            }

            if (_canScale)
            {
                _visual.localScale = _baseScale * (_telegraphFactor * _spawnFactor);
            }
        }

        private void Initialize()
        {
            _isInitialized = true;
            _canScale = _visual != null
                && _visual != transform
                && !_visual.TryGetComponent(out Collider2D _)
                && !_visual.TryGetComponent(out Rigidbody2D _);
            if (!_canScale)
            {
                Debug.LogWarning($"{nameof(VisualScaler)} on '{name}' needs a visual child without physics; it won't scale.", this);
                return;
            }

            _baseScale = _visual.localScale;
        }
    }
}
