using System;
using System.Collections.Generic;
using Game.Core.Events;
using Game.Gameplay.Combat;
using Game.Gameplay.Player;
using UnityEngine;

namespace Game.Gameplay.Upgrades
{
    /// <summary>
    /// Scene adapter for the upgrades of a run: makes an offer when a wave is cleared and applies the player's
    /// pick. It doesn't freeze the game or show anything; the game flow and the UI react to its channels.
    /// </summary>
    /// <remarks>
    /// Upgrades last for one run without any reset code: a retry reloads the scene, which builds new stats and
    /// a new loadout. The upgrade assets are only read.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class UpgradeManager : MonoBehaviour
    {
        [SerializeField] private UpgradeSetSO _upgradeSet;
        [SerializeField] private PlayerController _player;

        [Tooltip("Seed of the offers. 0 = different every run.")]
        [SerializeField] private int _seed;

        [Header("Listens to")]
        [Tooltip("Raised by the WaveSpawner after every wave but the last.")]
        [SerializeField] private VoidEventChannelSO _waveCleared;
        [Tooltip("Raised by the upgrade screen with the index of the picked card.")]
        [SerializeField] private IntEventChannelSO _upgradeChosen;

        [Header("Raises")]
        [SerializeField] private UpgradeOfferedEventChannelSO _upgradeOffered;
        [SerializeField] private UpgradePickedEventChannelSO _upgradePicked;

        private UpgradeLoadout _loadout;
        private UpgradeApplier _applier;

        private void Awake()
        {
            if (_upgradeSet == null || _player == null || _waveCleared == null || _upgradeChosen == null
                || _upgradeOffered == null || _upgradePicked == null)
            {
                Debug.LogError($"{nameof(UpgradeManager)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable and Start
                return;
            }

            int seed = _seed != 0 ? _seed : Environment.TickCount;
            List<UpgradeDefinitionSO> upgrades = _upgradeSet.CreateList();
            if (!upgrades.Exists(upgrade => upgrade.IsDamageUpgrade))
            {
                Debug.LogWarning("No upgrade is marked as a damage upgrade, so offers may come without one. "
                    + "Run Voltwreck > Upgrades > Mark Damage Upgrades.", this);
            }

            _loadout = new UpgradeLoadout(upgrades, _upgradeSet.OfferSize, seed);
        }

        private void OnEnable()
        {
            _waveCleared.OnEventRaised += OnWaveCleared;
            _upgradeChosen.OnEventRaised += OnUpgradeChosen;
        }

        private void OnDisable()
        {
            if (_loadout == null)
            {
                return;
            }

            _waveCleared.OnEventRaised -= OnWaveCleared;
            _upgradeChosen.OnEventRaised -= OnUpgradeChosen;
        }

        private void Start()
        {
            // In Start, because the player builds its stats in Awake and Unity's Awake order is undefined.
            if (_player.Stats == null)
            {
                enabled = false; // the player already logged why
                return;
            }

            _applier = new UpgradeApplier(_player.Stats, _player.HealthModel);
        }

        private void OnWaveCleared()
        {
            HealthModel health = _player.HealthModel;
            if (_applier == null || health.IsDead)
            {
                return;
            }

            UpgradeOffer offer = _loadout.CreateOffer(new HealthInfo(health.Current, health.Max));
            if (_loadout.HasOpenOffer)
            {
                _upgradeOffered.Raise(offer);
            }
        }

        private void OnUpgradeChosen(int cardIndex)
        {
            if (_loadout.TryPick(cardIndex, out UpgradeDefinitionSO upgrade, out UpgradeInfo info))
            {
                _applier.Apply(upgrade);
                _upgradePicked.Raise(info); // last: the game flow unfreezes the run on it
            }
        }
    }
}
