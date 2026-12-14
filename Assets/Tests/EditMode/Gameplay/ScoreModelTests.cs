using System;
using Game.Core.Events;
using Game.Gameplay.Scoring;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Tests.EditMode.Gameplay
{
    public class ScoreModelTests
    {
        private EnemyKilledEventChannelSO _killed;
        private ScoreModel _model;

        [SetUp]
        public void SetUp()
        {
            _killed = ScriptableObject.CreateInstance<EnemyKilledEventChannelSO>();
            _model = new ScoreModel(_killed) { IsTracking = true };
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            Object.DestroyImmediate(_killed);
        }

        private void Kill(int scoreValue)
        {
            _killed.Raise(new EnemyKilledInfo(Vector2.zero, scoreValue));
        }

        [Test]
        public void Constructor_NullChannel_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ScoreModel(null));
        }

        [Test]
        public void NewModel_StartsAtZero_AndNotTracking()
        {
            using (var fresh = new ScoreModel(_killed))
            {
                Assert.AreEqual(0, fresh.Score);
                Assert.AreEqual(0, fresh.Kills);
                Assert.IsFalse(fresh.IsTracking);
            }
        }

        [Test]
        public void KillOnChannel_AddsScoreAndKill()
        {
            Kill(10);
            Kill(25);

            Assert.AreEqual(35, _model.Score);
            Assert.AreEqual(2, _model.Kills);
        }

        [Test]
        public void Kill_RaisesChangedWithNewTotals()
        {
            int score = -1;
            int kills = -1;
            _model.Changed += (s, k) => { score = s; kills = k; };

            Kill(10);

            Assert.AreEqual(10, score);
            Assert.AreEqual(1, kills);
        }

        [Test]
        public void Kill_WhileNotTracking_IsIgnored()
        {
            int changes = 0;
            _model.Changed += (_, __) => changes++;
            _model.IsTracking = false;

            Kill(10);

            Assert.AreEqual(0, _model.Score);
            Assert.AreEqual(0, _model.Kills);
            Assert.AreEqual(0, changes);
        }

        [Test]
        public void Kill_WithNegativeScore_CountsKillButNoScore()
        {
            Kill(10);
            Kill(-50);

            Assert.AreEqual(10, _model.Score);
            Assert.AreEqual(2, _model.Kills);
        }

        [Test]
        public void Reset_ZeroesAndRaisesChanged()
        {
            Kill(10);
            int score = -1;
            int kills = -1;
            _model.Changed += (s, k) => { score = s; kills = k; };

            _model.Reset();

            Assert.AreEqual(0, _model.Score);
            Assert.AreEqual(0, _model.Kills);
            Assert.AreEqual(0, score);
            Assert.AreEqual(0, kills);
        }

        [Test]
        public void Dispose_UnsubscribesFromChannel()
        {
            _model.Dispose();

            Kill(10);

            Assert.AreEqual(0, _model.Score);
            Assert.AreEqual(0, _model.Kills);
        }

        [Test]
        public void Dispose_Twice_DoesNotThrow()
        {
            _model.Dispose();
            Assert.DoesNotThrow(() => _model.Dispose());
        }
    }
}
