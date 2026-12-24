using Game.Core.Events;
using Game.Services.Audio;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Services.Audio
{
    /// <summary>The engine and the players with real AudioSources and clips made in memory.</summary>
    public class AudioEngineTests
    {
        private const float Frame = 0.02f;
        private const float ClipSeconds = 0.5f;

        private readonly AudioTestAssets _assets = new AudioTestAssets();
        private Transform _parent;

        [SetUp]
        public void SetUp()
        {
            _parent = _assets.Parent();
        }

        [TearDown]
        public void TearDown()
        {
            _assets.DestroyAll();
        }

        [Test]
        public void OneVolley_MakesOneSound()
        {
            AudioEngine engine = CreateEngine(Entry(SoundId.EnemyShot, voices: 12));

            for (int i = 0; i < 12; i++)
            {
                engine.Request(SoundId.EnemyShot);
            }

            engine.Tick(Frame);
            Assert.AreEqual(1, engine.Sounds.ActiveCount);

            engine.Tick(Frame);
            Assert.AreEqual(1, engine.Sounds.ActiveCount, "the request was for one frame");
        }

        [Test]
        public void ClosedGate_StopsTheClock_AndKeepsTheVoices()
        {
            AudioEngine engine = CreateEngine(Entry(SoundId.Hit));
            engine.Request(SoundId.Hit);
            engine.Tick(Frame);
            double clock = engine.Clock;

            engine.SetFocus(false);
            for (int i = 0; i < 500; i++) // ten seconds, for a sound of half a second
            {
                engine.Tick(Frame);
            }

            Assert.AreEqual(clock, engine.Clock);
            Assert.AreEqual(1, engine.Sounds.ActiveCount, "its AudioSource is only paused");

            engine.SetFocus(true);
            engine.Tick(10f); // the first frame after the return is long
            Assert.AreEqual(1, engine.Sounds.ActiveCount);
            for (float time = 0f; time < ClipSeconds + 0.2f; time += Frame)
            {
                engine.Tick(Frame);
            }

            Assert.AreEqual(0, engine.Sounds.ActiveCount, "it ended after its own length");
        }

        [Test]
        public void RequestsWhileClosed_AreDropped_NotQueued()
        {
            AudioEngine engine = CreateEngine(Entry(SoundId.Hit));

            engine.SetPaused(true);
            engine.Request(SoundId.Hit);
            engine.Tick(Frame);
            engine.SetPaused(false);
            engine.Tick(Frame);
            Assert.AreEqual(0, engine.Sounds.ActiveCount);

            engine.Request(SoundId.Hit); // the app goes away before the frame ends, so no Tick
            engine.SetPaused(true);
            engine.SetPaused(false);
            engine.Tick(Frame);
            Assert.AreEqual(0, engine.Sounds.ActiveCount);
        }

        [Test]
        public void WebGl_TheUnlockingTap_PlaysItsClick_AndStartsTheMusic()
        {
            AudioEngine engine = CreateEngine(true, Entry(SoundId.UiClick), Entry(SoundId.Hit));
            engine.SetPhase(GamePhase.Menu);
            engine.Request(SoundId.Hit);
            engine.Tick(Frame);
            Assert.AreEqual(0, engine.Music.StartsOf(0) + engine.Music.StartsOf(1), "no music before the tap");

            // Press and click in the same frame, the order of GameAudio.LateUpdate.
            engine.Request(SoundId.UiClick);
            engine.RegisterInput();
            engine.Tick(Frame);

            Assert.AreEqual(1, engine.Sounds.ActiveCount, "the click, without the older request");
            Assert.AreEqual(MusicTrack.Menu, engine.Music.Target);
            Assert.AreEqual(1, engine.Music.StartsOf(0) + engine.Music.StartsOf(1));
        }

        [Test]
        public void LongFrame_DoesNotSkipTheFade()
        {
            AudioEngine engine = CreateEngine(Entry(SoundId.Hit));
            engine.SetPhase(GamePhase.Playing);

            engine.Tick(5f);

            int deck = engine.Music.TrackOf(0) == MusicTrack.Battle ? 0 : 1;
            Assert.Greater(engine.Music.VolumeOf(deck), 0f);
            Assert.Less(engine.Music.VolumeOf(deck), 0.5f);
        }

        [Test]
        public void Volumes_AreClamped_AndReachTheSources()
        {
            var entry = new SoundEntry(SoundId.Hit, 0.5f, 1.2f, 1.2f, 0f, 1, _assets.Clip(ClipSeconds));
            AudioEngine engine = CreateEngine(entry);
            engine.SfxVolume = 0.5f;
            engine.Request(SoundId.Hit);
            engine.Tick(Frame);

            AudioSource source = PlayingSources()[0];
            Assert.AreEqual(0.25f, source.volume, 1e-3f);
            Assert.AreEqual(1.2f, source.pitch, 1e-3f);

            engine.SfxVolume = 7f;
            engine.MusicVolume = -1f;
            Assert.AreEqual(1f, engine.SfxVolume);
            Assert.AreEqual(0f, engine.MusicVolume);
        }

        [Test]
        public void MusicVolume_AppliesWhilePlaying()
        {
            AudioClip clip = _assets.Clip(ClipSeconds);
            SoundLibrarySO library = _assets.Library(new SoundEntry[0], new MusicEntry(MusicTrack.Battle, 0.5f, clip));
            var engine = new AudioEngine(library, _parent, false);
            engine.SetPhase(GamePhase.Playing);
            for (int i = 0; i < 200; i++)
            {
                engine.Tick(Frame);
            }

            AudioSource source = PlayingSources()[0];
            Assert.IsTrue(source.loop);
            Assert.AreEqual(0.5f, source.volume, 1e-3f);

            engine.MusicVolume = 0.5f;
            engine.Tick(Frame);
            Assert.AreEqual(0.25f, source.volume, 1e-3f);
        }

        [Test]
        public void EverySource_Is2D_WithoutDoppler()
        {
            CreateEngine(Entry(SoundId.Hit, voices: 3), Entry(SoundId.UiClick));

            AudioSource[] sources = _parent.GetComponentsInChildren<AudioSource>(true);
            Assert.AreEqual(3 + 1 + MusicFader.DeckCount, sources.Length);
            foreach (AudioSource source in sources)
            {
                Assert.AreEqual(0f, source.spatialBlend);
                Assert.AreEqual(0f, source.dopplerLevel);
                Assert.IsFalse(source.playOnAwake);
            }
        }

        [Test]
        public void Sources_AreReused()
        {
            SoundLibrarySO library = _assets.Library(new[] { Entry(SoundId.Hit, voices: 2) });
            var player = new SoundPlayer(library.CreateSoundTable(), _parent);

            for (int i = 0; i < 20; i++)
            {
                player.ReleaseFinished(i);
                Assert.IsTrue(player.TryPlay(SoundId.Hit, i, 1f));
            }

            Assert.AreEqual(1, player.ActiveCount);
            Assert.AreEqual(2, player.SourceCount);
        }

        [Test]
        public void ManyShots_NeverBlockVictory()
        {
            AudioEngine engine = CreateEngine(Entry(SoundId.PlayerShot, voices: 3), Entry(SoundId.Victory));
            for (int i = 0; i < 20; i++)
            {
                engine.Request(SoundId.PlayerShot);
                engine.Tick(Frame);
            }

            Assert.AreEqual(3, engine.Sounds.ActiveCount);
            engine.Request(SoundId.Victory);
            engine.Tick(Frame);
            Assert.AreEqual(4, engine.Sounds.ActiveCount);
        }

        [Test]
        public void EmptyLibrary_AndMissingClips_AreSilent()
        {
            var noClip = new SoundEntry(SoundId.Hit, 1f, 1f, 1f, 0f, 1);
            var emptySlot = new SoundEntry(SoundId.Victory, 1f, 1f, 1f, 0f, 1, new AudioClip[] { null });
            foreach (SoundEntry[] sounds in new[] { new SoundEntry[0], new[] { noClip, emptySlot } })
            {
                var engine = new AudioEngine(_assets.Library(sounds), _parent, false);
                foreach (GamePhase phase in System.Enum.GetValues(typeof(GamePhase)))
                {
                    engine.SetPhase(phase);
                    for (int i = 0; i < SoundLibrarySO.SoundCount; i++)
                    {
                        engine.Request((SoundId)i);
                    }

                    engine.Tick(Frame); // an error log would fail the test
                }

                Assert.AreEqual(0, engine.Sounds.ActiveCount);
            }
        }

        [Test]
        public void PickClip_SkipsEmptySlots()
        {
            AudioClip clip = _assets.Clip(ClipSeconds);
            var entry = new SoundEntry(SoundId.Hit, 1f, 1f, 1f, 0f, 1, null, clip, null);

            for (int random = 0; random < 6; random++)
            {
                Assert.AreEqual(clip, entry.PickClip(random));
            }
        }

        private AudioEngine CreateEngine(params SoundEntry[] sounds)
        {
            return CreateEngine(false, sounds);
        }

        private AudioEngine CreateEngine(bool needsInput, params SoundEntry[] sounds)
        {
            return new AudioEngine(_assets.Library(sounds), _parent, needsInput);
        }

        private SoundEntry Entry(SoundId id, int voices = 1)
        {
            return new SoundEntry(id, 1f, 1f, 1f, 0f, voices, _assets.Clip(ClipSeconds));
        }

        // AudioSource.isPlaying needs a sound card, so look for a clip instead.
        private AudioSource[] PlayingSources()
        {
            return System.Array.FindAll(_parent.GetComponentsInChildren<AudioSource>(), source => source.clip != null);
        }
    }
}
