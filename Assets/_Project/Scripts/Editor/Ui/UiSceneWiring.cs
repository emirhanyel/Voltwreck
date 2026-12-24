using Game.Bootstrap.Audio;
using Game.Bootstrap.Saving;
using Game.Editor.Art;
using Game.Editor.Audio;
using Game.Gameplay.Cameras;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Flow;
using Game.Gameplay.Input;
using Game.Gameplay.Player;
using Game.Gameplay.Upgrades;
using Game.Gameplay.Waves;
using Game.UI.Pointer;
using Game.UI.Popups;
using Game.UI.Touch;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game.Editor.Ui
{
    /// <summary>Connects the scene's existing objects to the new channels and adds the upgrade manager, the
    /// boss's death sequence, the saved data and the world-space popup pool.</summary>
    internal static class UiSceneWiring
    {
        private const string PopupsName = "ScorePopups";
        private const string SavesName = "GameSaves";
        private const string WreckName = "BossWreck";

        /// <summary>Wires the open scene. Safe to run repeatedly.</summary>
        public static void Apply(UiAssets assets)
        {
            GameManager manager = Find<GameManager>();
            SerializedWiring.Set(manager, "_playRequested", assets.PlayRequested);
            SerializedWiring.Set(manager, "_menuRequested", assets.MenuRequested);
            SerializedWiring.Set(manager, "_pauseRequested", assets.PauseRequested);
            SerializedWiring.Set(manager, "_waveChanged", assets.WaveChanged);
            SerializedWiring.Set(manager, "_playerHealthChanged", assets.PlayerHealthChanged);
            SerializedWiring.Set(manager, "_phaseChanged", assets.PhaseChanged);

            WaveSpawner waves = Find<WaveSpawner>();
            SerializedWiring.Set(waves, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(waves, "_waveCleared", assets.WaveCleared);

            GameObject player = Find<PlayerController>().gameObject;
            if (!player.TryGetComponent(out ScreenPositionPublisher position))
            {
                position = player.AddComponent<ScreenPositionPublisher>();
            }

            SerializedWiring.Set(position, "_positionChanged", assets.PlayerMoved);

            WireUpgrades(manager, assets);
            WireBoss(manager, waves, assets);
            WireSaves(assets);

            GameObject camera = Find<CameraFollow>().gameObject;
            if (!camera.TryGetComponent(out ArenaEdgePublisher publisher))
            {
                publisher = camera.AddComponent<ArenaEdgePublisher>();
            }

            SerializedWiring.Set(publisher, "_leftEdgeChanged", assets.ArenaLeftEdgeChanged);
            SerializedWiring.Set(Find<TouchInputRouter>(), "_arenaLeftEdgeChanged", assets.ArenaLeftEdgeChanged);

            // On the EventSystem, because it is always active and the canvas is rebuilt.
            GameObject eventSystem = Find<EventSystem>().gameObject;
            if (!eventSystem.TryGetComponent(out MousePressRouter mouse))
            {
                mouse = eventSystem.AddComponent<MousePressRouter>();
            }

            SerializedWiring.Set(mouse, "_mouseBlockedChanged", assets.MouseBlockedChanged);
            SerializedWiring.Set(Find<PlayerInputReader>(), "_mouseBlockedChanged", assets.MouseBlockedChanged);

            ScorePopupSpawner spawner = Object.FindAnyObjectByType<ScorePopupSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                spawner = new GameObject(PopupsName, typeof(ScorePopupPool)).AddComponent<ScorePopupSpawner>();
            }

            var pool = spawner.GetComponent<ScorePopupPool>();
            SerializedWiring.Set(pool, "_prefab", assets.ScorePopupPrefab);
            SerializedWiring.Set(spawner, "_pool", pool);
            SerializedWiring.Set(spawner, "_enemyKilled", assets.EnemyKilled);
        }

        private static void WireSaves(UiAssets assets)
        {
            var saves = Object.FindAnyObjectByType<GameSaves>(FindObjectsInactive.Include);
            if (saves == null)
            {
                saves = new GameObject(SavesName).AddComponent<GameSaves>();
            }

            SerializedWiring.Set(saves, "_runEnded", assets.RunEnded);
            SerializedWiring.Set(saves, "_audioSettingsChanged", assets.AudioSettingsChanged);
            SerializedWiring.Set(saves, "_audioSettingsLoaded", assets.AudioSettingsLoaded);
            SerializedWiring.Set(saves, "_musicVolumeChanged", assets.MusicVolumeChanged);
            SerializedWiring.Set(saves, "_sfxVolumeChanged", assets.SfxVolumeChanged);
            SerializedWiring.Set(saves, "_recordsChanged", assets.RecordsChanged);

            // Without audio in the scene there is nothing to click; Set Up Audio connects these too.
            var audio = Object.FindAnyObjectByType<GameAudioEvents>(FindObjectsInactive.Include);
            if (audio != null)
            {
                AudioChannelAssets.WireClicks(audio, assets.SettingsOpenRequested, assets.SettingsCloseRequested,
                    assets.UiClicked);
            }
        }

        private static void WireBoss(GameManager manager, WaveSpawner waves, UiAssets assets)
        {
            var player = Find<PlayerController>();
            SerializedWiring.Set(manager, "_bossDefeated", assets.BossDefeated);
            SerializedWiring.Set(waves, "_summonRequested", assets.SummonRequested);
            SerializedWiring.Set(player, "_bossDefeated", assets.BossDefeated);

            // Next to the normal explosions, and with the same effect pool.
            ImpactEffects effects = Find<ImpactEffects>();
            if (!effects.TryGetComponent(out BossDeathSequence death))
            {
                death = effects.gameObject.AddComponent<BossDeathSequence>();
            }

            Transform wreck = effects.transform.Find(WreckName);
            if (wreck == null)
            {
                wreck = new GameObject(WreckName, typeof(SpriteRenderer)).transform;
                wreck.SetParent(effects.transform, false);
            }

            // The material every character uses, so the copy is lit like the boss.
            var renderer = wreck.GetComponent<SpriteRenderer>();
            renderer.sharedMaterial = player.GetComponentInChildren<SpriteRenderer>(true).sharedMaterial;
            renderer.sortingOrder = SpriteOrder.Boss;
            renderer.enabled = false;

            SerializedWiring.Set(death, "_bossDefeated", assets.BossDefeated);
            SerializedWiring.Set(death, "_pool", SerializedWiring.Get<SpriteEffectPool>(effects, "_pool"));
            SerializedWiring.Set(death, "_explosion", assets.Explosion);
            SerializedWiring.Set(death, "_shake", Find<CameraShake>());
            SerializedWiring.Set(death, "_wreck", renderer);
        }

        private static void WireUpgrades(GameManager manager, UiAssets assets)
        {
            SerializedWiring.Set(manager, "_upgradeOffered", assets.UpgradeOffered);
            SerializedWiring.Set(manager, "_upgradePicked", assets.UpgradePicked);

            var player = Find<PlayerController>();
            SerializedWiring.Set(player, "_enemyKilled", assets.EnemyKilled);

            if (!manager.TryGetComponent(out UpgradeManager upgrades))
            {
                upgrades = manager.gameObject.AddComponent<UpgradeManager>();
            }

            SerializedWiring.Set(upgrades, "_upgradeSet", assets.UpgradeSet);
            SerializedWiring.Set(upgrades, "_player", player);
            SerializedWiring.Set(upgrades, "_waveCleared", assets.WaveCleared);
            SerializedWiring.Set(upgrades, "_upgradeChosen", assets.UpgradeChosen);
            SerializedWiring.Set(upgrades, "_upgradeOffered", assets.UpgradeOffered);
            SerializedWiring.Set(upgrades, "_upgradePicked", assets.UpgradePicked);
        }

        /// <summary>Finds the one object of a type in the open scene, or throws.</summary>
        public static T Find<T>() where T : Component
        {
            T found = Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
            if (found == null)
            {
                throw new System.InvalidOperationException($"The open scene has no {typeof(T).Name}.");
            }

            return found;
        }
    }
}
