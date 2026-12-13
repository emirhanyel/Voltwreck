using System;
using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.Gameplay
{
    public class EnemyStatsTests
    {
        private EnemyDefinitionSO _definition;

        [SetUp]
        public void SetUp()
        {
            // A fresh asset carries the field defaults declared in EnemyDefinitionSO.
            _definition = ScriptableObject.CreateInstance<EnemyDefinitionSO>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_definition);
        }

        [Test]
        public void FromDefinition_CopiesBaseValues()
        {
            EnemyStats stats = EnemyStats.FromDefinition(_definition);

            Assert.That(stats.MaxHealth.Value, Is.EqualTo(_definition.MaxHealth));
            Assert.That(stats.MoveSpeed.Value, Is.EqualTo(_definition.MoveSpeed));
            Assert.That(stats.Acceleration.Value, Is.EqualTo(_definition.Acceleration));
            Assert.That(stats.ContactDamage.Value, Is.EqualTo(_definition.ContactDamage));
        }

        [Test]
        public void FromDefinition_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => EnemyStats.FromDefinition(null));
        }
    }
}
