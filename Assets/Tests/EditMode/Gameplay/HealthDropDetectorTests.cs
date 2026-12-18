using Game.Core.Events;
using Game.Gameplay.Effects;
using NUnit.Framework;

namespace Game.Tests.EditMode.Gameplay
{
    public class HealthDropDetectorTests
    {
        private HealthDropDetector _detector;

        [SetUp]
        public void SetUp()
        {
            _detector = new HealthDropDetector();
        }

        [Test]
        public void FirstValue_IsNotDamage()
        {
            Assert.IsFalse(_detector.Observe(new HealthInfo(50f, 100f)));
        }

        [Test]
        public void Drop_IsDamage_EachTime()
        {
            _detector.Observe(new HealthInfo(100f, 100f));
            Assert.IsTrue(_detector.Observe(new HealthInfo(90f, 100f)));
            Assert.IsTrue(_detector.Observe(new HealthInfo(0f, 100f)));
        }

        [Test]
        public void HealOrNoChange_IsNotDamage()
        {
            _detector.Observe(new HealthInfo(50f, 100f));
            Assert.IsFalse(_detector.Observe(new HealthInfo(50f, 100f)));
            Assert.IsFalse(_detector.Observe(new HealthInfo(70f, 100f)));
        }

        [Test]
        public void ClampByLowerMax_IsNotDamage()
        {
            _detector.Observe(new HealthInfo(100f, 100f));
            Assert.IsFalse(_detector.Observe(new HealthInfo(80f, 80f)));
        }
    }
}
