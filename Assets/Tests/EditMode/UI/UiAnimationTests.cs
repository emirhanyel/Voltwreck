using Game.UI.Common;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class UiAnimationTests
    {
        private const float Tolerance = 1e-4f;

        [TestCase(-0.1f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(0.25f, 0.5f)]
        [TestCase(0.5f, 1f)]
        [TestCase(1.4f, 1f)]
        [TestCase(1.75f, 0.5f)]
        [TestCase(2f, 0f)]
        [TestCase(9f, 0f)]
        public void FadeEnvelope_FadesInHoldsAndFadesOut(float time, float expected)
        {
            var envelope = new FadeEnvelope(0.5f, 1f, 0.5f);

            Assert.AreEqual(2f, envelope.Duration, Tolerance);
            Assert.AreEqual(expected, envelope.Evaluate(time), Tolerance);
        }

        [Test]
        public void FadeEnvelope_WithoutFadeIn_StartsAtFullAlpha()
        {
            Assert.AreEqual(1f, new FadeEnvelope(0f, 0f, 1f).Evaluate(0f), Tolerance);
        }

        [Test]
        public void FadeEnvelope_NegativeDurations_CountAsZero()
        {
            var envelope = new FadeEnvelope(-1f, -1f, -1f);

            Assert.AreEqual(0f, envelope.Duration);
            Assert.AreEqual(0f, envelope.Evaluate(0f));
        }

        [TestCase(-1f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(0.5f, 0.875f)]
        [TestCase(1f, 1f)]
        [TestCase(2f, 1f)]
        public void OutCubic_IsClampedAndSlowsDown(float progress, float expected)
        {
            Assert.AreEqual(expected, UiEase.OutCubic(progress), Tolerance);
        }

        [TestCase(0f, 0f)]
        [TestCase(0.5f, 1f)]
        [TestCase(1f, 0f)]
        [TestCase(3f, 0f)]
        public void Pulse_GoesUpAndBack(float progress, float expected)
        {
            Assert.AreEqual(expected, UiEase.Pulse(progress), Tolerance);
        }
    }
}
