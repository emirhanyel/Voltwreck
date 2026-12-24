using Game.Bootstrap.Audio;
using Game.Core.Events;
using Game.Editor.Ui;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Weapons;

namespace Game.Editor.Audio
{
    /// <summary>The channels that make sounds. Loaded by <see cref="AudioSetupMenu"/>, or made by a test.</summary>
    internal sealed class AudioChannelAssets
    {
        private const string DataFolder = "Assets/_Project/Data/";

        // New with the audio system
        public VoidEventChannelSO PlayerFired { get; set; }
        public VoidEventChannelSO DashWindUp { get; set; }
        public VoidEventChannelSO BossTelegraph { get; set; }
        public VoidEventChannelSO BossPhaseTwo { get; set; }
        public FloatEventChannelSO MusicVolumeChanged { get; set; }
        public FloatEventChannelSO SfxVolumeChanged { get; set; }

        // Clicks of the settings screen
        public VoidEventChannelSO SettingsOpenRequested { get; set; }
        public VoidEventChannelSO SettingsCloseRequested { get; set; }
        public VoidEventChannelSO UiClicked { get; set; }

        public ProjectileLaunchEventChannelSO EnemyLaunch { get; set; }
        public ProjectileHitEventChannelSO ProjectileHit { get; set; }
        public EnemyKilledEventChannelSO EnemyKilled { get; set; }
        public HealthChangedEventChannelSO PlayerHealthChanged { get; set; }
        public BossDefeatedEventChannelSO BossDefeated { get; set; }
        public WaveChangedEventChannelSO WaveChanged { get; set; }
        public UpgradePickedEventChannelSO UpgradePicked { get; set; }
        public RunEndedEventChannelSO RunEnded { get; set; }
        public GamePhaseChangedEventChannelSO PhaseChanged { get; set; }
        public VoidEventChannelSO PlayRequested { get; set; }
        public VoidEventChannelSO RestartRequested { get; set; }
        public VoidEventChannelSO MenuRequested { get; set; }
        public VoidEventChannelSO ResumeRequested { get; set; }
        public PauseChangedEventChannelSO PauseChanged { get; set; }

        /// <summary>Loads the channels and creates the new ones if they don't exist yet.</summary>
        public static AudioChannelAssets Load()
        {
            return new AudioChannelAssets
            {
                PlayerFired = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>("PlayerFiredChannel"),
                DashWindUp = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>("DashWindUpChannel"),
                BossTelegraph = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.BossTelegraphChannelName),
                BossPhaseTwo = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.BossPhaseTwoChannelName),
                MusicVolumeChanged = UiAssetLoader.GetOrCreateChannel<FloatEventChannelSO>(UiAssetLoader.MusicVolumeChannelName),
                SfxVolumeChanged = UiAssetLoader.GetOrCreateChannel<FloatEventChannelSO>(UiAssetLoader.SfxVolumeChannelName),
                SettingsOpenRequested =
                    UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.SettingsOpenChannelName),
                SettingsCloseRequested =
                    UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.SettingsCloseChannelName),
                UiClicked = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.UiClickChannelName),

                EnemyLaunch = Require<ProjectileLaunchEventChannelSO>("EnemyProjectileLaunchChannel"),
                ProjectileHit = Require<ProjectileHitEventChannelSO>("ProjectileHitChannel"),
                EnemyKilled = Require<EnemyKilledEventChannelSO>("EnemyKilledChannel"),
                PlayerHealthChanged = Require<HealthChangedEventChannelSO>("PlayerHealthChangedChannel"),
                BossDefeated = Require<BossDefeatedEventChannelSO>(UiAssetLoader.BossDefeatedChannelName),
                WaveChanged = Require<WaveChangedEventChannelSO>("WaveChangedChannel"),
                UpgradePicked = Require<UpgradePickedEventChannelSO>("UpgradePickedChannel"),
                RunEnded = Require<RunEndedEventChannelSO>("RunEndedChannel"),
                PhaseChanged = Require<GamePhaseChangedEventChannelSO>("GamePhaseChangedChannel"),
                PlayRequested = Require<VoidEventChannelSO>("PlayRequestedChannel"),
                RestartRequested = Require<VoidEventChannelSO>("RestartRequestedChannel"),
                MenuRequested = Require<VoidEventChannelSO>("MenuRequestedChannel"),
                ResumeRequested = Require<VoidEventChannelSO>("ResumeRequestedChannel"),
                PauseChanged = Require<PauseChangedEventChannelSO>("PauseChangedChannel"),
            };
        }

        /// <summary>Connects the listener to every channel.</summary>
        public void Wire(GameAudioEvents events)
        {
            SerializedWiring.Set(events, "_playerFired", PlayerFired);
            SerializedWiring.Set(events, "_enemyLaunch", EnemyLaunch);
            SerializedWiring.Set(events, "_projectileHit", ProjectileHit);
            SerializedWiring.Set(events, "_enemyKilled", EnemyKilled);
            SerializedWiring.Set(events, "_playerHealthChanged", PlayerHealthChanged);
            SerializedWiring.Set(events, "_dashWindUp", DashWindUp);
            SerializedWiring.Set(events, "_bossTelegraph", BossTelegraph);
            SerializedWiring.Set(events, "_bossPhaseTwo", BossPhaseTwo);
            SerializedWiring.Set(events, "_bossDefeated", BossDefeated);
            SerializedWiring.Set(events, "_waveChanged", WaveChanged);
            SerializedWiring.Set(events, "_upgradePicked", UpgradePicked);
            SerializedWiring.Set(events, "_runEnded", RunEnded);
            SerializedWiring.Set(events, "_phaseChanged", PhaseChanged);
            SerializedWiring.Set(events, "_playRequested", PlayRequested);
            SerializedWiring.Set(events, "_restartRequested", RestartRequested);
            SerializedWiring.Set(events, "_menuRequested", MenuRequested);
            SerializedWiring.Set(events, "_resumeRequested", ResumeRequested);
            SerializedWiring.Set(events, "_pauseChanged", PauseChanged);
            SerializedWiring.Set(events, "_musicVolumeChanged", MusicVolumeChanged);
            SerializedWiring.Set(events, "_sfxVolumeChanged", SfxVolumeChanged);
            WireClicks(events, SettingsOpenRequested, SettingsCloseRequested, UiClicked);
        }

        /// <summary>Connects the clicks of the settings screen. Rebuild UI does this too, as it creates the screen.</summary>
        public static void WireClicks(GameAudioEvents events, params VoidEventChannelSO[] channels)
        {
            SerializedWiring.Set(events, "_uiClicks", channels);
        }

        private static T Require<T>(string name) where T : UnityEngine.ScriptableObject
        {
            return UiAssetLoader.Require<T>(DataFolder + name + ".asset");
        }
    }
}
