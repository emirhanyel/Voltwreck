using Game.UI.Hud;
using Game.UI.Upgrades;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    /// <summary>The HUD panel fade, and the diamonds on the upgrade cards.</summary>
    public class PanelFadeTests
    {
        private const float Tolerance = 1e-4f;

        [TestCase(150f, 75f, true, TestName = "Covers(inside)")]
        [TestCase(100f, 50f, true, TestName = "Covers(corner)")]
        [TestCase(200f, 75f, true, TestName = "Covers(right edge)")]
        [TestCase(99f, 75f, false, TestName = "Covers(left of it)")]
        [TestCase(201f, 75f, false, TestName = "Covers(right of it)")]
        [TestCase(150f, 49f, false, TestName = "Covers(below)")]
        [TestCase(150f, 101f, false, TestName = "Covers(above)")]
        public void Covers(float x, float y, bool expected)
        {
            Assert.AreEqual(expected,
                PanelFade.Covers(new Vector2(100f, 50f), new Vector2(200f, 100f), new Vector2(x, y)));
        }

        [Test]
        public void Fade_ReachesTheTargetInItsTime_AndComesBack()
        {
            var fade = new PanelFade(0.35f, 0.15f);
            Assert.AreEqual(1f, fade.Alpha);

            Assert.AreEqual(0.675f, fade.Tick(true, 0.075f), Tolerance, "halfway");
            Assert.AreEqual(0.35f, fade.Tick(true, 0.076f), Tolerance);
            Assert.AreEqual(0.35f, fade.Tick(true, 1f), Tolerance, "stays");
            Assert.AreEqual(0.675f, fade.Tick(false, 0.075f), Tolerance, "halfway back");
            Assert.AreEqual(1f, fade.Tick(false, 0.076f), Tolerance);
        }

        [Test]
        public void Fade_TurningAround_DoesNotJump()
        {
            var fade = new PanelFade(0.35f, 0.15f);
            float down = fade.Tick(true, 0.03f);

            Assert.AreEqual(down + 0.65f * 0.01f / 0.15f, fade.Tick(false, 0.01f), Tolerance);
        }

        [Test]
        public void Fade_WithoutTime_IsInstant()
        {
            var fade = new PanelFade(0.35f, 0f);

            Assert.AreEqual(0.35f, fade.Tick(true, 0f), Tolerance);
            Assert.AreEqual(1f, fade.Tick(false, 0f), Tolerance);
        }

        [TestCase(0, 0)]
        [TestCase(-1, 0)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        public void StackPips_ShowOnePerPossiblePick(int maxStacks, int expected)
        {
            Assert.AreEqual(expected, StackPips.Count(maxStacks));
        }

        [TestCase(0, 0, false)]
        [TestCase(0, 1, true)]
        [TestCase(1, 1, false)]
        [TestCase(2, 3, true)]
        public void StackPips_AreFilledForOwnedOnes(int index, int stacks, bool expected)
        {
            Assert.AreEqual(expected, StackPips.IsOwned(index, stacks));
        }
    }
}
