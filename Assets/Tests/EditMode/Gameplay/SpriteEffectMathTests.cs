using Game.Gameplay.Effects;
using NUnit.Framework;

namespace Game.Tests.EditMode.Gameplay
{
    public class SpriteEffectMathTests
    {
        private const float Tolerance = 1e-5f;

        [TestCase(-1f, 0.5f)]
        [TestCase(0f, 0.5f)]
        [TestCase(1f, 2f)] // halfway in time is 75% of the way: ease-out
        [TestCase(2f, 2.5f)]
        [TestCase(5f, 2.5f)]
        public void Scale_EasesOutFromStartToEnd(float elapsed, float expected)
        {
            Assert.AreEqual(expected, SpriteEffectMath.Scale(elapsed, 2f, 0.5f, 2.5f), Tolerance);
        }

        [TestCase(0f, 1f)]
        [TestCase(2.9f, 1f)]
        [TestCase(3f, 1f)]
        [TestCase(4f, 0.5f)]
        [TestCase(5f, 0f)]
        [TestCase(9f, 0f)]
        public void Alpha_HoldsThenFades(float elapsed, float expected)
        {
            Assert.AreEqual(expected, SpriteEffectMath.Alpha(elapsed, 3f, 2f), Tolerance);
        }

        [Test]
        public void ZeroDurations_GiveEndValues_NotNaN()
        {
            Assert.AreEqual(2f, SpriteEffectMath.Scale(0f, 0f, 1f, 2f), Tolerance);
            Assert.AreEqual(0f, SpriteEffectMath.Alpha(0f, 0f, 0f), Tolerance);
        }
    }
}
