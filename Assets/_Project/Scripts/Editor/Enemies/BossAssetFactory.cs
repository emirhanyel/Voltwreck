using Game.Core.Events;
using Game.Editor.Art;
using Game.Editor.Ui;
using Game.Gameplay.Cameras;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Weapons;
using UnityEngine;

namespace Game.Editor.Enemies
{
    /// <summary>What the boss prefab refers to. Filled by <see cref="BossSetupMenu"/>, or by a test.</summary>
    internal sealed class BossPrefabAssets
    {
        public BossConfigSO Config { get; set; }
        public NavigationConfigSO Navigation { get; set; }
        public Sprite Sprite { get; set; }
        public Sprite Shadow { get; set; }
        public Material TelegraphOverlay { get; set; }
        public Material SpriteMaterial { get; set; }
        public Material FlashMaterial { get; set; }
        public EnemyKilledEventChannelSO Killed { get; set; }
        public ProjectileLaunchEventChannelSO Launch { get; set; }
        public HealthChangedEventChannelSO HealthChanged { get; set; }
        public BossDefeatedEventChannelSO Defeated { get; set; }
        public ScreenPositionEventChannelSO Moved { get; set; }
        public EnemySummonEventChannelSO Summon { get; set; }
        public VoidEventChannelSO Telegraph { get; set; }
        public VoidEventChannelSO PhaseTwo { get; set; }
    }

    /// <summary>Builds the boss's config and GameObject, in memory only. <see cref="BossSetupMenu"/> saves them.</summary>
    internal static class BossAssetFactory
    {
        private const float ShadowScale = 3f;

        /// <summary>The main color of its sprite.</summary>
        public static readonly Color ShardColor = new Color32(0xFF, 0x8F, 0x2E, 0xFF);

        // Between the tips of its two barrels.
        private static readonly Vector3 GunTips = new Vector3(1.44f, 0f, 0f);

        /// <summary>A config with the starting values. The ones not set here are the defaults in the class.</summary>
        public static BossConfigSO CreateConfig()
        {
            var config = ScriptableObject.CreateInstance<BossConfigSO>();

            // 150 damage per second with 4 average upgrades x 55% time on target x 51 seconds.
            SerializedWiring.Set(config, "_maxHealth", 4200f);
            SerializedWiring.Set(config, "_moveSpeed", 1.8f);
            SerializedWiring.Set(config, "_acceleration", 10f);
            SerializedWiring.Set(config, "_contactDamage", 15f);
            SerializedWiring.Set(config, "_contactDamageCooldown", 0.75f);
            SerializedWiring.Set(config, "_scoreValue", 500);
            SerializedWiring.Set(config, "_shardColor", ShardColor);
            return config;
        }

        /// <summary>A new boss object in the open scene, with its starting look and body, fully wired.</summary>
        public static GameObject CreateBoss(BossPrefabAssets assets)
        {
            var root = new GameObject("Boss") { layer = LayerMask.NameToLayer("Enemy") };
            var visual = new GameObject(RobotVisuals.VisualName, typeof(SpriteRenderer)) { layer = root.layer };
            visual.transform.SetParent(root.transform, false);

            var renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sharedMaterial = assets.SpriteMaterial;
            RobotVisuals.SetSprite(renderer, assets.Sprite, SpriteOrder.Boss);

            root.AddComponent<CircleCollider2D>().radius = 1f;
            var body = root.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.mass = 20f; // Chasers can't shove it around
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // for the dash
            body.sleepMode = RigidbodySleepMode2D.NeverSleep; // a sleeping body reports no contact damage

            // Short: at the player's fire rate a normal flash would hide the telegraph color most of the time.
            SerializedWiring.Set(root.AddComponent<HitFlash>(), "_duration", 0.03f);

            var cue = root.AddComponent<TelegraphCue>();
            SerializedWiring.Set(cue, "_telegraphColor", new Color(1f, 0.95f, 0.3f, 1f));
            SerializedWiring.Set(cue, "_peakScale", 1.2f);
            SerializedWiring.Set(root.AddComponent<EnemyFacing>(), "_turnSpeed", 300f);

            Wire(root, assets);
            return root;
        }

        /// <summary>Adds missing components and sets every reference. Keeps all numbers and the look. Safe to repeat.</summary>
        public static void Wire(GameObject root, BossPrefabAssets assets)
        {
            int wallMask = LayerMask.GetMask("Wall");
            SpriteRenderer renderer = RobotVisuals.FindVisual(root);

            var health = RobotVisuals.GetOrAdd<Health>(root);
            var contact = RobotVisuals.GetOrAdd<ContactDamage>(root);
            SerializedWiring.Set(contact, "_targetMask", LayerMask.GetMask("Player"));

            var flash = RobotVisuals.GetOrAdd<HitFlash>(root);
            SerializedWiring.Set(flash, "_health", health);
            SerializedWiring.Set(flash, "_flashMaterial", assets.FlashMaterial);

            var enemy = RobotVisuals.GetOrAdd<Enemy>(root);
            SerializedWiring.Set(enemy, "_health", health);
            SerializedWiring.Set(enemy, "_contactDamage", contact);
            SerializedWiring.Set(enemy, "_hitFlash", flash);
            SerializedWiring.Set(enemy, "_killedChannel", assets.Killed);

            SerializedWiring.Set(RobotVisuals.GetOrAdd<EnemyFacing>(root), "_visual", renderer.transform);

            var navigator = RobotVisuals.GetOrAdd<EnemyNavigator>(root);
            SerializedWiring.Set(navigator, "_config", assets.Navigation);
            SerializedWiring.Set(navigator, "_wallMask", wallMask);
            SerializedWiring.Set(navigator, "_enemyMask", LayerMask.GetMask("Enemy"));

            var summoner = RobotVisuals.GetOrAdd<BossSummoner>(root);
            SerializedWiring.Set(summoner, "_config", assets.Config);
            SerializedWiring.Set(summoner, "_summonRequested", assets.Summon);

            var publisher = RobotVisuals.GetOrAdd<BossHealthPublisher>(root);
            SerializedWiring.Set(publisher, "_health", health);
            SerializedWiring.Set(publisher, "_healthChanged", assets.HealthChanged);

            SerializedWiring.Set(RobotVisuals.GetOrAdd<ScreenPositionPublisher>(root), "_positionChanged", assets.Moved);

            var boss = RobotVisuals.GetOrAdd<BossController>(root);
            SerializedWiring.Set(boss, "_config", assets.Config);
            SerializedWiring.Set(boss, "_enemy", enemy);
            SerializedWiring.Set(boss, "_health", health);
            SerializedWiring.Set(boss, "_contactDamage", contact);
            SerializedWiring.Set(boss, "_hitFlash", flash);
            SerializedWiring.Set(boss, "_cue", RobotVisuals.GetOrAdd<TelegraphCue>(root));
            SerializedWiring.Set(boss, "_renderer", renderer);
            SerializedWiring.Set(boss, "_wallMask", wallMask);
            SerializedWiring.Set(boss, "_launchChannel", assets.Launch);
            SerializedWiring.Set(boss, "_defeated", assets.Defeated);
            SerializedWiring.Set(boss, "_telegraphStarted", assets.Telegraph);
            SerializedWiring.Set(boss, "_phaseTwoStarted", assets.PhaseTwo);

            WireVisuals(root, assets.Shadow, assets.TelegraphOverlay);
        }

        /// <summary>Adds the shadow, attack warning, pop-in and muzzle to a boss that has its components. Safe to repeat.</summary>
        public static void WireVisuals(GameObject root, Sprite shadow, Material telegraphOverlay)
        {
            SpriteRenderer visual = RobotVisuals.FindVisual(root);
            RobotVisuals.AddShadow(root.transform, shadow, visual.sharedMaterial, ShadowScale);
            SpriteRenderer overlay = RobotVisuals.AddTelegraph(root, visual,
                RobotVisuals.AddScaling(root, visual.transform), telegraphOverlay);
            SerializedWiring.Set(root.GetComponent<HitFlash>(), "_renderers", new Object[] { visual, overlay });
            SerializedWiring.Set(root.GetComponent<BossController>(), "_muzzle",
                RobotVisuals.GetOrAddChild(visual.transform, RobotVisuals.MuzzleName, GunTips));
        }
    }
}
