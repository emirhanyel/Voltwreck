using System;
using Game.Gameplay.Enemies;
using NUnit.Framework;

namespace Game.Tests.EditMode.Gameplay
{
    public class GunnerStrafeTests
    {
        [Test]
        public void Constructor_NullRandom_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new GunnerStrafe(1f, 2f, null));
        }

        [Test]
        public void Reset_SignIsPlusOrMinusOne()
        {
            var strafe = new GunnerStrafe(1f, 2f, new Random(1));
            for (int i = 0; i < 20; i++)
            {
                strafe.Reset();
                Assert.That(strafe.Sign, Is.EqualTo(1).Or.EqualTo(-1));
            }
        }

        [Test]
        public void Reset_ProducesBothSignsOverManySpawns()
        {
            var strafe = new GunnerStrafe(1f, 2f, new Random(7));
            bool sawPlus = false, sawMinus = false;
            for (int i = 0; i < 50; i++)
            {
                strafe.Reset();
                sawPlus |= strafe.Sign == 1;
                sawMinus |= strafe.Sign == -1;
            }

            Assert.That(sawPlus && sawMinus, Is.True);
        }

        [Test]
        public void Reset_IntervalIsWithinMinMax()
        {
            var strafe = new GunnerStrafe(1.5f, 3.5f, new Random(3));
            for (int i = 0; i < 50; i++)
            {
                strafe.Reset();
                Assert.That(strafe.TimeUntilFlip, Is.InRange(1.5f, 3.5f));
            }
        }

        [Test]
        public void Tick_BeforeInterval_DoesNotFlip()
        {
            var strafe = new GunnerStrafe(2f, 2f, new Random(1));
            strafe.Reset();
            int sign = strafe.Sign;

            Assert.That(strafe.Tick(1.9f), Is.False);
            Assert.That(strafe.Sign, Is.EqualTo(sign));
        }

        [Test]
        public void Tick_AtInterval_FlipsAndRestarts()
        {
            var strafe = new GunnerStrafe(2f, 2f, new Random(1));
            strafe.Reset();
            int sign = strafe.Sign;

            Assert.That(strafe.Tick(2f), Is.True);
            Assert.That(strafe.Sign, Is.EqualTo(-sign));
            Assert.That(strafe.TimeUntilFlip, Is.EqualTo(2f).Within(1e-4f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Tick_NonPositiveDelta_DoesNothing(float deltaTime)
        {
            var strafe = new GunnerStrafe(1f, 1f, new Random(1));
            strafe.Reset();
            int sign = strafe.Sign;

            Assert.That(strafe.Tick(deltaTime), Is.False);
            Assert.That(strafe.Sign, Is.EqualTo(sign));
            Assert.That(strafe.TimeUntilFlip, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void Constructor_MaxBelowMin_UsesMin()
        {
            var strafe = new GunnerStrafe(3f, 1f, new Random(1));
            strafe.Reset();

            Assert.That(strafe.TimeUntilFlip, Is.EqualTo(3f).Within(1e-4f));
        }

        [Test]
        public void SameSeed_SameSequence()
        {
            var a = new GunnerStrafe(1f, 3f, new Random(42));
            var b = new GunnerStrafe(1f, 3f, new Random(42));
            a.Reset();
            b.Reset();

            Assert.That(a.Sign, Is.EqualTo(b.Sign));
            Assert.That(a.TimeUntilFlip, Is.EqualTo(b.TimeUntilFlip));
        }
    }
}
