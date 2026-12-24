using System;
using System.Collections.Generic;
using Game.Bootstrap.Audio;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using Game.Gameplay.Enemies.Boss;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using Game.Services.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Editor.Audio
{
    /// <summary>
    /// Sets up all audio: import settings, sound library, channels, prefabs and the open scene. Run it again after
    /// adding clips; tuned numbers are kept. It doesn't save the scene.
    /// </summary>
    internal static class AudioSetupMenu
    {
        private const string MenuPath = "Voltwreck/Audio/Set Up Audio";
        private const string LibraryPath = "Assets/_Project/Data/SoundLibrary.asset";
        private const string ChargerPath = "Assets/_Project/Prefabs/Charger.prefab";
        private const string BossPath = "Assets/_Project/Prefabs/Boss.prefab";
        private const string ObjectName = "GameAudio";

        [MenuItem(MenuPath)]
        private static void SetUp()
        {
            var player = UnityEngine.Object.FindAnyObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (player == null)
            {
                EditorUtility.DisplayDialog("Set Up Audio", "Open the Sandbox scene first.", "OK");
                return;
            }

            AudioImportSettings.CreateFolders();
            int reimported = AudioImportSettings.ImportAll();
            SoundLibrarySO library = GetOrCreateLibrary();
            List<string> missing = SoundLibraryFiller.Fill(library, AssetDatabase.LoadAssetAtPath<AudioClip>);

            AudioChannelAssets channels = AudioChannelAssets.Load();
            WirePrefab<ChargerMotor>(ChargerPath,
                motor => SerializedWiring.Set(motor, "_windUpStarted", channels.DashWindUp));
            WirePrefab<BossController>(BossPath, boss =>
            {
                SerializedWiring.Set(boss, "_telegraphStarted", channels.BossTelegraph);
                SerializedWiring.Set(boss, "_phaseTwoStarted", channels.BossPhaseTwo);
            });
            WireScene(library, channels);
            EditorSceneManager.MarkSceneDirty(player.gameObject.scene);

            AssetDatabase.SaveAssets();
            Debug.Log($"Audio set up, {reimported} clips reimported ({LibraryPath}). Now save the scene.");
            if (missing.Count > 0)
            {
                Debug.Log($"{missing.Count} clips don't exist yet and stay silent:\n{string.Join("\n", missing)}");
            }
        }

        // Grayed out during Play mode, where scene changes would be lost.
        [MenuItem(MenuPath, true)]
        private static bool CanSetUp()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        /// <summary>Wires the player's weapon and adds the audio object to the open scene, once.</summary>
        internal static void WireScene(SoundLibrarySO library, AudioChannelAssets channels)
        {
            var weapon = SerializedWiring.Get<Weapon>(UiSceneWiring.Find<PlayerController>(), "_weapon");
            SerializedWiring.Set(weapon, "_firedChannel", channels.PlayerFired);

            var audio = UnityEngine.Object.FindAnyObjectByType<GameAudio>(FindObjectsInactive.Include);
            if (audio == null)
            {
                audio = new GameObject(ObjectName).AddComponent<GameAudio>(); // brings its GameAudioEvents along
            }

            SerializedWiring.Set(audio, "_library", library);
            channels.Wire(audio.GetComponent<GameAudioEvents>());
        }

        private static SoundLibrarySO GetOrCreateLibrary()
        {
            var library = AssetDatabase.LoadAssetAtPath<SoundLibrarySO>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<SoundLibrarySO>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            return library;
        }

        // Edits the prefab asset in an isolated scene, the code version of opening it in Prefab Mode.
        private static void WirePrefab<T>(string path, Action<T> wire) where T : Component
        {
            GameObject root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                if (!root.TryGetComponent(out T component))
                {
                    throw new InvalidOperationException($"'{path}' has no {typeof(T).Name}.");
                }

                wire(component);
                PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
