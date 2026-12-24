using System.Collections.Generic;
using Game.Core.Events;
using Game.Editor.Art;
using Game.Editor.Ui;
using Game.Gameplay.Combat;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Waves;
using Game.Gameplay.Weapons;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Enemies
{
    /// <summary>
    /// Creates the boss's config, prefab and channels, makes wave 5 the boss wave, and adds the boss pool to the open
    /// scene. Safe to run again: existing numbers, sprite scale and tint are kept, only references are repaired. It
    /// doesn't save the scene.
    /// </summary>
    internal static class BossSetupMenu
    {
        private const string MenuPath = "Voltwreck/Enemies/Set Up Boss";
        private const string DataFolder = "Assets/_Project/Data/";
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const string ConfigPath = DataFolder + "BossConfig.asset";
        private const string PrefabPath = PrefabFolder + "Boss.prefab";
        private const string PoolName = "EnemyPool_Boss";

        [MenuItem(MenuPath)]
        private static void SetUp()
        {
            WaveSpawner spawner = Object.FindAnyObjectByType<WaveSpawner>(FindObjectsInactive.Include);
            if (spawner == null)
            {
                EditorUtility.DisplayDialog("Set Up Boss", "Open the Sandbox scene first.", "OK");
                return;
            }

            BossConfigSO config = GetOrCreateConfig();
            SetUpPrefab(LoadPrefabAssets(config));
            SerializedWiring.Set(config, "_prefab", UiAssetLoader.Require<GameObject>(PrefabPath).GetComponent<Enemy>());
            EditorUtility.SetDirty(config);

            var wave = UiAssetLoader.Require<WaveDefinitionSO>(DataFolder + "Wave_05.asset");
            MakeBossWave(wave, config);
            AddPool(spawner, config);
            EditorSceneManager.MarkSceneDirty(spawner.gameObject.scene);

            AssetDatabase.SaveAssets();
            Debug.Log($"Boss set up ({ConfigPath}). Now run Voltwreck > Rebuild UI, then save the scene.");
        }

        // Grayed out during Play mode, where scene changes would be lost.
        [MenuItem(MenuPath, true)]
        private static bool CanSetUp()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        /// <summary>Makes the wave one boss. A wave that already is the boss wave with this boss is left alone.</summary>
        internal static void MakeBossWave(WaveDefinitionSO wave, BossConfigSO config)
        {
            using (var serialized = new SerializedObject(wave))
            {
                SerializedProperty entries = serialized.FindProperty("_entries");
                bool hasBoss = false;
                for (int i = 0; i < entries.arraySize; i++)
                {
                    SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                    hasBoss |= entry.FindPropertyRelative("_enemy").objectReferenceValue == config
                        && entry.FindPropertyRelative("_count").intValue > 0;
                }

                if (!hasBoss)
                {
                    entries.arraySize = 1;
                    SerializedProperty entry = entries.GetArrayElementAtIndex(0);
                    entry.FindPropertyRelative("_enemy").objectReferenceValue = config;
                    entry.FindPropertyRelative("_count").intValue = 1;
                }

                serialized.FindProperty("_isBossWave").boolValue = true;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorUtility.SetDirty(wave);
        }

        /// <summary>Gives the scene a pool for the boss, once, and puts it on the spawner's list.</summary>
        internal static void AddPool(WaveSpawner spawner, BossConfigSO config)
        {
            EnemyPool pool = null;
            foreach (EnemyPool candidate in Object.FindObjectsByType<EnemyPool>(
                FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (candidate.Definition == config || candidate.name == PoolName)
                {
                    pool = candidate;
                }
            }

            if (pool == null)
            {
                pool = new GameObject(PoolName).AddComponent<EnemyPool>();
                SerializedWiring.Set(pool, "_defaultCapacity", 1);
                SerializedWiring.Set(pool, "_maxSize", 1);
                SerializedWiring.Set(pool, "_prewarmCount", 1);
            }

            SerializedWiring.Set(pool, "_definition", config);

            var pools = new List<Object>();
            using (var serialized = new SerializedObject(spawner))
            {
                SerializedProperty list = serialized.FindProperty("_pools");
                for (int i = 0; i < list.arraySize; i++)
                {
                    Object existing = list.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (existing != null)
                    {
                        pools.Add(existing);
                    }
                }
            }

            if (!pools.Contains(pool))
            {
                pools.Add(pool);
            }

            SerializedWiring.Set(spawner, "_pools", pools.ToArray());
        }

        private static BossConfigSO GetOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<BossConfigSO>(ConfigPath);
            if (config == null)
            {
                config = BossAssetFactory.CreateConfig();
                AssetDatabase.CreateAsset(config, ConfigPath);
            }

            // Like the Gunner's: the line-of-fire check must use the radius of the bullets.
            var bullet = UiAssetLoader.Require<GameObject>(PrefabFolder + "EnemyBullet.prefab").GetComponent<Projectile>();
            using (var serialized = new SerializedObject(bullet))
            {
                SerializedWiring.Set(config, "_lineOfFireRadius", serialized.FindProperty("_radius").floatValue);
            }

            SerializedWiring.Set(config, "_chaser", UiAssetLoader.Require<EnemyDefinitionSO>(DataFolder + "EnemyDefinition_Chaser.asset"));
            SerializedWiring.Set(config, "_gunner", UiAssetLoader.Require<EnemyDefinitionSO>(DataFolder + "EnemyDefinition_Gunner.asset"));
            return config;
        }

        // The Charger is the source of the shared materials.
        private static BossPrefabAssets LoadPrefabAssets(BossConfigSO config)
        {
            var charger = UiAssetLoader.Require<GameObject>(PrefabFolder + "Charger.prefab");
            VoltLabImporter.ImportAll(); // or the sprite would still have Unity's default pivot and size
            return new BossPrefabAssets
            {
                Config = config,
                Navigation = UiAssetLoader.Require<NavigationConfigSO>(DataFolder + "NavigationConfig.asset"),
                Sprite = VoltLabAssetLoader.LoadBoss(),
                Shadow = VoltLabAssetLoader.LoadShadow(),
                TelegraphOverlay = VoltLabAssetLoader.GetOrCreateOverlayMaterial(),
                SpriteMaterial = RobotVisuals.FindVisual(charger).sharedMaterial,
                FlashMaterial = SerializedWiring.Get<Material>(charger.GetComponent<HitFlash>(), "_flashMaterial"),
                Killed = UiAssetLoader.Require<EnemyKilledEventChannelSO>(DataFolder + "EnemyKilledChannel.asset"),
                Launch = UiAssetLoader.Require<ProjectileLaunchEventChannelSO>(DataFolder + "EnemyProjectileLaunchChannel.asset"),
                HealthChanged = UiAssetLoader.GetOrCreateChannel<HealthChangedEventChannelSO>(UiAssetLoader.BossHealthChannelName),
                Defeated = UiAssetLoader.GetOrCreateChannel<BossDefeatedEventChannelSO>(UiAssetLoader.BossDefeatedChannelName),
                Moved = UiAssetLoader.GetOrCreateChannel<ScreenPositionEventChannelSO>(UiAssetLoader.BossMovedChannelName),
                Summon = UiAssetLoader.GetOrCreateChannel<EnemySummonEventChannelSO>(UiAssetLoader.SummonChannelName),
                Telegraph = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.BossTelegraphChannelName),
                PhaseTwo = UiAssetLoader.GetOrCreateChannel<VoidEventChannelSO>(UiAssetLoader.BossPhaseTwoChannelName),
            };
        }

        private static void SetUpPrefab(BossPrefabAssets assets)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
            {
                GameObject created = BossAssetFactory.CreateBoss(assets);
                try
                {
                    PrefabUtility.SaveAsPrefabAsset(created, PrefabPath);
                }
                finally
                {
                    Object.DestroyImmediate(created);
                }

                return;
            }

            // Edits the prefab asset in an isolated scene, the code version of opening it in Prefab Mode.
            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                BossAssetFactory.Wire(root, assets);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
