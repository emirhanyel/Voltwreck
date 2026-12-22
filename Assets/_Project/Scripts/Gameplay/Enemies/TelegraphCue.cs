using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Visual warning before an attack: tints the sprite toward a color and, optionally, scales a
    /// visual child up, both following a 0..1 progress.
    /// </summary>
    /// <remarks>
    /// The tint uses <c>SpriteRenderer.color</c> (vertex color), so it keeps sprite batching and doesn't
    /// fight <see cref="Combat.HitFlash"/>, which swaps the material. During a hit flash the
    /// silhouette shader ignores the vertex RGB, so the flash wins for its few frames.
    /// The scale cue only touches the optional <see cref="_visual"/> Transform, never the enemy root:
    /// scaling the root would scale its collider too. Without a valid visual it only tints.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TelegraphCue : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;

        [Tooltip("Optional child holding only the sprite. Scaled during the wind-up. Leave empty to only tint. Never the root or anything with a collider.")]
        [SerializeField] private Transform _visual;

        [Tooltip("Sprite color at the moment of the shot.")]
        [SerializeField] private Color _telegraphColor = new Color(1f, 0.95f, 0.3f, 1f);

        [Tooltip("Visual scale multiplier at the moment of the shot.")]
        [SerializeField, Min(1f)] private float _peakScale = 1.25f;

        private Color _baseColor;
        private Color _originalColor;
        private Vector3 _baseScale;
        private bool _canScale;
        private float _lastProgress = -1f;

        /// <summary>Shows the cue at <paramref name="progress"/> (0 = none, 1 = full). Cheap to call every frame.</summary>
        public void SetProgress(float progress)
        {
            progress = Mathf.Clamp01(progress);
            if (Mathf.Approximately(progress, _lastProgress))
            {
                return;
            }

            _lastProgress = progress;
            ApplyColor();

            if (_canScale)
            {
                _visual.localScale = _baseScale * Mathf.LerpUnclamped(1f, _peakScale, progress);
            }
        }

        /// <summary>Removes the cue (base color and scale). Call on spawn and despawn.</summary>
        public void Clear()
        {
            SetProgress(0f);
        }

        /// <summary>Changes the color shown without a cue, e.g. for the boss's second phase.</summary>
        public void SetBaseColor(Color color)
        {
            _baseColor = color;
            ApplyColor();
        }

        /// <summary>Back to the prefab's own color.</summary>
        public void ResetBaseColor()
        {
            SetBaseColor(_originalColor);
        }

        private void ApplyColor()
        {
            if (_renderer != null)
            {
                _renderer.color = Color.LerpUnclamped(_baseColor, _telegraphColor, Mathf.Max(0f, _lastProgress));
            }
        }

        private void Awake()
        {
            if (_renderer != null)
            {
                _originalColor = _renderer.color;
                _baseColor = _originalColor;
            }

            _canScale = IsSafeToScale(_visual);
            if (_visual != null && !_canScale)
            {
                Debug.LogWarning($"{nameof(TelegraphCue)} on '{name}': '{_visual.name}' is the root or has physics; only tinting.", this);
            }

            if (_canScale)
            {
                _baseScale = _visual.localScale;
            }
        }

        private bool IsSafeToScale(Transform visual)
        {
            return visual != null
                && visual != transform
                && !visual.TryGetComponent(out Collider2D _)
                && !visual.TryGetComponent(out Rigidbody2D _);
        }

        // Editor-only: fills in the renderer found on this object or its children.
        private void Reset()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
            if (_renderer != null && _renderer.transform != transform)
            {
                _visual = _renderer.transform;
            }
        }
    }
}
