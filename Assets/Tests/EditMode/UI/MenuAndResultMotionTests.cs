using Game.UI.Common;
using Game.UI.Menu;
using Game.UI.Results;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    /// <summary>Timing of the menu's opening and the flight of the confetti.</summary>
    public class MenuAndResultMotionTests
    {
        private const float Tolerance = 1e-3f;

        [Test]
        public void Opening_TakesLessThanASecond_AndEndsInPlace()
        {
            const float End = MenuOpeningTiming.Duration;

            Assert.Less(End, 1f);
            Assert.AreEqual(1f, MenuOpeningTiming.Title(End), Tolerance);
            Assert.AreEqual(1f, MenuOpeningTiming.Hero(End), Tolerance);
            Assert.AreEqual(1f, MenuOpeningTiming.Play(End), Tolerance);
            Assert.AreEqual(0f, MenuOpeningTiming.Bob(End), Tolerance);
        }

        [Test]
        public void Opening_StartsHidden()
        {
            Assert.AreEqual(0f, MenuOpeningTiming.Title(0f), Tolerance);
            Assert.AreEqual(0f, MenuOpeningTiming.Hero(0f), Tolerance);
            Assert.AreEqual(0f, MenuOpeningTiming.Play(0f), Tolerance);
        }

        [Test]
        public void Opening_ShowsTitle_ThenHero_ThenPlay()
        {
            Assert.Greater(MenuOpeningTiming.Title(0.1f), 0f);
            Assert.AreEqual(0f, MenuOpeningTiming.Hero(0.1f), Tolerance);
            Assert.Greater(MenuOpeningTiming.Hero(0.4f), 0.5f);
            Assert.AreEqual(0f, MenuOpeningTiming.Play(0.4f), Tolerance);
        }

        [Test]
        public void Hero_OvershootsSlightly()
        {
            float largest = 0f;
            for (float time = 0f; time < MenuOpeningTiming.Duration; time += 0.01f)
            {
                largest = Mathf.Max(largest, MenuOpeningTiming.Hero(time));
            }

            Assert.That(largest, Is.InRange(1.02f, 1.15f));
        }

        [Test]
        public void Bob_StaysInRange_AndMovesBothWays()
        {
            Assert.AreEqual(1f, MenuOpeningTiming.Bob(MenuOpeningTiming.Duration + 1f), Tolerance);
            Assert.AreEqual(-1f, MenuOpeningTiming.Bob(MenuOpeningTiming.Duration + 3f), Tolerance);
            Assert.AreEqual(0f, MenuOpeningTiming.Bob(MenuOpeningTiming.Duration + 4f), Tolerance);
        }

        [TestCase(-1f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(1f, 1f)]
        [TestCase(3f, 1f)]
        public void OutBack_IsClamped(float progress, float expected)
        {
            Assert.AreEqual(expected, UiEase.OutBack(progress), Tolerance);
        }

        [Test]
        public void Confetti_StartsAtItsOrigin_WithItsVelocity()
        {
            var velocity = new Vector2(300f, 600f);

            Assert.AreEqual(Vector2.zero, ConfettiMotion.Offset(velocity, 900f, 1.5f, 0f));
            Vector2 early = ConfettiMotion.Offset(velocity, 900f, 1.5f, 0.001f) / 0.001f;
            Assert.AreEqual(300f, early.x, 2f);
            Assert.AreEqual(600f, early.y, 2f);
        }

        [Test]
        public void Confetti_Rises_ThenSinksAtAConstantSpeed()
        {
            var velocity = new Vector2(300f, 600f);
            Assert.Greater(ConfettiMotion.Offset(velocity, 900f, 1.5f, 0.3f).y, 0f);

            Vector2 before = ConfettiMotion.Offset(velocity, 900f, 1.5f, 20f);
            Vector2 after = ConfettiMotion.Offset(velocity, 900f, 1.5f, 21f);

            Assert.AreEqual(-600f, after.y - before.y, 0.1f, "gravity / drag");
            Assert.AreEqual(200f, after.x, 0.1f, "velocity / drag");
        }
    }
}
