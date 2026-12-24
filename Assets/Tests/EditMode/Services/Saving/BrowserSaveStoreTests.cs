using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Game.Core.Events;
using Game.Services.Saving;
using NUnit.Framework;

namespace Game.Tests.EditMode.Services.Saving
{
    /// <summary>What the WebGL save store writes to the browser and accepts from it, on a fake browser storage.</summary>
    public class BrowserSaveStoreTests
    {
        private const string Key = "some.key";
        private const string BrowserKey = "com.yelapps.voltwreck.some.key";

        private FakeStorage _storage;
        private BrowserSaveStore _store;
        private CultureInfo _culture;

        [SetUp]
        public void SetUp()
        {
            _culture = Thread.CurrentThread.CurrentCulture;
            _storage = new FakeStorage();
            _store = new BrowserSaveStore(_storage);
        }

        [TearDown]
        public void TearDown()
        {
            Thread.CurrentThread.CurrentCulture = _culture;
        }

        [Test]
        public void EveryKey_GetsThePrefix()
        {
            _store.SetInt(Key, 5);
            CollectionAssert.AreEqual(new[] { BrowserKey }, _storage.Values.Keys);

            _store.Delete(Key);
            Assert.AreEqual(0, _storage.Values.Count);
        }

        [Test]
        public void Clear_LeavesOtherGamesAlone()
        {
            _storage.Values[SaveKeys.BestScore] = "7";
            _storage.Values["other.game"] = "8";
            _store.SetInt(SaveKeys.BestScore, 500);

            SaveKeys.Clear(_store);

            CollectionAssert.AreEquivalent(new[] { SaveKeys.BestScore, "other.game" }, _storage.Values.Keys);
        }

        [Test]
        public void MissingKeys_ReturnTheFallback()
        {
            Assert.AreEqual(3, _store.GetInt(Key, 3));
            Assert.AreEqual(0.3f, _store.GetFloat(Key, 0.3f));
        }

        [TestCase("en-US")]
        [TestCase("tr-TR")]
        [TestCase("ar-SA")]
        public void Numbers_LookTheSameInEveryLanguage(string culture)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(culture);

            _store.SetFloat(Key, -0.25f);
            Assert.AreEqual("-0.25", _storage.Values[BrowserKey]);
            Assert.AreEqual(-0.25f, _store.GetFloat(Key, 9f));

            _store.SetInt(Key, -1234567);
            Assert.AreEqual("-1234567", _storage.Values[BrowserKey]);
            Assert.AreEqual(-1234567, _store.GetInt(Key, 9));
        }

        [TestCase(0f)]
        [TestCase(0.1f)]
        [TestCase(1f / 3f)]
        [TestCase(0.05f)]
        [TestCase(1.17549435E-38f)]
        [TestCase(16777216f)]
        [TestCase(-3.40282e+38f)]
        public void Floats_ComeBackExactly(float value)
        {
            _store.SetFloat(Key, value);

            Assert.AreEqual(value, _store.GetFloat(Key, 9f));
        }

        [TestCase(int.MinValue)]
        [TestCase(0)]
        [TestCase(int.MaxValue)]
        public void Ints_ComeBackExactly(int value)
        {
            _store.SetInt(Key, value);

            Assert.AreEqual(value, _store.GetInt(Key, 9));
        }

        [TestCase("")]
        [TestCase(" 5")]
        [TestCase("abc")]
        [TestCase("5abc")]
        [TestCase("1.5")]
        [TestCase("1,000")]
        [TestCase("2147483648")]
        public void InvalidInts_CountAsMissing(string text)
        {
            _storage.Values[BrowserKey] = text;

            Assert.AreEqual(3, _store.GetInt(Key, 3));
        }

        [TestCase("")]
        [TestCase(" 0.5")]
        [TestCase("abc")]
        [TestCase("0.5f")]
        [TestCase("0,5")]
        [TestCase("1,000.5")]
        [TestCase("NaN")]
        [TestCase("Infinity")]
        [TestCase("-Infinity")]
        [TestCase("1e999")]
        public void InvalidFloats_CountAsMissing(string text)
        {
            _storage.Values[BrowserKey] = text;

            Assert.AreEqual(0.3f, _store.GetFloat(Key, 0.3f));
        }

        [Test]
        public void SettingsAndRecords_SurviveANewStart()
        {
            new AudioSettingsStore(_store).Save(new AudioSettingsInfo(false, 0.35f, true, 0.05f));
            new RecordStore(_store).Submit(new RunSummary(500, 10, 100f, true, default, default));

            var restarted = new BrowserSaveStore(_storage);
            AudioSettingsInfo settings = new AudioSettingsStore(restarted).Load();
            RunRecords records = new RecordStore(restarted).Load();

            Assert.IsFalse(settings.IsMusicOn);
            Assert.AreEqual(0.35f, settings.MusicVolume);
            Assert.IsTrue(settings.IsSfxOn);
            Assert.AreEqual(0.05f, settings.SfxVolume);
            Assert.AreEqual(500, records.BestScore);
            Assert.AreEqual(1000, records.BestTimeTenths);
        }

        [Test]
        public void WithoutStorage_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new BrowserSaveStore(null));
        }

        private sealed class FakeStorage : IBrowserStorage
        {
            public Dictionary<string, string> Values { get; } = new Dictionary<string, string>();

            public string Read(string key)
            {
                return Values.TryGetValue(key, out string value) ? value : null;
            }

            public void Write(string key, string value)
            {
                Values[key] = value;
            }

            public void Remove(string key)
            {
                Values.Remove(key);
            }
        }
    }
}
