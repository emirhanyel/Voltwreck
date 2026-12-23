using System;
using Game.Editor.Ui;
using Game.Gameplay.Arena;
using Game.Gameplay.Cameras;
using Game.Gameplay.Combat;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Art
{
    /// <summary>Puts the Volt Lab look into the open scene: arena, walls, player and effects. Safe to repeat.</summary>
    internal static class VoltLabScene
    {
        /// <summary>Where the player's and the Gunner's barrels end.</summary>
        public static readonly Vector3 GunTip = new Vector3(0.86f, 0f, 0f);

        public const string ObstacleName = "Wall_Thin";
        private const string ThemeName = "ArenaTheme";
        private const float MuzzleFlashScale = 0.8f;

        // Enough for the boss's death: 5 explosions and the kills of its last summons, each with up to 8 shards.
        private const int EffectPrewarm = 64;

        /// <summary>Collider sizes, written out: with Auto Tiling they came from the sprites that are now hidden.</summary>
        internal static readonly (string Name, Vector2 Size)[] Walls =
        {
            ("Wall_Top", new Vector2(20f, 1f)),
            ("Wall_Bottom", new Vector2(20f, 1f)),
            ("Wall_Left", new Vector2(1f, 12f)),
            ("Wall_Right", new Vector2(1f, 12f)),
            (ObstacleName, new Vector2(0.4f, 4f)), // as wide as its picture
        };

        public static void Apply(VoltLabAssets assets)
        {
            SetUpArena(assets);
            SetUpPlayer(assets);
            SetUpEffects(assets);
        }

        private static void SetUpArena(VoltLabAssets assets)
        {
            foreach ((string name, Vector2 size) in Walls)
            {
                GameObject wall = FindObject(name);
                var box = wall.GetComponent<BoxCollider2D>();
                box.autoTiling = false; // first, or the size is taken from the sprite again
                box.size = size;
                if (name != ObstacleName)
                {
                    // Drawn by the arena picture. Without the sprite, the old wall art is not in the build either.
                    var renderer = wall.GetComponent<SpriteRenderer>();
                    renderer.enabled = false;
                    renderer.sprite = null;
                }
            }

            var floor = FindObject("Floor").GetComponent<SpriteRenderer>();
            var obstacle = FindObject(ObstacleName).GetComponent<SpriteRenderer>();
            ArenaThemeView view = Object.FindAnyObjectByType<ArenaThemeView>(FindObjectsInactive.Include);
            if (view == null)
            {
                view = new GameObject(ThemeName).AddComponent<ArenaThemeView>();
                RobotVisuals.SetSprite(floor, assets.Theme.Arena, SpriteOrder.Floor);
                RobotVisuals.SetSprite(obstacle, assets.Theme.Obstacle, SpriteOrder.Obstacle);
            }

            SerializedWiring.Set(view, "_floor", floor);
            SerializedWiring.Set(view, "_obstacle", obstacle);
            SerializedWiring.Set(view, "_camera", UiSceneWiring.Find<CameraFollow>().GetComponent<Camera>());

            // Keeps another theme chosen in the Inspector.
            var theme = SerializedWiring.Get<ArenaThemeSO>(view, "_theme");
            view.Apply(theme != null ? theme : assets.Theme);
        }

        private static void SetUpPlayer(VoltLabAssets assets)
        {
            GameObject player = UiSceneWiring.Find<PlayerController>().gameObject;
            var weapon = player.GetComponentInChildren<Weapon>(true);
            Transform pivot = weapon.transform;
            Material material = player.GetComponentInChildren<SpriteRenderer>(true).sharedMaterial;
            bool isNew = pivot.Find("Turret") == null;

            SpriteRenderer hull = RobotVisuals.GetOrAddSprite(player.transform, "Hull", assets.PlayerHull, material,
                SpriteOrder.PlayerHull);
            SpriteRenderer turret = RobotVisuals.GetOrAddSprite(pivot, "Turret", assets.PlayerTurret, material,
                SpriteOrder.PlayerTurret);
            RobotVisuals.GetOrAddSprite(player.transform, "Ring", assets.PlayerRing, material, SpriteOrder.ShadowAndRing);
            RobotVisuals.AddShadow(player.transform, assets.Shadow, material, RobotVisuals.ShadowScale);

            Transform muzzle = pivot.Find(RobotVisuals.MuzzleName);
            if (isNew)
            {
                muzzle.localPosition = GunTip;
            }

            var flash = muzzle.GetComponentInChildren<MuzzleFlash>(true);
            if (RobotVisuals.SetSprite(flash.GetComponent<SpriteRenderer>(), assets.MuzzleFlash, SpriteOrder.MuzzleFlash))
            {
                flash.transform.localScale = new Vector3(MuzzleFlashScale, MuzzleFlashScale, 1f);
            }

            var turner = RobotVisuals.GetOrAdd<PlayerHull>(player);
            SerializedWiring.Set(turner, "_hull", hull.transform);
            SerializedWiring.Set(player.GetComponent<PlayerController>(), "_hull", turner);
            SerializedWiring.Set(weapon, "_wallMask", LayerMask.GetMask("Wall"));
            SerializedWiring.Set(player.GetComponent<HitFlash>(), "_renderers", new Object[] { hull, turret });

            // The old look.
            Remove(pivot.Find("Body"));
            Remove(pivot.Find("Barrel"));
            if (player.TryGetComponent(out SpriteRenderer capsule))
            {
                Object.DestroyImmediate(capsule);
            }
        }

        private static void SetUpEffects(VoltLabAssets assets)
        {
            ImpactEffects effects = UiSceneWiring.Find<ImpactEffects>();
            SerializedWiring.Set(effects, "_shards", assets.Shards);

            // Made by Rebuild UI, so it can be missing in a fresh scene.
            if (effects.TryGetComponent(out BossDeathSequence death))
            {
                SerializedWiring.Set(death, "_shards", assets.Shards);
                SerializedWiring.Get<SpriteRenderer>(death, "_wreck").sortingOrder = SpriteOrder.Boss;
            }

            var pool = SerializedWiring.Get<SpriteEffectPool>(effects, "_pool");
            using (var serialized = new SerializedObject(pool))
            {
                SerializedProperty prewarm = serialized.FindProperty("_prewarmCount");
                prewarm.intValue = Mathf.Max(prewarm.intValue, EffectPrewarm);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static GameObject FindObject(string name)
        {
            GameObject found = GameObject.Find(name);
            if (found == null)
            {
                throw new InvalidOperationException($"The open scene has no active object '{name}'.");
            }

            return found;
        }

        private static void Remove(Transform old)
        {
            if (old != null)
            {
                Object.DestroyImmediate(old.gameObject);
            }
        }
    }
}
