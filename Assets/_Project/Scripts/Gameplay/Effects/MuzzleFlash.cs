using Game.Core.Timing;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Effects
{
    /// <summary>
    /// Shows a sprite for a moment each time the <see cref="Weapon"/> fires. Put it on a child of the muzzle.
    /// One reused renderer per weapon, so it needs no pool. Uses scaled time.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MuzzleFlash : MonoBehaviour
    {
        [SerializeField] private GameFeelConfigSO _config;
        [SerializeField] private Weapon _weapon;
        [SerializeField] private SpriteRenderer _renderer;

        private readonly Countdown _countdown = new Countdown();

        private void Awake()
        {
            if (_config == null || _weapon == null || _renderer == null)
            {
                Debug.LogError($"{nameof(MuzzleFlash)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _renderer.enabled = false;
            _weapon.Fired += OnFired;
        }

        private void OnDisable()
        {
            if (_weapon != null)
            {
                _weapon.Fired -= OnFired;
            }

            if (_renderer != null)
            {
                _renderer.enabled = false;
            }
        }

        private void Update()
        {
            if (_renderer.enabled && _countdown.Tick(Time.deltaTime))
            {
                _renderer.enabled = false;
            }
        }

        private void OnFired()
        {
            _countdown.Start(_config.MuzzleFlashDuration);
            _renderer.enabled = !_countdown.IsDone;
        }

        // Editor-only: fills in references when the component is added.
        private void Reset()
        {
            _weapon = GetComponentInParent<Weapon>();
            _renderer = GetComponent<SpriteRenderer>();
        }
    }
}
