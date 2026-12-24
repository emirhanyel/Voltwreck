using Game.Core.Events;
using Game.Services.Audio;
using NUnit.Framework;

namespace Game.Tests.EditMode.Services.Audio
{
    /// <summary>Which track plays, and the volumes of the two decks.</summary>
    public class MusicTests
    {
        private const float Fade = 1f;
        private const float DuckVolume = 0.4f;
        private const float DuckSeconds = 0.5f;

        private static readonly WaveInfo NormalWave = new WaveInfo(1, 5);
        private static readonly WaveInfo BossWave = new WaveInfo(5, 5, true);

        private MusicDirector _director;
        private MusicFader _fader;

        [SetUp]
        public void SetUp()
        {
            _director = new MusicDirector();
            _fader = new MusicFader(Fade, DuckVolume, DuckSeconds);
        }

        [Test]
        public void Director_ARun_FromMenuToBoss()
        {
            Assert.AreEqual(MusicTrack.None, _director.Track);
            _director.SetPhase(GamePhase.Menu);
            Assert.AreEqual(MusicTrack.Menu, _director.Track);

            _director.SetWave(NormalWave); // can arrive before the phase
            Assert.AreEqual(MusicTrack.Menu, _director.Track);
            _director.SetPhase(GamePhase.Playing);
            Assert.AreEqual(MusicTrack.Battle, _director.Track);

            _director.SetWave(BossWave);
            Assert.AreEqual(MusicTrack.Boss, _director.Track);
            _director.SetPhase(GamePhase.Paused);
            _director.SetPhase(GamePhase.Playing);
            Assert.AreEqual(MusicTrack.Boss, _director.Track, "after a pause");

            _director.SetPhase(GamePhase.GameOver);
            Assert.AreEqual(MusicTrack.None, _director.Track);
        }

        [TestCase(GamePhase.Paused, true)]
        [TestCase(GamePhase.UpgradeSelect, true)]
        [TestCase(GamePhase.Playing, false)]
        [TestCase(GamePhase.Menu, false)]
        public void Director_DucksWhilePausedAndPicking(GamePhase phase, bool expected)
        {
            _director.SetPhase(GamePhase.Playing);
            _director.SetPhase(phase);

            Assert.AreEqual(expected, _director.IsDucked);
        }

        [Test]
        public void Director_RestartInTheBossWave_GoesBackToBattle()
        {
            _director.SetPhase(GamePhase.Playing);
            _director.SetWave(BossWave);
            _director.SetPhase(GamePhase.Paused);

            _director.SetPhase(GamePhase.None);
            Assert.AreEqual(MusicTrack.Boss, _director.Track, "keeps playing during the reload");
            _director.SetPhase(GamePhase.Playing);

            Assert.AreEqual(MusicTrack.Battle, _director.Track);
            Assert.IsFalse(_director.IsDucked);
        }

        [Test]
        public void Fader_Crossfade_EndsWithOnlyTheNewTrack()
        {
            Play(MusicTrack.Menu, Fade);
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Menu), 1e-3f);

            Play(MusicTrack.Battle, Fade / 2);
            Assert.AreEqual(0.707f, VolumeOf(MusicTrack.Menu), 1e-3f);
            Assert.AreEqual(0.707f, VolumeOf(MusicTrack.Battle), 1e-3f);

            _fader.Tick(Fade / 2);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Menu));
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Battle), 1e-3f);
            Assert.AreEqual(2, TotalStarts());
        }

        [Test]
        public void Fader_TurnedAroundHalfway_DoesNotRestartTheTrack()
        {
            Play(MusicTrack.Menu, Fade);
            Play(MusicTrack.Battle, Fade / 2);
            float before = VolumeOf(MusicTrack.Menu);

            Play(MusicTrack.Menu, 0f);
            Assert.AreEqual(before, VolumeOf(MusicTrack.Menu), 1e-3f, "no jump");
            _fader.Tick(Fade / 2);

            Assert.AreEqual(1f, VolumeOf(MusicTrack.Menu), 1e-3f);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Battle));
            Assert.AreEqual(2, TotalStarts());
        }

        [Test]
        public void Fader_AThirdTrackDuringAFade_ReplacesTheQuieterOne()
        {
            Play(MusicTrack.Menu, Fade);
            Play(MusicTrack.Battle, Fade * 0.8f);

            Play(MusicTrack.Boss, 0f);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Menu));
            Assert.Greater(VolumeOf(MusicTrack.Battle), 0.9f);
            _fader.Tick(Fade);

            Assert.AreEqual(1f, VolumeOf(MusicTrack.Boss), 1e-3f);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Battle));
        }

        [Test]
        public void Fader_Ducks_AndComesBack_AlsoDuringACrossfade()
        {
            Play(MusicTrack.Battle, Fade);
            _fader.IsDucked = true;
            _fader.Tick(DuckSeconds / 2);
            Assert.AreEqual(0.7f, VolumeOf(MusicTrack.Battle), 1e-3f);
            _fader.Tick(10f);
            Assert.AreEqual(DuckVolume, VolumeOf(MusicTrack.Battle), 1e-3f);

            _fader.IsDucked = false;
            Play(MusicTrack.Boss, 10f);
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Boss), 1e-3f);
        }

        [Test]
        public void Fader_ZeroSeconds_SwitchesAtOnce()
        {
            _fader = new MusicFader(0f, DuckVolume, 0f);
            Play(MusicTrack.Menu, 0f);
            Play(MusicTrack.Battle, 0f);

            Assert.AreEqual(1f, VolumeOf(MusicTrack.Battle), 1e-3f);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Menu));
        }

        [TestCase(Fade)] // silent already
        [TestCase(Fade / 2)] // in the middle of the fade-out
        [TestCase(0.01f)]
        public void RetryAfterGameOver_StartsBattleFromTheBeginning(float secondsOfGameOver)
        {
            Follow(GamePhase.Playing, Fade);
            Assert.AreEqual(1, TotalStarts());

            Follow(GamePhase.GameOver, secondsOfGameOver);
            Follow(GamePhase.None, 0f);
            Follow(GamePhase.Playing, 0f);

            Assert.AreEqual(MusicTrack.Battle, _fader.Target);
            Assert.AreEqual(2, TotalStarts(), "a second start, not the old one turned around");
            _fader.Tick(Fade);
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Battle), 1e-3f);
        }

        [TestCase(Fade)]
        [TestCase(Fade / 2)]
        public void MenuAfterGameOver_StartsMenuMusic(float secondsOfGameOver)
        {
            Follow(GamePhase.Playing, Fade);
            Follow(GamePhase.GameOver, secondsOfGameOver);
            Follow(GamePhase.None, 0f);
            Follow(GamePhase.Menu, Fade);

            Assert.AreEqual(2, TotalStarts());
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Menu), 1e-3f);
            Assert.AreEqual(0f, VolumeOf(MusicTrack.Battle));
        }

        [Test]
        public void RestartFromPause_KeepsBattlePlaying()
        {
            Follow(GamePhase.Playing, Fade);
            Follow(GamePhase.Paused, 0.1f);
            Follow(GamePhase.None, 0f);
            Follow(GamePhase.Playing, Fade);

            Assert.AreEqual(1, TotalStarts());
            Assert.AreEqual(1f, VolumeOf(MusicTrack.Battle), 1e-3f);
        }

        private void Follow(GamePhase phase, float seconds)
        {
            _director.SetPhase(phase);
            _fader.IsDucked = _director.IsDucked;
            Play(_director.Track, seconds);
        }

        private void Play(MusicTrack track, float seconds)
        {
            _fader.SetTarget(track);
            _fader.Tick(seconds);
        }

        // The loudest deck with the track: after a restart the old one can still be fading out.
        private float VolumeOf(MusicTrack track)
        {
            float volume = 0f;
            for (int i = 0; i < MusicFader.DeckCount; i++)
            {
                volume = _fader.TrackOf(i) == track ? System.Math.Max(volume, _fader.VolumeOf(i)) : volume;
            }

            return volume;
        }

        private int TotalStarts()
        {
            return _fader.StartsOf(0) + _fader.StartsOf(1);
        }
    }
}
