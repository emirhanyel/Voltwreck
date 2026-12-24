using Game.Core.Events;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Upgrades;
using Game.UI.Popups;
using TMPro;
using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>Everything the built UI refers to. Filled by <see cref="UiAssetLoader"/>, or by a test.</summary>
    public sealed class UiAssets
    {
        // Fonts
        public TMP_FontAsset TitleFont { get; set; }
        public TMP_FontAsset HeadingFont { get; set; }
        public TMP_FontAsset NumberFont { get; set; }
        public TMP_FontAsset BodyFont { get; set; }

        /// <summary>The title font with a dark outline.</summary>
        public Material TitleOutline { get; set; }

        // Sprites
        public Sprite PanelFill { get; set; }
        public Sprite PanelBorder { get; set; }
        public Sprite Segment { get; set; }
        public Sprite PipReached { get; set; }
        public Sprite PipPending { get; set; }
        public Sprite PlateFill { get; set; }
        public Sprite PlateBorder { get; set; }
        public Sprite PlateBorderThick { get; set; }
        public Sprite CircleFill { get; set; }
        public Sprite CircleRing { get; set; }
        public Sprite CellFill { get; set; }
        public Sprite MenuHero { get; set; }
        public Sprite Shard { get; set; }

        // Channels
        public GamePhaseChangedEventChannelSO PhaseChanged { get; set; }
        public VoidEventChannelSO PlayRequested { get; set; }
        public VoidEventChannelSO MenuRequested { get; set; }
        public VoidEventChannelSO RestartRequested { get; set; }
        public VoidEventChannelSO PauseRequested { get; set; }
        public VoidEventChannelSO ResumeRequested { get; set; }
        public PauseChangedEventChannelSO PauseChanged { get; set; }
        public RunEndedEventChannelSO RunEnded { get; set; }
        public IntEventChannelSO ScoreChanged { get; set; }
        public IntEventChannelSO KillsChanged { get; set; }
        public WaveChangedEventChannelSO WaveChanged { get; set; }
        public HealthChangedEventChannelSO PlayerHealthChanged { get; set; }
        public EnemyKilledEventChannelSO EnemyKilled { get; set; }
        public FloatEventChannelSO ArenaLeftEdgeChanged { get; set; }
        public ScreenPositionEventChannelSO PlayerMoved { get; set; }
        public ScreenPositionEventChannelSO BossMoved { get; set; }
        public BoolEventChannelSO MouseBlockedChanged { get; set; }

        public VoidEventChannelSO WaveCleared { get; set; }
        public UpgradeOfferedEventChannelSO UpgradeOffered { get; set; }
        public IntEventChannelSO UpgradeChosen { get; set; }
        public UpgradePickedEventChannelSO UpgradePicked { get; set; }

        public HealthChangedEventChannelSO BossHealthChanged { get; set; }
        public BossDefeatedEventChannelSO BossDefeated { get; set; }
        public EnemySummonEventChannelSO SummonRequested { get; set; }

        // Settings and records
        public VoidEventChannelSO SettingsOpenRequested { get; set; }
        public VoidEventChannelSO SettingsCloseRequested { get; set; }
        public VoidEventChannelSO UiClicked { get; set; }
        public FloatEventChannelSO MusicVolumeChanged { get; set; }
        public FloatEventChannelSO SfxVolumeChanged { get; set; }
        public AudioSettingsEventChannelSO AudioSettingsLoaded { get; set; }
        public AudioSettingsEventChannelSO AudioSettingsChanged { get; set; }
        public RunRecordsEventChannelSO RecordsChanged { get; set; }

        // Data
        public SpriteEffectDefinitionSO Explosion { get; set; }
        public UpgradeSetSO UpgradeSet { get; set; }

        // Prefabs
        public ScorePopup ScorePopupPrefab { get; set; }
    }
}
