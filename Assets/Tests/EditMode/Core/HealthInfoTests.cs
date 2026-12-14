using Game.Core.Events;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class HealthInfoTests
    {
        [TestCase(50f, 100f, 0.5f)]
        [TestCase(100f, 100f, 1f)]
        [TestCase(0f, 100f, 0f)]
        [TestCase(150f, 100f, 1f)]
        [TestCase(-10f, 100f, 0f)]
        public void Normalized_IsClampedRatio(float current, float max, float expected)
        {
            Assert.AreEqual(expected, new HealthInfo(current, max).Normalized, 1e-5f);
        }

        [TestCase(0f)]
        [TestCase(-5f)]
        [TestCase(float.NaN)]
        public void Normalized_WithNonPositiveMax_IsZero(float max)
        {
            Assert.AreEqual(0f, new HealthInfo(10f, max).Normalized);
        }

        [Test]
        public void Constructor_StoresValues()
        {
            var info = new HealthInfo(30f, 80f);

            Assert.AreEqual(30f, info.Current);
            Assert.AreEqual(80f, info.Max);
        }
    }
}
