using System;
using Game.Core.Stats;
using Game.Gameplay.Player;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.Gameplay
{
    public class PlayerStatsTests
    {
        private const float Tolerance = 1e-4f;

        private PlayerConfigSO _config;

        [SetUp]
        public void SetUp()
        {
            // A fresh asset carries the field defaults declared in PlayerConfigSO.
            _config = ScriptableObject.CreateInstance<PlayerConfigSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void FromConfig_CopiesBaseValues()
        {
            PlayerStats stats = PlayerStats.FromConfig(_config);

            Assert.That(stats.MaxHealth.Value, Is.EqualTo(_config.MaxHealth).Within(Tolerance));
            Assert.That(stats.MoveSpeed.Value, Is.EqualTo(_config.MoveSpeed).Within(Tolerance));
            Assert.That(stats.Weapon.FireRate.Value, Is.EqualTo(_config.FireRate).Within(Tolerance));
            Assert.That(stats.Weapon.ProjectileSpeed.Value, Is.EqualTo(_config.ProjectileSpeed).Within(Tolerance));
            Assert.That(stats.Weapon.ProjectileLifetime.Value, Is.EqualTo(_config.ProjectileLifetime).Within(Tolerance));
            Assert.That(stats.Weapon.Damage.Value, Is.EqualTo(_config.Damage).Within(Tolerance));
            Assert.That(stats.Weapon.MultishotSpread, Is.EqualTo(_config.MultishotSpread).Within(Tolerance));
        }

        [Test]
        public void FromConfig_ModifierChangesRuntimeStatOnly()
        {
            PlayerStats stats = PlayerStats.FromConfig(_config);
            float baseRate = _config.FireRate;

            stats.Weapon.FireRate.AddModifier(StatModifier.PercentAdd(0.5f));

            Assert.That(stats.Weapon.FireRate.Value, Is.EqualTo(baseRate * 1.5f).Within(Tolerance));
            Assert.That(_config.FireRate, Is.EqualTo(baseRate), "The config asset must not change.");
        }

        [Test]
        public void FromConfig_EachCallGetsIndependentStats()
        {
            PlayerStats first = PlayerStats.FromConfig(_config);
            PlayerStats second = PlayerStats.FromConfig(_config);

            first.MoveSpeed.AddModifier(StatModifier.Flat(10f));

            Assert.That(second.MoveSpeed.Value, Is.EqualTo(_config.MoveSpeed).Within(Tolerance));
        }

        [Test]
        public void FromConfig_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => PlayerStats.FromConfig(null));
        }

        [Test]
        public void Constructor_NullWeapon_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new PlayerStats(1f, 1f, null));
        }

        [Test]
        public void WeaponStats_Constructor_SetsBaseValues()
        {
            var weapon = new WeaponStats(2f, 3f, 4f, 5f);

            Assert.That(weapon.FireRate.BaseValue, Is.EqualTo(2f));
            Assert.That(weapon.ProjectileSpeed.BaseValue, Is.EqualTo(3f));
            Assert.That(weapon.ProjectileLifetime.BaseValue, Is.EqualTo(4f));
            Assert.That(weapon.Damage.BaseValue, Is.EqualTo(5f));
        }
    }
}
