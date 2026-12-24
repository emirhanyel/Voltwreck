using System.Linq;
using Game.Core.Events;
using Game.Services.Saving;
using NUnit.Framework;

namespace Game.Tests.EditMode.Services.Saving
{
    /// <summary>The rules for saved settings and records, on a store in memory.</summary>
    public class SavedDataTests
    {
        private MemorySaveStore _store;
        private AudioSettingsStore _settings;
        private RecordStore _records;

        [SetUp]
        public void SetUp()
        {
            _store = new MemorySaveStore();
            _settings = new AudioSettingsStore(_store);
            _records = new RecordStore(_store);
        }

        [Test]
        public void Settings_WithoutData_AreTheDefaults()
        {
            AssertSettings(true, 1f, true, 1f);
            Assert.AreEqual(0, _store.SaveCount, "reading writes nothing");
        }

        [Test]
        public void Settings_SurviveANewStart_AndAreWrittenOnce()
        {
            _settings.Save(new AudioSettingsInfo(false, 0.5f, true, 0f));

            Assert.AreEqual(1, _store.SaveCount);
            Assert.AreEqual(0.5f, _store.GetFloat(SaveKeys.MusicVolume, -1f), "linear, also while off");
            _settings = new AudioSettingsStore(_store);
            AssertSettings(false, 0.5f, true, 0f);
        }

        [TestCase(float.NaN)]
        [TestCase(-0.1f)]
        [TestCase(1.1f)]
        [TestCase(float.PositiveInfinity)]
        public void Settings_AnInvalidVolume_FallsBack_AndTheRestStays(float invalid)
        {
            _settings.Save(new AudioSettingsInfo(false, 0.5f, false, 0.4f));
            _store.SetFloat(SaveKeys.MusicVolume, invalid);

            AssertSettings(false, 1f, false, 0.4f);
        }

        [Test]
        public void Settings_AnInvalidSwitchOrType_FallsBack()
        {
            _store.SetInt(SaveKeys.MusicOn, 7);
            _store.SetFloat(SaveKeys.SfxOn, 0f);
            _store.SetInt(SaveKeys.SfxVolume, 0);

            AssertSettings(true, 1f, true, 1f);
        }

        [Test]
        public void FirstWin_IsSaved_ButBeatsNothing()
        {
            AssertRecords(Submit(500, 100f, won: true), 500, 1000, false, false);
            AssertRecords(_records.Load(), 500, 1000, false, false);
            Assert.AreEqual(1, _store.SaveCount);
        }

        [Test]
        public void BetterRun_BeatsBothRecords()
        {
            Submit(500, 100f, won: true);

            AssertRecords(Submit(510, 99.9f, won: true), 510, 999, true, true);
            AssertRecords(new RecordStore(_store).Load(), 510, 999, false, false);
        }

        [TestCase(500, 100f, Description = "the same")]
        [TestCase(500, 100.05f, Description = "looks the same")]
        [TestCase(400, 120f, Description = "worse")]
        public void EqualOrWorseRun_ChangesAndWritesNothing(int score, float seconds)
        {
            Submit(500, 100f, won: true);

            AssertRecords(Submit(score, seconds, won: true), 500, 1000, false, false);
            Assert.AreEqual(1, _store.SaveCount);
        }

        [Test]
        public void LostRun_CanSetTheScore_ButNeverTheTime()
        {
            AssertRecords(Submit(300, 5f, won: false), 300, 0, false, false);
            Submit(300, 100f, won: true);

            AssertRecords(Submit(400, 5f, won: false), 400, 1000, true, false);
        }

        [Test]
        public void ARunWithNothing_IsNoRecord()
        {
            RunRecords records = Submit(0, 0f, won: true);

            Assert.IsFalse(records.HasScore);
            Assert.IsFalse(records.HasTime);
            Assert.AreEqual(0, _store.SaveCount);
        }

        [Test]
        public void InvalidRecords_CountAsNone()
        {
            _store.SetInt(SaveKeys.BestScore, -5);
            _store.SetInt(SaveKeys.BestTimeTenths, -1);

            AssertRecords(_records.Load(), 0, 0, false, false);
            AssertRecords(Submit(10, 50f, won: true), 10, 500, false, false);
        }

        [Test]
        public void Clear_DeletesEveryOwnKey_AndNothingElse()
        {
            _store.SetInt("another.game", 3);
            _settings.Save(AudioSettingsInfo.Default);
            Submit(10, 50f, won: true);

            // If this fails, a new key is missing in SaveKeys.All.
            CollectionAssert.AreEquivalent(SaveKeys.All.Append("another.game"), _store.Keys);
            int saves = _store.SaveCount;

            SaveKeys.Clear(_store);

            CollectionAssert.AreEqual(new[] { "another.game" }, _store.Keys);
            Assert.AreEqual(saves + 1, _store.SaveCount);
        }

        private RunRecords Submit(int score, float seconds, bool won)
        {
            return _records.Submit(new RunSummary(score, 0, seconds, won, default, default));
        }

        private void AssertSettings(bool musicOn, float music, bool sfxOn, float sfx)
        {
            AudioSettingsInfo settings = _settings.Load();
            Assert.AreEqual(musicOn, settings.IsMusicOn);
            Assert.AreEqual(music, settings.MusicVolume);
            Assert.AreEqual(sfxOn, settings.IsSfxOn);
            Assert.AreEqual(sfx, settings.SfxVolume);
        }

        private static void AssertRecords(RunRecords records, int score, int tenths, bool newScore, bool newTime)
        {
            Assert.AreEqual(score, records.BestScore);
            Assert.AreEqual(tenths, records.BestTimeTenths);
            Assert.AreEqual(newScore, records.IsNewBestScore, "new best score");
            Assert.AreEqual(newTime, records.IsNewBestTime, "new best time");
        }
    }
}
