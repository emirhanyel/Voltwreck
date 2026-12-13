using System;
using Game.Core.Stats;
using Game.Gameplay.Combat;
using NUnit.Framework;

namespace Game.Tests.EditMode.Gameplay
{
    public class HealthModelTests
    {
        private const float Tolerance = 1e-4f;

        private Stat _maxHealth;
        private HealthModel _health;

        [SetUp]
        public void SetUp()
        {
            _maxHealth = new Stat(100f);
            _health = new HealthModel(_maxHealth);
        }

        [TearDown]
        public void TearDown()
        {
            _health.Dispose();
        }

        [Test]
        public void Constructor_StartsAtFullHealth()
        {
            Assert.That(_health.Current, Is.EqualTo(100f));
            Assert.That(_health.Max, Is.EqualTo(100f));
            Assert.That(_health.IsDead, Is.False);
        }

        [Test]
        public void Constructor_NullStat_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new HealthModel(null));
        }

        [Test]
        public void TakeDamage_ReducesCurrentAndReturnsApplied()
        {
            float applied = _health.TakeDamage(30f);

            Assert.That(applied, Is.EqualTo(30f).Within(Tolerance));
            Assert.That(_health.Current, Is.EqualTo(70f).Within(Tolerance));
        }

        [TestCase(0f)]
        [TestCase(-10f)]
        [TestCase(float.NaN)]
        public void TakeDamage_NotPositive_IsIgnored(float amount)
        {
            int changed = 0;
            _health.Changed += (_, __) => changed++;

            Assert.That(_health.TakeDamage(amount), Is.EqualTo(0f));
            Assert.That(_health.Current, Is.EqualTo(100f));
            Assert.That(changed, Is.EqualTo(0));
        }

        [Test]
        public void TakeDamage_Overkill_ClampsAtZeroAndReturnsRemainingHp()
        {
            _health.TakeDamage(80f);

            float applied = _health.TakeDamage(50f);

            Assert.That(applied, Is.EqualTo(20f).Within(Tolerance));
            Assert.That(_health.Current, Is.EqualTo(0f));
            Assert.That(_health.IsDead, Is.True);
        }

        [Test]
        public void TakeDamage_ToZero_RaisesDiedOnce()
        {
            int died = 0;
            _health.Died += () => died++;

            _health.TakeDamage(100f);
            _health.TakeDamage(10f);

            Assert.That(died, Is.EqualTo(1));
        }

        [Test]
        public void TakeDamage_NotLethal_DoesNotRaiseDied()
        {
            int died = 0;
            _health.Died += () => died++;

            _health.TakeDamage(99f);

            Assert.That(died, Is.EqualTo(0));
        }

        [Test]
        public void TakeDamage_WhenDead_IsIgnored()
        {
            _health.TakeDamage(100f);
            int damaged = 0;
            _health.Damaged += _ => damaged++;

            Assert.That(_health.TakeDamage(10f), Is.EqualTo(0f));
            Assert.That(damaged, Is.EqualTo(0));
        }

        [Test]
        public void TakeDamage_RaisesDamagedWithAppliedAndChangedWithNewValues()
        {
            float damagedAmount = -1f;
            float changedCurrent = -1f;
            float changedMax = -1f;
            _health.Damaged += a => damagedAmount = a;
            _health.Changed += (c, m) =>
            {
                changedCurrent = c;
                changedMax = m;
            };

            _health.TakeDamage(25f);

            Assert.That(damagedAmount, Is.EqualTo(25f).Within(Tolerance));
            Assert.That(changedCurrent, Is.EqualTo(75f).Within(Tolerance));
            Assert.That(changedMax, Is.EqualTo(100f).Within(Tolerance));
        }

        [Test]
        public void Heal_RestoresAndClampsAtMax()
        {
            _health.TakeDamage(30f);

            float applied = _health.Heal(50f);

            Assert.That(applied, Is.EqualTo(30f).Within(Tolerance));
            Assert.That(_health.Current, Is.EqualTo(100f).Within(Tolerance));
        }

        [Test]
        public void Heal_AtFullHealth_ReturnsZeroWithoutChangedEvent()
        {
            int changed = 0;
            _health.Changed += (_, __) => changed++;

            Assert.That(_health.Heal(10f), Is.EqualTo(0f));
            Assert.That(changed, Is.EqualTo(0));
        }

        [Test]
        public void Heal_WhenDead_IsIgnored()
        {
            _health.TakeDamage(100f);

            Assert.That(_health.Heal(50f), Is.EqualTo(0f));
            Assert.That(_health.IsDead, Is.True);
        }

        [Test]
        public void MaxIncrease_AddsDifferenceToCurrent()
        {
            _health.TakeDamage(50f);

            _maxHealth.AddModifier(StatModifier.Flat(20f));

            Assert.That(_health.Max, Is.EqualTo(120f).Within(Tolerance));
            Assert.That(_health.Current, Is.EqualTo(70f).Within(Tolerance));
        }

        [Test]
        public void MaxDecrease_ClampsCurrent()
        {
            _maxHealth.AddModifier(StatModifier.PercentAdd(-0.5f));

            Assert.That(_health.Max, Is.EqualTo(50f).Within(Tolerance));
            Assert.That(_health.Current, Is.EqualTo(50f).Within(Tolerance));
        }

        [Test]
        public void MaxDecrease_BelowMissingHp_KeepsCurrent()
        {
            _health.TakeDamage(80f);

            _maxHealth.BaseValue = 50f;

            Assert.That(_health.Current, Is.EqualTo(20f).Within(Tolerance));
        }

        [Test]
        public void MaxChange_WhenDead_StaysDead()
        {
            _health.TakeDamage(100f);

            _maxHealth.AddModifier(StatModifier.Flat(50f));

            Assert.That(_health.Current, Is.EqualTo(0f));
            Assert.That(_health.IsDead, Is.True);
        }

        [Test]
        public void ResetToFull_RevivesAndCanDieAgain()
        {
            int died = 0;
            _health.Died += () => died++;
            _health.TakeDamage(100f);

            _health.ResetToFull();
            _health.TakeDamage(100f);

            Assert.That(died, Is.EqualTo(2));
        }

        [Test]
        public void ResetToFull_UsesCurrentStatValue()
        {
            _maxHealth.AddModifier(StatModifier.Flat(50f));
            _health.TakeDamage(200f);

            _health.ResetToFull();

            Assert.That(_health.Current, Is.EqualTo(150f).Within(Tolerance));
            Assert.That(_health.IsDead, Is.False);
        }

        [Test]
        public void Dispose_StopsFollowingTheStat()
        {
            _health.Dispose();

            _maxHealth.AddModifier(StatModifier.Flat(50f));

            Assert.That(_health.Max, Is.EqualTo(100f));
        }
    }
}
