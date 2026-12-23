using Game.Core.Timing;
using UnityEngine;

namespace Game.Gameplay.Combat
{
    /// <summary>
    /// Turns the sprites into a silhouette for a moment when <see cref="Health"/> takes damage,
    /// by swapping the renderers' shared material.
    /// </summary>
    /// <remarks>
    /// Only shared materials are swapped: <c>renderer.material</c> would clone the material per enemy, and a
    /// MaterialPropertyBlock on a SpriteRenderer breaks sprite batching. With two shared materials,
    /// enemies keep batching (all normal ones together, all flashing ones together).
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HitFlash : MonoBehaviour
    {
        [SerializeField] private Health _health;
        [Tooltip("Every sprite that flashes, e.g. the player's hull and turret.")]
        [SerializeField] private SpriteRenderer[] _renderers;

        [Tooltip("Shared white-silhouette material (M_SpriteFlash).")]
        [SerializeField] private Material _flashMaterial;

        [Tooltip("Seconds the sprite stays white after a hit.")]
        [SerializeField, Min(0f)] private float _duration = 0.08f;

        private readonly Countdown _countdown = new Countdown();
        private Material[] _normalMaterials;
        private bool _isFlashing;

        /// <summary>Ends any flash and restores the normal material. Call when a pooled object respawns.</summary>
        public void ResetFlash()
        {
            _countdown.Start(0f);
            SetFlashing(false);
        }

        /// <summary>
        /// Shows the silhouette for <paramref name="seconds"/>, e.g. for a boss phase change. A flash that would end
        /// later keeps running.
        /// </summary>
        public void Flash(float seconds)
        {
            if (_renderers == null || _flashMaterial == null)
            {
                return;
            }

            if (seconds > _countdown.Remaining)
            {
                _countdown.Start(seconds);
            }

            SetFlashing(true);
        }

        /// <summary>Sets the references from code, for EditMode tests.</summary>
        internal void Configure(SpriteRenderer[] renderers, Material flashMaterial)
        {
            _renderers = renderers;
            _flashMaterial = flashMaterial;
            SaveNormalMaterials();
        }

        private void Awake()
        {
            SaveNormalMaterials();
        }

        private void OnEnable()
        {
            if (_health != null)
            {
                _health.Damaged += OnDamaged;
            }
        }

        private void OnDisable()
        {
            if (_health != null)
            {
                _health.Damaged -= OnDamaged;
            }

            ResetFlash();
        }

        private void Update()
        {
            if (_isFlashing && _countdown.Tick(Time.deltaTime))
            {
                SetFlashing(false);
            }
        }

        private void OnDamaged(float amount)
        {
            Flash(_duration);
        }

        private void SetFlashing(bool flashing)
        {
            if (_isFlashing == flashing || _normalMaterials == null)
            {
                return;
            }

            _isFlashing = flashing;
            for (int i = 0; i < _normalMaterials.Length; i++)
            {
                if (_renderers[i] != null)
                {
                    _renderers[i].sharedMaterial = flashing ? _flashMaterial : _normalMaterials[i];
                }
            }
        }

        // One array per object, once. The renderers may use different materials.
        private void SaveNormalMaterials()
        {
            if (_renderers == null)
            {
                return;
            }

            _normalMaterials = new Material[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _normalMaterials[i] = _renderers[i] != null ? _renderers[i].sharedMaterial : null;
            }
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _health = GetComponent<Health>();
            _renderers = GetComponentsInChildren<SpriteRenderer>();
        }
    }
}
