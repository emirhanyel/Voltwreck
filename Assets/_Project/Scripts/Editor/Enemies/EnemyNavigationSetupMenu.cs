using System;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Navigation;
using Game.Gameplay.Weapons;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Enemies
{
    /// <summary>
    /// Adds and wires an <see cref="EnemyNavigator"/> on the enemy prefabs, so no prefab YAML is edited by hand.
    /// Safe to run again: the config asset is created only once, and existing navigators are rewired.
    /// </summary>
    internal static class EnemyNavigationSetupMenu
    {
        private const string MenuPath = "Voltwreck/Enemies/Set Up Navigation";
        private const string DataFolder = "Assets/_Project/Data";
        private const string PrefabFolder = "Assets/_Project/Prefabs";
        private const string ConfigPath = DataFolder + "/NavigationConfig.asset";
        private const string GunnerConfigPath = DataFolder + "/GunnerConfig.asset";
        private const string EnemyBulletPath = PrefabFolder + "/EnemyBullet.prefab";
        private const string WallLayer = "Wall";
        private const string EnemyLayer = "Enemy";

        private static readonly string[] EnemyPrefabs =
        {
            PrefabFolder + "/Chaser.prefab",
            PrefabFolder + "/Gunner.prefab",
            PrefabFolder + "/Charger.prefab",
        };

        [MenuItem(MenuPath)]
        private static void SetUp()
        {
            int wallMask = LayerMask.GetMask(WallLayer);
            int enemyMask = LayerMask.GetMask(EnemyLayer);
            if (wallMask == 0 || enemyMask == 0)
            {
                throw new InvalidOperationException($"Layers '{WallLayer}' and '{EnemyLayer}' must exist.");
            }

            NavigationConfigSO config = GetOrCreateConfig();
            foreach (string path in EnemyPrefabs)
            {
                SetUpPrefab(path, config, wallMask, enemyMask);
            }

            CopyBulletRadius();
            AssetDatabase.SaveAssets();
            Debug.Log($"Navigation set up on {EnemyPrefabs.Length} enemy prefabs ({ConfigPath}).");
        }

        private static NavigationConfigSO GetOrCreateConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<NavigationConfigSO>(ConfigPath);
            if (config != null)
            {
                return config;
            }

            config = ScriptableObject.CreateInstance<NavigationConfigSO>();
            AssetDatabase.CreateAsset(config, ConfigPath);
            return config;
        }

        private static void SetUpPrefab(string path, NavigationConfigSO config, int wallMask, int enemyMask)
        {
            // Edits the prefab asset in an isolated scene, the code version of opening it in Prefab Mode.
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (!root.TryGetComponent(out EnemyNavigator navigator))
                {
                    navigator = root.AddComponent<EnemyNavigator>();
                }

                SerializedWiring.Set(navigator, "_config", config);
                SerializedWiring.Set(navigator, "_wallMask", wallMask);
                SerializedWiring.Set(navigator, "_enemyMask", enemyMask);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // The Gunner's line-of-fire check must use the same radius as the bullets it fires.
        private static void CopyBulletRadius()
        {
            var bullet = AssetDatabase.LoadAssetAtPath<GameObject>(EnemyBulletPath);
            var gunnerConfig = AssetDatabase.LoadAssetAtPath<GunnerConfigSO>(GunnerConfigPath);
            if (bullet == null || gunnerConfig == null || !bullet.TryGetComponent(out Projectile projectile))
            {
                Debug.LogWarning($"Couldn't copy the bullet radius: check {EnemyBulletPath} and {GunnerConfigPath}.");
                return;
            }

            float radius;
            using (var serialized = new SerializedObject(projectile))
            {
                radius = serialized.FindProperty("_radius").floatValue;
            }

            SerializedWiring.Set(gunnerConfig, "_lineOfFireRadius", radius);
            EditorUtility.SetDirty(gunnerConfig);
        }
    }
}
