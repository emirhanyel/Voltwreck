using System.Collections.Generic;
using Game.Core.Events;
using Game.Editor.Art;
using Game.Editor.Upgrades;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.UI.Popups;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Loads the assets of the UI and creates the ones this tool owns: panel sprites, new channels,
    /// upgrades, the title's outline material and the score popup prefab. Existing channels and upgrades are never
    /// replaced; an upgrade without an icon gets one.
    /// </summary>
    internal static class UiAssetLoader
    {
        private const string FontFolder = "Assets/_Project/Art/Fonts/";
        private const string DataFolder = "Assets/_Project/Data/";

        /// <summary>Channel asset names shared with the boss and audio setup menus.</summary>
        public const string BossHealthChannelName = "BossHealthChangedChannel";
        public const string BossDefeatedChannelName = "BossDefeatedChannel";
        public const string SummonChannelName = "EnemySummonChannel";
        public const string BossMovedChannelName = "BossMovedChannel";
        public const string BossTelegraphChannelName = "BossTelegraphChannel";
        public const string BossPhaseTwoChannelName = "BossPhaseTwoChannel";

        /// <summary>Channel asset names shared with the audio setup menu.</summary>
        public const string MusicVolumeChannelName = "MusicVolumeChannel";
        public const string SfxVolumeChannelName = "SfxVolumeChannel";
        public const string SettingsOpenChannelName = "SettingsOpenRequestedChannel";
        public const string SettingsCloseChannelName = "SettingsCloseRequestedChannel";
        public const string UiClickChannelName = "UiClickChannel";

        private const string PopupPrefabPath = "Assets/_Project/Prefabs/ScorePopup.prefab";

        private const string TitleFontName = "Orbitron-Black SDF";
        private const string HeadingFontName = "Orbitron-Bold SDF";
        private const string NumberFontName = "Rajdhani-Bold SDF";
        private const float TitleOutlineWidth = 0.3f; // of the font's padding; more would be cut off
        private const string BodyFontName = "Rajdhani-SemiBold SDF";

        /// <summary>Paths of the TextMeshPro font assets that don't exist yet. They are made by hand.</summary>
        public static List<string> FindMissingFonts()
        {
            var missing = new List<string>();
            foreach (string name in new[] { TitleFontName, HeadingFontName, NumberFontName, BodyFontName })
            {
                if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath(name)) == null)
                {
                    missing.Add(FontPath(name));
                }
            }

            return missing;
        }

        /// <summary>Loads everything, creating what is missing. Throws if an asset it doesn't own is missing.</summary>
        public static UiAssets Load()
        {
            VoltLabImporter.ImportAll(); // or the pictures would keep Unity's default settings
            var assets = new UiAssets
            {
                TitleFont = Require<TMP_FontAsset>(FontPath(TitleFontName)),
                HeadingFont = Require<TMP_FontAsset>(FontPath(HeadingFontName)),
                NumberFont = Require<TMP_FontAsset>(FontPath(NumberFontName)),
                BodyFont = Require<TMP_FontAsset>(FontPath(BodyFontName)),

                MenuHero = Require<Sprite>(VoltLabImporter.Folder + "UI/menu_hero.png"),
                Shard = Require<Sprite>(VoltLabImporter.Folder + "Effects/fx_shard.png"),

                RestartRequested = RequireChannel<VoidEventChannelSO>("RestartRequestedChannel"),
                PauseRequested = RequireChannel<VoidEventChannelSO>("PauseRequestedChannel"),
                ResumeRequested = RequireChannel<VoidEventChannelSO>("ResumeRequestedChannel"),
                PauseChanged = RequireChannel<PauseChangedEventChannelSO>("PauseChangedChannel"),
                RunEnded = RequireChannel<RunEndedEventChannelSO>("RunEndedChannel"),
                ScoreChanged = RequireChannel<IntEventChannelSO>("ScoreChangedChannel"),
                KillsChanged = RequireChannel<IntEventChannelSO>("KillsChangedChannel"),
                WaveChanged = RequireChannel<WaveChangedEventChannelSO>("WaveChangedChannel"),
                PlayerHealthChanged = RequireChannel<HealthChangedEventChannelSO>("PlayerHealthChangedChannel"),
                EnemyKilled = RequireChannel<EnemyKilledEventChannelSO>("EnemyKilledChannel"),
            };

            assets.PhaseChanged = GetOrCreateChannel<GamePhaseChangedEventChannelSO>("GamePhaseChangedChannel");
            assets.PlayRequested = GetOrCreateChannel<VoidEventChannelSO>("PlayRequestedChannel");
            assets.MenuRequested = GetOrCreateChannel<VoidEventChannelSO>("MenuRequestedChannel");
            assets.ArenaLeftEdgeChanged = GetOrCreateChannel<FloatEventChannelSO>("ArenaLeftEdgeChannel");
            assets.MouseBlockedChanged = GetOrCreateChannel<BoolEventChannelSO>("MouseBlockedChannel");
            assets.WaveCleared = GetOrCreateChannel<VoidEventChannelSO>("WaveClearedChannel");
            assets.UpgradeOffered = GetOrCreateChannel<UpgradeOfferedEventChannelSO>("UpgradeOfferedChannel");
            assets.UpgradeChosen = GetOrCreateChannel<IntEventChannelSO>("UpgradeChosenChannel");
            assets.UpgradePicked = GetOrCreateChannel<UpgradePickedEventChannelSO>("UpgradePickedChannel");
            assets.BossHealthChanged = GetOrCreateChannel<HealthChangedEventChannelSO>(BossHealthChannelName);
            assets.BossDefeated = GetOrCreateChannel<BossDefeatedEventChannelSO>(BossDefeatedChannelName);
            assets.SummonRequested = GetOrCreateChannel<EnemySummonEventChannelSO>(SummonChannelName);
            assets.Explosion = Require<SpriteEffectDefinitionSO>(DataFolder + "Effect_Explosion.asset");
            assets.PlayerMoved = GetOrCreateChannel<ScreenPositionEventChannelSO>("PlayerMovedChannel");
            assets.BossMoved = GetOrCreateChannel<ScreenPositionEventChannelSO>(BossMovedChannelName);
            assets.SettingsOpenRequested = GetOrCreateChannel<VoidEventChannelSO>(SettingsOpenChannelName);
            assets.SettingsCloseRequested = GetOrCreateChannel<VoidEventChannelSO>(SettingsCloseChannelName);
            assets.UiClicked = GetOrCreateChannel<VoidEventChannelSO>(UiClickChannelName);
            assets.MusicVolumeChanged = GetOrCreateChannel<FloatEventChannelSO>(MusicVolumeChannelName);
            assets.SfxVolumeChanged = GetOrCreateChannel<FloatEventChannelSO>(SfxVolumeChannelName);
            assets.AudioSettingsLoaded = GetOrCreateChannel<AudioSettingsEventChannelSO>("AudioSettingsLoadedChannel");
            assets.AudioSettingsChanged = GetOrCreateChannel<AudioSettingsEventChannelSO>("AudioSettingsChangedChannel");
            assets.RecordsChanged = GetOrCreateChannel<RunRecordsEventChannelSO>("RecordsChangedChannel");
            assets.UpgradeSet = UpgradeAssetFactory.GetOrCreateSet();
            UpgradeAssetFactory.AssignMissingIcons(assets.UpgradeSet.CreateList(), UpgradeAssetFactory.LoadIcon);
            assets.TitleOutline = SaveTitleOutline(assets.TitleFont);

            UiSpriteFactory.CreateAll(assets);
            assets.ScorePopupPrefab = SavePopupPrefab(assets.NumberFont);
            return assets;
        }

        // A material preset: the font's own material with an outline. Always rewritten, so it follows the font; the
        // file stays the same one, so references to it survive.
        private static Material SaveTitleOutline(TMP_FontAsset font)
        {
            string path = FontFolder + TitleFontName + " Outline.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(font.material);
                AssetDatabase.CreateAsset(material, path);
            }

            ShaderUtilities.GetShaderPropertyIDs(); // the ids below are empty until TextMesh Pro has looked them up
            material.shader = font.material.shader;
            material.CopyPropertiesFromMaterial(font.material);
            material.EnableKeyword(ShaderUtilities.Keyword_Outline);
            material.SetColor(ShaderUtilities.ID_OutlineColor, UiTheme.Dark);

            // The outline grows equally to both sides of the edge; moving the edge out keeps the letters' own width.
            material.SetFloat(ShaderUtilities.ID_OutlineWidth, TitleOutlineWidth);
            material.SetFloat(ShaderUtilities.ID_FaceDilate, TitleOutlineWidth);
            EditorUtility.SetDirty(material);
            return material;
        }

        // Saving over an existing prefab keeps its GUID, so references to it survive.
        private static ScorePopup SavePopupPrefab(TMP_FontAsset font)
        {
            GameObject source = UiBuilder.CreateScorePopup(font);
            try
            {
                return PrefabUtility.SaveAsPrefabAsset(source, PopupPrefabPath).GetComponent<ScorePopup>();
            }
            finally
            {
                Object.DestroyImmediate(source);
            }
        }

        private static string FontPath(string name)
        {
            return FontFolder + name + ".asset";
        }

        private static T RequireChannel<T>(string name) where T : ScriptableObject
        {
            return Require<T>(DataFolder + name + ".asset");
        }

        /// <summary>Loads a channel from the data folder, creating it if it doesn't exist yet.</summary>
        public static T GetOrCreateChannel<T>(string name) where T : ScriptableObject
        {
            string path = DataFolder + name + ".asset";
            T channel = AssetDatabase.LoadAssetAtPath<T>(path);
            if (channel == null)
            {
                channel = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(channel, path);
            }

            return channel;
        }

        /// <summary>Loads an asset, or throws if it is missing.</summary>
        public static T Require<T>(string path) where T : Object
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                throw new System.InvalidOperationException($"Missing {typeof(T).Name} at '{path}'.");
            }

            return asset;
        }
    }
}
