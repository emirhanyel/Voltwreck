using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Visual warning before an attack: fades a one-color copy of the sprite in on top of it and, optionally,
    /// scales the visual up, both following a 0..1 progress.
    /// </summary>
    /// <remarks>
    /// An overlay instead of a tint, because a tint multiplies: yellow over an orange or blue sprite hardly shows.
    /// The overlay's color is the renderer's vertex color, so all enemies share one material. Put the overlay on
    /// <see cref="Combat.HitFlash"/>'s list too, so that a hit still turns the whole sprite white.
    /// The scale goes through <see cref="VisualScaler"/>, which also serves the spawn pop-in.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class TelegraphCue : MonoBehaviour
    {
        [Tooltip("The normal sprite. Only its base color is changed, e.g. for the boss's second phase.")]
        [SerializeField] private SpriteRenderer _renderer;

        [Tooltip("Same sprite on top of the normal one, with the shared overlay material.")]
        [SerializeField] private SpriteRenderer _overlay;

        [Tooltip("Optional. Scales the visual during the wind-up. Leave empty to only color it.")]
        [SerializeField] private VisualScaler _scaler;

        [Tooltip("Overlay color of the warning.")]
        [SerializeField] private Color _telegraphColor = new Color(1f, 0.95f, 0.3f, 1f);

        [Tooltip("Overlay opacity at the moment of the shot. Below 1, so the sprite stays recognizable.")]
        [SerializeField, Range(0f, 1f)] private float _overlayStrength = 0.6f;

        [Tooltip("Visual scale multiplier at the moment of the shot.")]
        [SerializeField, Min(1f)] private float _peakScale = 1.25f;

        private Color _originalColor;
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
            if (_overlay != null)
            {
                Color color = _telegraphColor;
                color.a *= _overlayStrength * progress;
                _overlay.color = color;
                _overlay.enabled = progress > 0f; // an idle enemy draws no second sprite
            }

            if (_scaler != null)
            {
                _scaler.SetTelegraphFactor(Mathf.LerpUnclamped(1f, _peakScale, progress));
            }
        }

        /// <summary>Removes the cue. Call on spawn and despawn.</summary>
        public void Clear()
        {
            SetProgress(0f);
        }

        /// <summary>Tints the normal sprite, e.g. for the boss's second phase.</summary>
        public void SetBaseColor(Color color)
        {
            if (_renderer != null)
            {
                _renderer.color = color;
            }
        }

        /// <summary>Back to the prefab's own color.</summary>
        public void ResetBaseColor()
        {
            SetBaseColor(_originalColor);
        }

        private void Awake()
        {
            if (_renderer != null)
            {
                _originalColor = _renderer.color;
            }
        }

        // Editor-only: fills in what is found on this object and its children.
        private void Reset()
        {
            _renderer = GetComponentInChildren<SpriteRenderer>();
            _scaler = GetComponent<VisualScaler>();
        }
    }
}
