using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Game.Bootstrap.Audio;
using Game.Core.Events;
using Game.Editor.Audio;
using Game.Editor.Ui;
using Game.Gameplay.Enemies;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using Game.Services.Audio;
using Game.Tests.EditMode.Services.Audio;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>What Set Up Audio does, in memory, and the audio object in the real scene. Nothing is saved.</summary>
    public class AudioSetupTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/Sandbox.unity";
        private const string DataFolder = "Assets/_Project/Data/";
        private const float TimeoutSeconds = 30f;

        private readonly AudioTestAssets _assets = new AudioTestAssets();

        [SetUp]
        public void SetUp()
        {
            SceneSaveStore.Use();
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
            _assets.DestroyAll();
        }

        [Test]
        public void FileNames_AreTheAgreedOnes()
        {
            var names = new List<string>();
            foreach (SoundId id in Enum.GetValues(typeof(SoundId)))
            {
                names.Add(SoundLibraryFiller.FileName(id));
            }

            CollectionAssert.AreEqual(new[]
            {
                "player_shot", "enemy_shot", "hit", "explosion", "boss_explosion", "player_hurt", "dash_windup",
                "boss_telegraph", "boss_phase2", "wave_start", "upgrade_open", "upgrade_pick", "ui_click", "victory",
                "game_over",
            }, names);
            Assert.AreEqual("music_menu", SoundLibraryFiller.FileName(MusicTrack.Menu));
            Assert.AreEqual("music_battle", SoundLibraryFiller.FileName(MusicTrack.Battle));
            Assert.AreEqual("music_boss", SoundLibraryFiller.FileName(MusicTrack.Boss));
        }

        [Test]
        public void Defaults_CoverEverySound_AndFitTheMixer()
        {
            SoundEntry[] table = _assets.Library(SoundLibraryFiller.CreateDefaults()).CreateSoundTable();

            int voices = MusicFader.DeckCount;
            foreach (SoundEntry entry in table)
            {
                Assert.IsNotNull(entry);
                Assert.Greater(entry.Volume, 0f);
                Assert.LessOrEqual(entry.PitchMin, entry.PitchMax);
                voices += entry.MaxVoices;
            }

            Assert.LessOrEqual(voices, AudioSettings.GetConfiguration().numRealVoices);
        }

        [Test]
        public void Fill_WithoutClips_ListsThem_AndKeepsTheStartingValues()
        {
            SoundLibrarySO library = _assets.Library(new SoundEntry[0]);

            List<string> missing = SoundLibraryFiller.Fill(library, _ => null);

            Assert.AreEqual(SoundLibrarySO.SoundCount + 3, missing.Count);
            CollectionAssert.Contains(missing, "Assets/_Project/Audio/SFX/boss_phase2.wav");
            CollectionAssert.Contains(missing, "Assets/_Project/Audio/Music/music_boss.wav");
            SoundEntry[] table = library.CreateSoundTable();
            foreach (SoundEntry expected in SoundLibraryFiller.CreateDefaults())
            {
                SoundEntry entry = table[(int)expected.Id];
                Assert.AreEqual(expected.Volume, entry.Volume);
                Assert.AreEqual(expected.PitchMin, entry.PitchMin);
                Assert.AreEqual(expected.PitchMax, entry.PitchMax);
                Assert.AreEqual(expected.MinInterval, entry.MinInterval);
                Assert.AreEqual(expected.MaxVoices, entry.MaxVoices);
                Assert.IsNull(entry.PickClip(0));
            }
        }

        [Test]
        public void FillAgain_AssignsNewClips_KeepsTunedValuesAndExtraClips_AddsNothingTwice()
        {
            AudioClip hit = _assets.Clip(0.1f);
            AudioClip extra = _assets.Clip(0.1f);
            AudioClip boss = _assets.Clip(0.1f);
            SoundLibrarySO library = _assets.Library(
                new[] { new SoundEntry(SoundId.Hit, 0.11f, 0.5f, 0.6f, 0.7f, 8, extra) },
                new MusicEntry(MusicTrack.Boss, 0.22f));

            for (int i = 0; i < 2; i++)
            {
                SoundLibraryFiller.Fill(library, path => path.EndsWith("/hit.wav") ? hit
                    : path.EndsWith("/music_boss.wav") ? boss : null);
            }

            SoundEntry entry = library.CreateSoundTable()[(int)SoundId.Hit];
            Assert.AreEqual(0.11f, entry.Volume);
            Assert.AreEqual(0.7f, entry.MinInterval);
            Assert.AreEqual(8, entry.MaxVoices);
            Assert.AreEqual(extra, entry.PickClip(0));
            Assert.AreEqual(hit, entry.PickClip(1));
            Assert.AreEqual(0.22f, library.CreateMusicTable()[(int)MusicTrack.Boss].Volume);
            Assert.AreEqual(boss, library.CreateMusicTable()[(int)MusicTrack.Boss].Clip);
            using (var serialized = new SerializedObject(library))
            {
                Assert.AreEqual(SoundLibrarySO.SoundCount, serialized.FindProperty("_sounds").arraySize);
                Assert.AreEqual(3, serialized.FindProperty("_music").arraySize);
            }
        }

        // Import settings only exist on real files, so this one is made for the test and deleted again.
        [TestCase(false)]
        [TestCase(true)]
        public void ImportSettings_AreKept_SoASecondRunChangesNothing(bool isMusic)
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/AudioImportTest.wav");
            WriteSilentWav(path);
            try
            {
                AssetDatabase.ImportAsset(path);
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                Assert.IsTrue(AudioImportSettings.Configure(importer, isMusic));
                importer.SaveAndReimport();

                importer = (AudioImporter)AssetImporter.GetAtPath(path);
                Assert.IsFalse(AudioImportSettings.Configure(importer, isMusic));
                Assert.AreEqual(!isMusic, importer.forceToMono);
                Assert.AreEqual(isMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad,
                    importer.defaultSampleSettings.loadType, "used by WebGL, which can't stream");
                Assert.AreEqual(isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad,
                    importer.GetOverrideSampleSettings("Android").loadType);
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
            }
        }

        [Test]
        public void WireScene_Twice_AddsOneObject_WithEveryReference()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            SoundLibrarySO library = _assets.Library(new SoundEntry[0]);
            AudioChannelAssets channels = _assets.Channels();

            AudioSetupMenu.WireScene(library, channels);
            AudioSetupMenu.WireScene(library, channels);

            GameAudio[] found = Object.FindObjectsByType<GameAudio>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, found.Length);
            Assert.AreEqual(library, SerializedWiring.Get<SoundLibrarySO>(found[0], "_library"));
            var weapon = SerializedWiring.Get<Weapon>(Object.FindAnyObjectByType<PlayerController>(), "_weapon");
            Assert.AreEqual(channels.PlayerFired, SerializedWiring.Get<VoidEventChannelSO>(weapon, "_firedChannel"));
            using (var serialized = new SerializedObject(found[0].GetComponent<GameAudioEvents>()))
            {
                SerializedProperty property = serialized.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference)
                    {
                        Assert.IsTrue(property.objectReferenceValue != null, property.propertyPath);
                    }
                }
            }
        }

        [Test]
        public void Charger_AnnouncesEveryWindUpOnce()
        {
            var windUp = _assets.Track(ScriptableObject.CreateInstance<VoidEventChannelSO>());
            int raised = 0;
            windUp.OnEventRaised += () => raised++;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/Charger.prefab");
            GameObject charger = _assets.Track(Object.Instantiate(prefab));
            var motor = charger.GetComponent<ChargerMotor>();
            SerializedWiring.Set(motor, "_windUpStarted", windUp);
            Transform player = _assets.Track(new GameObject("Player")).transform;
            player.position = new Vector3(3f, 0f, 0f);

            // EditMode tests don't get Unity's messages.
            Invoke(motor, "Awake");
            var enemy = charger.GetComponent<Enemy>();
            enemy.Initialize(AssetDatabase.LoadAssetAtPath<EnemyDefinitionSO>(DataFolder + "EnemyDefinition_Charger.asset"), null);
            enemy.Spawn(player);
            for (int i = 0; i < 100 && raised == 0; i++)
            {
                Invoke(motor, "FixedUpdate");
            }

            Assert.AreEqual(1, raised);
            Invoke(motor, "FixedUpdate");
            Assert.AreEqual(1, raised, "only when it starts");
        }

        // The reason for DontDestroyOnLoad: a restart reloads the scene. Works before and after the menu was run.
        [UnityTest]
        public IEnumerator Restart_KeepsTheOneAudioObject_AndItsMusic()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            yield return new EnterPlayMode();
            GameAudio audio = Object.FindAnyObjectByType<GameAudio>();
            if (audio == null)
            {
                audio = AddAudio();
            }

            yield return null;
            AudioEngine engine = audio.Engine;
            Load<VoidEventChannelSO>("PlayRequestedChannel").Raise();
            yield return null;

            // The gate depends on the focus, which a test run may not have.
            engine.SetFocus(true);
            engine.Tick(0.02f);
            Assert.AreEqual(MusicTrack.Battle, engine.Music.Target);
            int starts = engine.Music.StartsOf(0) + engine.Music.StartsOf(1);

            GameAudio copy = AddAudio(); // what a scene with the object brings along on every load
            Assert.IsNull(copy.Engine);
            Assert.IsFalse(copy.gameObject.activeSelf);

            var oldPlayer = Object.FindAnyObjectByType<PlayerController>();
            Load<VoidEventChannelSO>("RestartRequestedChannel").Raise();
            Assert.IsTrue(engine.IsRequested(SoundId.UiClick));
            double end = EditorApplication.timeSinceStartup + TimeoutSeconds;
            while (oldPlayer != null || Object.FindAnyObjectByType<PlayerController>() == null)
            {
                Assert.Less(EditorApplication.timeSinceStartup, end, "timed out waiting for the reload");
                yield return null;
            }

            yield return null;
            GameAudio[] found = Object.FindObjectsByType<GameAudio>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Assert.AreEqual(1, found.Length);
            Assert.AreEqual(audio, found[0]);
            engine.SetFocus(true);
            engine.Tick(0.02f);
            Assert.AreEqual(MusicTrack.Battle, engine.Music.Target);
            Assert.AreEqual(starts, engine.Music.StartsOf(0) + engine.Music.StartsOf(1), "the music went on");
        }

        // The real channels where the game raises them, new ones elsewhere.
        private GameAudio AddAudio()
        {
            AudioChannelAssets channels = _assets.Channels();
            channels.PhaseChanged = Load<GamePhaseChangedEventChannelSO>("GamePhaseChangedChannel");
            channels.WaveChanged = Load<WaveChangedEventChannelSO>("WaveChangedChannel");
            channels.RestartRequested = Load<VoidEventChannelSO>("RestartRequestedChannel");

            var go = new GameObject("GameAudio");
            go.SetActive(false); // Awake must find the references
            var audio = go.AddComponent<GameAudio>();
            SerializedWiring.Set(audio, "_library", _assets.Library(new SoundEntry[0]));
            channels.Wire(go.GetComponent<GameAudioEvents>());
            go.SetActive(true);
            return audio;
        }

        // 0.1 seconds, 16 bit, mono.
        private static void WriteSilentWav(string path)
        {
            const int Rate = 44100;
            const int DataBytes = Rate / 10 * 2;
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write("RIFF".ToCharArray());
                writer.Write(36 + DataBytes);
                writer.Write("WAVEfmt ".ToCharArray());
                writer.Write(16);
                writer.Write((short)1); // PCM
                writer.Write((short)1); // channels
                writer.Write(Rate);
                writer.Write(Rate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write("data".ToCharArray());
                writer.Write(DataBytes);
                writer.Write(new byte[DataBytes]);
            }
        }

        private static void Invoke(object target, string message)
        {
            target.GetType().GetMethod(message, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
        }

        private static T Load<T>(string name) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(DataFolder + name + ".asset");
            Assert.IsNotNull(asset, name);
            return asset;
        }
    }
}
