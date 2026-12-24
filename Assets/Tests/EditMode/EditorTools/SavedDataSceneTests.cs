using System;
using System.Collections;
using System.Collections.Generic;
using Game.Bootstrap.Audio;
using Game.Bootstrap.Saving;
using Game.Core.Events;
using Game.Editor.Audio;
using Game.Editor.Ui;
using Game.Gameplay.Player;
using Game.Services.Audio;
using Game.Services.Saving;
using Game.Tests.EditMode.Services.Audio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>
    /// Saved settings and records in the real scene, in Play mode, on a store in memory. Works before and after
    /// Rebuild UI added the GameSaves object to the scene.
    /// </summary>
    public class SavedDataSceneTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string DataFolder = "Assets/_Project/Data/";
        private const float TimeoutSeconds = 30f;

        private readonly AudioTestAssets _created = new AudioTestAssets();
        private readonly Dictionary<string, ScriptableObject> _channels = new Dictionary<string, ScriptableObject>();
        private MemorySaveStore _store;

        [SetUp]
        public void SetUp()
        {
            _store = SceneSaveStore.Use();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (Application.isPlaying)
            {
                yield return new ExitPlayMode();
            }

            SceneSaveStore.Remove();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            _channels.Clear();
            _created.DestroyAll();
        }

        [UnityTest]
        public IEnumerator SavedVolumes_ArriveBeforeTheFirstSound()
        {
            new AudioSettingsStore(_store).Save(new AudioSettingsInfo(true, 0.5f, false, 0.8f));
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            yield return new EnterPlayMode();
            yield return null;

            // Start over with both objects appearing in the same frame, as when the game starts.
            foreach (GameAudio old in Object.FindObjectsByType<GameAudio>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(old.gameObject);
            }

            foreach (GameSaves old in Object.FindObjectsByType<GameSaves>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(old.gameObject);
            }

            AudioEngine engine = AddAudio().Engine;
            double clock = -1d;
            void Remember(float level) => clock = engine.Clock;
            var music = Channel<FloatEventChannelSO>("MusicVolumeChannel");
            music.OnEventRaised += Remember;
            AddSaves();
            yield return null;
            music.OnEventRaised -= Remember;

            Assert.AreEqual(0d, clock, "nothing can have played yet");
            Assert.AreEqual(0.25f, engine.MusicVolume, "50%, squared");
            Assert.AreEqual(0f, engine.SfxVolume, "off");
        }

        [UnityTest]
        public IEnumerator FinishedRun_SetsTheRecord_WhichIsStillThereAfterARestart()
        {
            new AudioSettingsStore(_store).Save(new AudioSettingsInfo(true, 0.5f, true, 0.5f));
            _store.SetInt(SaveKeys.BestScore, 5);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            yield return new EnterPlayMode();
            RunRecords records = default;
            void Remember(RunRecords value) => records = value;
            var recordsChanged = Channel<RunRecordsEventChannelSO>("RecordsChangedChannel");
            recordsChanged.OnEventRaised += Remember;
            EnsureSaves();
            yield return null;

            Channel<VoidEventChannelSO>("PlayRequestedChannel").Raise();
            Channel<EnemyKilledEventChannelSO>("EnemyKilledChannel").Raise(new EnemyKilledInfo(Vector2.zero, 10));
            Channel<VoidEventChannelSO>("PlayerDiedChannel").Raise();
            yield return WaitUntil(() => records.IsNewBestScore, "the record");
            Assert.AreEqual(10, _store.GetInt(SaveKeys.BestScore, 0));
            Assert.IsFalse(records.HasTime, "the run was lost");

            records = default;
            float level = -1f;
            void RememberLevel(float value) => level = value;
            var music = Channel<FloatEventChannelSO>("MusicVolumeChannel");
            music.OnEventRaised += RememberLevel;
            var oldPlayer = Object.FindAnyObjectByType<PlayerController>();
            Channel<VoidEventChannelSO>("RestartRequestedChannel").Raise();
            yield return WaitUntil(() => oldPlayer == null && Object.FindAnyObjectByType<PlayerController>() != null,
                "the reload");
            EnsureSaves();
            yield return WaitUntil(() => records.HasScore, "the saved record");
            recordsChanged.OnEventRaised -= Remember;
            music.OnEventRaised -= RememberLevel;

            Assert.AreEqual(10, records.BestScore);
            Assert.IsFalse(records.IsNewBestScore, "only right after the run");
            Assert.AreEqual(0.25f, level);
        }

        private void EnsureSaves()
        {
            if (Object.FindAnyObjectByType<GameSaves>() == null)
            {
                AddSaves();
            }
        }

        private void AddSaves()
        {
            var go = new GameObject("GameSaves");
            go.SetActive(false); // Awake must find the references
            var saves = go.AddComponent<GameSaves>();
            SerializedWiring.Set(saves, "_runEnded", Channel<RunEndedEventChannelSO>("RunEndedChannel"));
            SerializedWiring.Set(saves, "_audioSettingsChanged",
                Channel<AudioSettingsEventChannelSO>("AudioSettingsChangedChannel"));
            SerializedWiring.Set(saves, "_audioSettingsLoaded",
                Channel<AudioSettingsEventChannelSO>("AudioSettingsLoadedChannel"));
            SerializedWiring.Set(saves, "_musicVolumeChanged", Channel<FloatEventChannelSO>("MusicVolumeChannel"));
            SerializedWiring.Set(saves, "_sfxVolumeChanged", Channel<FloatEventChannelSO>("SfxVolumeChannel"));
            SerializedWiring.Set(saves, "_recordsChanged", Channel<RunRecordsEventChannelSO>("RecordsChangedChannel"));
            go.SetActive(true);
        }

        private GameAudio AddAudio()
        {
            AudioChannelAssets channels = _created.Channels();
            channels.MusicVolumeChanged = Channel<FloatEventChannelSO>("MusicVolumeChannel");
            channels.SfxVolumeChanged = Channel<FloatEventChannelSO>("SfxVolumeChannel");
            var go = new GameObject("GameAudio");
            go.SetActive(false);
            var audio = go.AddComponent<GameAudio>();
            SerializedWiring.Set(audio, "_library", _created.Library(new SoundEntry[0]));
            channels.Wire(go.GetComponent<GameAudioEvents>());
            go.SetActive(true);
            return audio;
        }

        // The real asset, or one in memory while Rebuild UI has not created it yet.
        private T Channel<T>(string name) where T : ScriptableObject
        {
            if (!_channels.TryGetValue(name, out ScriptableObject channel))
            {
                channel = AssetDatabase.LoadAssetAtPath<T>(DataFolder + name + ".asset");
                if (channel == null)
                {
                    channel = _created.Track(ScriptableObject.CreateInstance<T>());
                }

                _channels.Add(name, channel);
            }

            return (T)channel;
        }

        private static IEnumerator WaitUntil(Func<bool> condition, string what)
        {
            double end = EditorApplication.timeSinceStartup + TimeoutSeconds;
            while (!condition())
            {
                Assert.Less(EditorApplication.timeSinceStartup, end, $"timed out waiting for {what}");
                yield return null;
            }
        }
    }
}
