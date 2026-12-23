using System.Collections.Generic;
using Game.Editor.Balance;
using Game.Editor.Ui;
using Game.Editor.Upgrades;
using Game.Gameplay.Effects;
using Game.Gameplay.Enemies;
using Game.Gameplay.Upgrades;
using Game.Gameplay.Waves;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>The setup steps that change existing data assets must never overwrite later tuning.</summary>
    public class TuningTests
    {
        private readonly List<Object> _created = new List<Object>();
        private EnemyDefinitionSO _chaser;
        private EnemyDefinitionSO _charger;

        [SetUp]
        public void SetUp()
        {
            _chaser = Create<EnemyDefinitionSO>();
            _charger = Create<EnemyDefinitionSO>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }

        [Test]
        public void WaveFour_ChangesTheOldCounts_Once()
        {
            WaveDefinitionSO wave = CreateWave(12, 4);

            Assert.IsTrue(BalanceMenu.TuneWaveFour(wave, _chaser, _charger));
            Assert.IsFalse(BalanceMenu.TuneWaveFour(wave, _chaser, _charger));

            AssertCounts(wave, 10, 6);
        }

        [TestCase(11, 4)]
        [TestCase(12, 5)]
        public void WaveFour_KeepsOtherCounts(int chasers, int chargers)
        {
            WaveDefinitionSO wave = CreateWave(chasers, chargers);

            Assert.IsFalse(BalanceMenu.TuneWaveFour(wave, _chaser, _charger));

            AssertCounts(wave, chasers, chargers);
        }

        [Test]
        public void Explosion_HoldsThenFades_AndKeepsTuning()
        {
            var effect = Create<SpriteEffectDefinitionSO>();
            Assert.IsTrue(BalanceMenu.TuneExplosion(effect));
            Assert.AreEqual(0.08f, effect.HoldDuration);
            Assert.AreEqual(0.14f, effect.FadeDuration);

            SerializedWiring.Set(effect, "_holdDuration", 0f); // one value back, the other tuned
            Assert.IsFalse(BalanceMenu.TuneExplosion(effect));
            Assert.AreEqual(0f, effect.HoldDuration);
        }

        [Test]
        public void Shards_GetLargerAndFlyFurther_Once()
        {
            var shard = Create<SpriteEffectDefinitionSO>();
            SerializedWiring.Set(shard, "_startScale", 1.5f);
            SerializedWiring.Set(shard, "_endScale", 0.7f);
            var burst = Create<ShardBurstSO>();
            SerializedWiring.Set(burst, "_minTravel", 0.8f);
            SerializedWiring.Set(burst, "_maxTravel", 1.6f);

            Assert.IsTrue(BalanceMenu.TuneShard(shard));
            Assert.IsTrue(BalanceMenu.TuneBurst(burst));
            Assert.IsFalse(BalanceMenu.TuneShard(shard));
            Assert.IsFalse(BalanceMenu.TuneBurst(burst));

            Assert.AreEqual(2.4f, shard.StartScale);
            Assert.AreEqual(1.12f, shard.EndScale);
            Assert.AreEqual(1.12f, burst.MinTravel);
            Assert.AreEqual(2.24f, burst.MaxTravel);
        }

        [Test]
        public void Icons_FillOnlyEmptyFields()
        {
            Sprite chosen = CreateSprite();
            Sprite found = CreateSprite();
            UpgradeDefinitionSO own = CreateUpgrade("Own");
            SerializedWiring.Set(own, "_icon", chosen);
            UpgradeDefinitionSO empty = CreateUpgrade("Empty");
            UpgradeDefinitionSO unknown = CreateUpgrade("Unknown");

            int assigned = UpgradeAssetFactory.AssignMissingIcons(new[] { own, empty, unknown },
                id => id == "Unknown" ? null : found);

            Assert.AreEqual(1, assigned);
            Assert.AreEqual(chosen, own.Icon);
            Assert.AreEqual(found, empty.Icon);
            Assert.IsNull(unknown.Icon);
        }

        [Test]
        public void EveryUpgrade_HasAnIconFile()
        {
            foreach (UpgradeDefinitionSO upgrade in UpgradeAssetFactory.CreateDefinitions())
            {
                _created.Add(upgrade);
                Assert.IsTrue(UpgradeAssetFactory.LoadIcon(upgrade.Id) != null, upgrade.Id);
            }
        }

        private WaveDefinitionSO CreateWave(int chasers, int chargers)
        {
            var wave = Create<WaveDefinitionSO>();
            using (var serialized = new SerializedObject(wave))
            {
                SerializedProperty entries = serialized.FindProperty("_entries");
                entries.arraySize = 2;
                SetEntry(entries.GetArrayElementAtIndex(0), _chaser, chasers);
                SetEntry(entries.GetArrayElementAtIndex(1), _charger, chargers);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            return wave;
        }

        private static void SetEntry(SerializedProperty entry, Object enemy, int count)
        {
            entry.FindPropertyRelative("_enemy").objectReferenceValue = enemy;
            entry.FindPropertyRelative("_count").intValue = count;
        }

        private static void AssertCounts(WaveDefinitionSO wave, int chasers, int chargers)
        {
            WaveSpec spec = wave.CreateSpec();
            Assert.AreEqual(chasers, spec.Entries[0].Count);
            Assert.AreEqual(chargers, spec.Entries[1].Count);
        }

        private UpgradeDefinitionSO CreateUpgrade(string id)
        {
            var upgrade = Create<UpgradeDefinitionSO>();
            SerializedWiring.Set(upgrade, "_id", id);
            return upgrade;
        }

        private Sprite CreateSprite()
        {
            var sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0f, 0f, 4f, 4f), Vector2.one * 0.5f);
            _created.Add(sprite);
            return sprite;
        }

        private T Create<T>() where T : ScriptableObject
        {
            var created = ScriptableObject.CreateInstance<T>();
            _created.Add(created);
            return created;
        }
    }
}
