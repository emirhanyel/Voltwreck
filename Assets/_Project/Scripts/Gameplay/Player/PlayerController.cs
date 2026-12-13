using Game.Gameplay.Input;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>
    /// Composition root for the player: builds the runtime stats from the config and drives the
    /// other player components in a fixed order each frame (input, then move, then aim, then fire),
    /// so nothing depends on Unity's undefined Update order between components.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerConfigSO _config;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerAim _aim;
        [SerializeField] private Weapon _weapon;

        /// <summary>Runtime stats. Upgrades will add modifiers here.</summary>
        public PlayerStats Stats { get; private set; }

        private void Awake()
        {
            if (_config == null || _input == null || _motor == null || _aim == null || _weapon == null)
            {
                Debug.LogError($"{nameof(PlayerController)} on '{name}' has unassigned references.", this);
                enabled = false;
                return;
            }

            Stats = PlayerStats.FromConfig(_config);
            _motor.Initialize(Stats.MoveSpeed);
            _aim.Initialize(_config.AimDeadzone, _config.AutoFireThreshold);
            _weapon.Initialize(Stats.Weapon);
        }

        private void Update()
        {
            Vector2 move = _input.Move;
            _motor.SetMoveInput(move);
            _aim.Tick(_input.AimStick, _input.LastAimInputWasPointer, _input.PointerScreenPosition, move);
            _weapon.Tick(Time.deltaTime, _input.FireHeld || _aim.AutoFire);
        }

        // Editor-only: fills in references found on this object and its children.
        private void Reset()
        {
            _input = GetComponent<PlayerInputReader>();
            _motor = GetComponent<PlayerMotor>();
            _aim = GetComponent<PlayerAim>();
            _weapon = GetComponentInChildren<Weapon>();
        }
    }
}
