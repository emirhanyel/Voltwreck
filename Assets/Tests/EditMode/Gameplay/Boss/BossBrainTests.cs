using System.Collections.Generic;
using Game.Gameplay.Enemies.Boss;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay.Boss
{
    public class BossBrainTests
    {
        private const float Step = 0.1f;
        private const float Grace = 1f;
        private const float Gap = 0.5f;
        private const float PhaseChange = 2f;
        private const float WindUp = 0.4f;

        private static readonly Vector2 ToTarget = new Vector2(0f, 4f);

        private BossBrain _brain;

        [SetUp]
        public void SetUp()
        {
            _brain = new BossBrain(new BossBrainSettings
            {
                PhaseTwoHealthRatio = 0.5f,
                SpawnGraceSeconds = Grace,
                AttackGapSeconds = Gap,
                PhaseChangeSeconds = PhaseChange,
                DashRange = 8f,
                DashSeconds = 0.5f,
                DashRecoverSeconds = 0.8f,
                Spread = new BossAttackTiming(2f, WindUp),
                SummonChasers = new BossAttackTiming(10f, WindUp),
                Dash = new BossAttackTiming(4f, WindUp),
                Ring = new BossAttackTiming(4f, WindUp),
                SummonGunner = new BossAttackTiming(10f, WindUp),
            });
        }

        private static BossSenses Senses(float health = 1f, bool fire = true, bool path = true, bool summon = true,
            bool interrupted = false, Vector2? toTarget = null)
        {
            return new BossSenses(health, toTarget ?? ToTarget, fire, path, summon, interrupted);
        }

        private List<BossAttack> Run(float seconds, BossSenses senses)
        {
            var attacks = new List<BossAttack>();
            for (int i = 0; i < Mathf.RoundToInt(seconds / Step); i++)
            {
                BossAttack attack = _brain.Tick(Step, senses);
                if (attack != BossAttack.None)
                {
                    attacks.Add(attack);
                }
            }

            return attacks;
        }

        private void TickUntil(BossState state, BossSenses senses)
        {
            for (int i = 0; i < 200 && _brain.State != state; i++)
            {
                _brain.Tick(Step, senses);
            }

            Assert.AreEqual(state, _brain.State);
        }

        [Test]
        public void DuringGrace_DoesNotAttack()
        {
            Run(Grace - Step * 2f, Senses());

            Assert.AreEqual(BossState.Approach, _brain.State);
        }

        [Test]
        public void WindUp_TelegraphsBeforeTheAttack()
        {
            TickUntil(BossState.WindUp, Senses());
            Assert.AreEqual(BossAttack.Spread, _brain.CurrentAttack);
            Assert.AreEqual(0f, _brain.TelegraphProgress, 1e-4f);

            Assert.AreEqual(BossAttack.None, _brain.Tick(WindUp * 0.5f, Senses()));
            Assert.AreEqual(0.5f, _brain.TelegraphProgress, 1e-4f);

            Assert.AreEqual(BossAttack.Spread, _brain.Tick(WindUp, Senses()));
            Assert.AreEqual(0f, _brain.TelegraphProgress);
        }

        [Test]
        public void PhaseOne_UsesOnlyItsAttacks_LongestUnusedFirst()
        {
            List<BossAttack> attacks = Run(20f, Senses());

            Assert.AreEqual(BossAttack.Spread, attacks[0]);
            Assert.AreEqual(BossAttack.SummonChasers, attacks[1]);
            Assert.IsTrue(attacks.TrueForAll(a => a == BossAttack.Spread || a == BossAttack.SummonChasers));
            Assert.AreEqual(2, attacks.FindAll(a => a == BossAttack.SummonChasers).Count);
        }

        [Test]
        public void PhaseTwo_UsesEachOfItsAttacks()
        {
            List<BossAttack> attacks = Run(20f, Senses(health: 0.4f));

            CollectionAssert.AreEqual(
                new[] { BossAttack.Dash, BossAttack.Ring, BossAttack.SummonGunner }, attacks.GetRange(0, 3));
            CollectionAssert.DoesNotContain(attacks, BossAttack.Spread);
            CollectionAssert.DoesNotContain(attacks, BossAttack.SummonChasers);
        }

        [Test]
        public void ExactlyHalfHealth_IsStillPhaseOne()
        {
            _brain.Tick(Step, Senses(health: 0.5f));
            Assert.AreEqual(BossPhase.One, _brain.Phase);

            _brain.Tick(Step, Senses(health: 0.499f));
            Assert.AreEqual(BossPhase.Two, _brain.Phase);
            Assert.AreEqual(BossState.PhaseChange, _brain.State);
        }

        [Test]
        public void PhaseChange_CancelsTheWindUp_AndPausesAttacks()
        {
            TickUntil(BossState.WindUp, Senses());

            List<BossAttack> attacks = Run(PhaseChange, Senses(health: 0.4f));

            Assert.IsEmpty(attacks);
            Assert.AreEqual(BossState.PhaseChange, _brain.State);
            Assert.AreEqual(BossAttack.None, _brain.CurrentAttack);
            Assert.AreEqual(0f, _brain.TelegraphProgress);
        }

        [Test]
        public void PhaseChange_HappensOnce()
        {
            _brain.Tick(Step, Senses(health: 0.4f));
            TickUntil(BossState.Approach, Senses(health: 0.4f));

            // Even if HP went up again.
            _brain.Tick(Step, Senses(health: 0.9f));
            _brain.Tick(Step, Senses(health: 0.4f));

            Assert.AreEqual(BossPhase.Two, _brain.Phase);
            Assert.AreNotEqual(BossState.PhaseChange, _brain.State);
        }

        [Test]
        public void NoLineOfFire_NoBullets()
        {
            CollectionAssert.DoesNotContain(Run(20f, Senses(fire: false)), BossAttack.Spread);
            CollectionAssert.DoesNotContain(Run(20f, Senses(health: 0.4f, fire: false)), BossAttack.Ring);
        }

        [Test]
        public void NoClearPath_OrTooFar_NoDash()
        {
            CollectionAssert.DoesNotContain(Run(20f, Senses(health: 0.4f, path: false)), BossAttack.Dash);
            CollectionAssert.DoesNotContain(
                Run(20f, Senses(health: 0.4f, toTarget: new Vector2(9f, 0f))), BossAttack.Dash);
        }

        [Test]
        public void SummonCapReached_NoSummons()
        {
            CollectionAssert.DoesNotContain(Run(20f, Senses(summon: false)), BossAttack.SummonChasers);
            CollectionAssert.DoesNotContain(Run(20f, Senses(health: 0.4f, summon: false)), BossAttack.SummonGunner);
        }

        [Test]
        public void NothingPossible_KeepsWalking()
        {
            Assert.IsEmpty(Run(20f, Senses(fire: false, path: false, summon: false)));
            Assert.AreEqual(BossState.Approach, _brain.State);
        }

        [Test]
        public void Dash_LocksItsDirection_ThenRecovers()
        {
            TickUntil(BossState.WindUp, Senses(health: 0.4f));

            TickUntil(BossState.Dash, Senses(health: 0.4f, toTarget: Vector2.left));

            Assert.AreEqual(Vector2.up, _brain.DashDirection);
            Assert.AreEqual(1f, _brain.TelegraphProgress);
            TickUntil(BossState.Recover, Senses(health: 0.4f));
            Assert.AreEqual(BossAttack.None, _brain.CurrentAttack);
        }

        [Test]
        public void Dash_EndsWhenInterrupted()
        {
            TickUntil(BossState.Dash, Senses(health: 0.4f));

            _brain.Tick(0.01f, Senses(health: 0.4f, interrupted: true));

            Assert.AreEqual(BossState.Recover, _brain.State);
        }

        [Test]
        public void Reset_StartsAFreshLife()
        {
            Run(7f, Senses(health: 0.4f));

            _brain.Reset();

            Assert.AreEqual(BossPhase.One, _brain.Phase);
            Assert.AreEqual(BossState.Approach, _brain.State);
            Assert.AreEqual(BossAttack.Spread, Run(Grace + WindUp + Step * 3f, Senses())[0]);
        }

        [TestCase(0, 4, 2, 2)]
        [TestCase(3, 4, 2, 1)]
        [TestCase(4, 4, 2, 0)]
        [TestCase(5, 4, 1, 0)]
        public void SummonCap_AllowsOnlyWhatFits(int living, int cap, int wanted, int expected)
        {
            Assert.AreEqual(expected, SummonCap.Allowed(living, cap, wanted));
        }

        [TestCase(0f, 1)]
        [TestCase(0.19f, 1)]
        [TestCase(0.21f, 2)]
        [TestCase(0.81f, 5)]
        [TestCase(9f, 5)]
        public void BurstSchedule_SpreadsFiveOverOneSecond(float elapsed, int expected)
        {
            Assert.AreEqual(expected, BurstSchedule.DueCount(elapsed, 1f, 5));
        }

        [Test]
        public void BurstSchedule_WithoutDuration_PlaysAllAtOnce()
        {
            Assert.AreEqual(5, BurstSchedule.DueCount(0f, 0f, 5));
        }
    }
}
