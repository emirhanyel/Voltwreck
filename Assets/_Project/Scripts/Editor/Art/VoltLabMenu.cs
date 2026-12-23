using System;
using Game.Editor.Ui;
using Game.Gameplay.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Art
{
    /// <summary>
    /// Puts the Volt Lab art into the game: import settings, atlas, data assets, prefabs and the open scene. Safe to
    /// run again: references are repaired, but scales, colors and orders are only set when a sprite is first swapped
    /// in. It doesn't save the scene.
    /// </summary>
    internal static class VoltLabMenu
    {
        private const string MenuPath = "Voltwreck/Art/Apply Volt Lab";
        private const string Title = "Apply Volt Lab";
        private const string PrefabFolder = "Assets/_Project/Prefabs/";
        private const float PlayerBulletScale = 1f;
        private const float EnemyBulletScale = 0.8f;

        [MenuItem(MenuPath)]
        private static void Apply()
        {
            PlayerController player = Object.FindAnyObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (player == null)
            {
                EditorUtility.DisplayDialog(Title, "Open the Sandbox scene first.", "OK");
                return;
            }

            try
            {
                int imported = VoltLabImporter.ImportAll();
                VoltLabImporter.SetUpAtlas();
                VoltLabAssetLoader.UpdateData();
                VoltLabAssets assets = VoltLabAssetLoader.Load();

                EditPrefab("Chaser", root => VoltLabPrefabs.SetUpChaser(root, assets));
                EditPrefab("Gunner", root => VoltLabPrefabs.SetUpGunner(root, assets));
                EditPrefab("Charger", root => VoltLabPrefabs.SetUpCharger(root, assets));
                EditPrefab("Boss", root => VoltLabPrefabs.SetUpBoss(root, assets));
                EditPrefab("Projectile", root => VoltLabPrefabs.SetUpBullet(root, assets.PlayerBullet,
                    PlayerBulletScale, SpriteOrder.PlayerBullet));
                EditPrefab("EnemyBullet", root => VoltLabPrefabs.SetUpBullet(root, assets.EnemyBullet,
                    EnemyBulletScale, SpriteOrder.EnemyBullet));

                VoltLabScene.Apply(assets);
                AssetDatabase.SaveAssets();
                Debug.Log($"Volt Lab applied: {imported} pictures reimported, atlas, effects, 4 enemies, 2 bullets, "
                    + "arena and player set up. Now run Voltwreck > Rebuild UI, then save the scene.");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog(Title,
                    "Failed, see the Console. The scene may be half changed: reopen it without saving.", "OK");
            }
            finally
            {
                EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
            }
        }

        // Grayed out during Play mode, where scene changes would be lost.
        [MenuItem(MenuPath, true)]
        private static bool CanApply()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        // Edits the prefab asset in an isolated scene, the code version of opening it in Prefab Mode.
        private static void EditPrefab(string name, Action<GameObject> edit)
        {
            string path = PrefabFolder + name + ".prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                edit(root);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
