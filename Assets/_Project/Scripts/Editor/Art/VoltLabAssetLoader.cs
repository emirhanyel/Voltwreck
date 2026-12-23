using Game.Editor.Enemies;
using Game.Editor.Ui;
using Game.Gameplay.Arena;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Art
{
    /// <summary>Loads the Volt Lab art and creates or updates its data assets: theme, effects, shards, overlay material.</summary>
    internal static class VoltLabAssetLoader
    {
        private const string DataFolder = "Assets/_Project/Data/";
        private const string Characters = VoltLabImporter.Folder + "Characters/";
        private const string Effects = VoltLabImporter.Folder + "Effects/";
        private const string Environment = VoltLabImporter.Folder + "Environment/";

        /// <summary>Loads everything. Import the art first.</summary>
        public static VoltLabAssets Load()
        {
            return new VoltLabAssets
            {
                PlayerHull = LoadSprite(Characters + "player_hull.png"),
                PlayerTurret = LoadSprite(Characters + "player_turret.png"),
                PlayerRing = LoadSprite(Characters + "player_ring.png"),
                ChaserBody = LoadSprite(Characters + "chaser_body.png"),
                ChaserBlade = LoadSprite(Characters + "chaser_blade.png"),
                Gunner = LoadSprite(Characters + "gunner.png"),
                Charger = LoadSprite(Characters + "charger.png"),
                Boss = LoadBoss(),
                Shadow = LoadShadow(),
                PlayerBullet = LoadSprite(Effects + "bullet_player.png"),
                EnemyBullet = LoadSprite(Effects + "bullet_enemy.png"),
                MuzzleFlash = LoadSprite(Effects + "fx_muzzle.png"),
                TelegraphOverlay = GetOrCreateOverlayMaterial(),
                Shards = GetOrCreateShards(),
                Theme = GetOrCreateTheme(),
            };
        }

        public static Sprite LoadBoss()
        {
            return LoadSprite(Characters + "boss.png");
        }

        public static Sprite LoadShadow()
        {
            return LoadSprite(Characters + "shadow.png");
        }

        /// <summary>The one material of every attack warning. It takes its color from the SpriteRenderer.</summary>
        public static Material GetOrCreateOverlayMaterial()
        {
            const string Path = DataFolder + "M_TelegraphOverlay.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(Path);
            if (material == null)
            {
                material = new Material(UiAssetLoader.Require<Shader>("Assets/_Project/Art/Shaders/SpriteFlash.shader"));
                material.SetFloat("_UseVertexColor", 1f);
                AssetDatabase.CreateAsset(material, Path);
            }

            return material;
        }

        /// <summary>Puts the new sprites on the existing effects and gives each enemy type its shard color.</summary>
        public static void UpdateData()
        {
            SetEffect("Effect_Explosion", "fx_boom", 0.35f, 1f, SpriteOrder.Explosion);
            SetEffect("Effect_HitSpark", "fx_hit", 0.25f, 0.6f, SpriteOrder.HitSpark);
            SetEffect("Effect_Scorch", "fx_scorch", 1.3f, 1.3f, null);

            // The main color of each sprite.
            SetShardColor("EnemyDefinition_Chaser", new Color32(0xFF, 0x4D, 0x62, 0xFF));
            SetShardColor("EnemyDefinition_Gunner", new Color32(0x35, 0xA7, 0xF2, 0xFF));
            SetShardColor("EnemyDefinition_Charger", new Color32(0xC0, 0x6B, 0xFF, 0xFF));
            SetShardColor("BossConfig", BossAssetFactory.ShardColor);
        }

        /// <summary>Gives an effect its new look, once: an effect that already has the sprite keeps its values.</summary>
        internal static void SetEffect(SpriteEffectDefinitionSO effect, Sprite sprite, float startScale, float endScale,
            int? order)
        {
            if (effect.Sprite == sprite)
            {
                return;
            }

            SerializedWiring.Set(effect, "_sprite", sprite);
            SerializedWiring.Set(effect, "_color", Color.white);
            SerializedWiring.Set(effect, "_startScale", startScale);
            SerializedWiring.Set(effect, "_endScale", endScale);
            if (order.HasValue)
            {
                SerializedWiring.Set(effect, "_sortingOrder", order.Value);
            }

            EditorUtility.SetDirty(effect);
        }

        private static void SetEffect(string asset, string sprite, float startScale, float endScale, int? order)
        {
            SetEffect(UiAssetLoader.Require<SpriteEffectDefinitionSO>(DataFolder + asset + ".asset"),
                LoadSprite(Effects + sprite + ".png"), startScale, endScale, order);
        }

        // White is the default of the field, so it means "not chosen yet".
        private static void SetShardColor(string asset, Color color)
        {
            var definition = UiAssetLoader.Require<EnemyDefinitionSO>(DataFolder + asset + ".asset");
            if (definition.ShardColor == Color.white)
            {
                SerializedWiring.Set(definition, "_shardColor", color);
                EditorUtility.SetDirty(definition);
            }
        }

        private static ShardBurstSO GetOrCreateShards()
        {
            const string EffectPath = DataFolder + "Effect_Shard.asset";
            var shard = AssetDatabase.LoadAssetAtPath<SpriteEffectDefinitionSO>(EffectPath);
            if (shard == null)
            {
                shard = ScriptableObject.CreateInstance<SpriteEffectDefinitionSO>();
                SetEffect(shard, LoadSprite(Effects + "fx_shard.png"), 2.4f, 1.12f, SpriteOrder.Explosion);
                SerializedWiring.Set(shard, "_holdDuration", 0.15f);
                SerializedWiring.Set(shard, "_fadeDuration", 0.25f);
                AssetDatabase.CreateAsset(shard, EffectPath);
            }

            const string BurstPath = DataFolder + "ShardBurst.asset";
            var burst = AssetDatabase.LoadAssetAtPath<ShardBurstSO>(BurstPath);
            if (burst == null)
            {
                burst = ScriptableObject.CreateInstance<ShardBurstSO>();
                AssetDatabase.CreateAsset(burst, BurstPath);
            }

            if (burst.Shard == null)
            {
                SerializedWiring.Set(burst, "_shard", shard);
                EditorUtility.SetDirty(burst);
            }

            return burst;
        }

        private static ArenaThemeSO GetOrCreateTheme()
        {
            const string Path = DataFolder + "ArenaTheme_VoltLab.asset";
            var theme = AssetDatabase.LoadAssetAtPath<ArenaThemeSO>(Path);
            if (theme == null)
            {
                theme = ScriptableObject.CreateInstance<ArenaThemeSO>();
                SerializedWiring.Set(theme, "_backgroundColor", new Color32(0x1C, 0x1D, 0x40, 0xFF));
                AssetDatabase.CreateAsset(theme, Path);
            }

            SerializedWiring.Set(theme, "_arena", LoadSprite(Environment + "arena_volt_lab.png"));
            SerializedWiring.Set(theme, "_obstacle", LoadSprite(Environment + "obstacle_volt_lab.png"));
            EditorUtility.SetDirty(theme);
            return theme;
        }

        private static Sprite LoadSprite(string path)
        {
            return UiAssetLoader.Require<Sprite>(path);
        }
    }
}
