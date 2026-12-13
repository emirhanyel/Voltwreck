using Game.Core.Timing;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class CountdownTests
    {
        private const float Tolerance = 1e-5f;

        [Test]
        public void New_IsDone()
        {
            Assert.That(new Countdown().IsDone, Is.True);
        }

        [Test]
        public void Start_PositiveDuration_IsNotDone()
        {
            var countdown = new Countdown();
            countdown.Start(1f);

            Assert.That(countdown.IsDone, Is.False);
            Assert.That(countdown.Remaining, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void Tick_PartOfDuration_NotDone()
        {
            var countdown = new Countdown();
            countdown.Start(1f);

            bool done = countdown.Tick(0.4f);

            Assert.That(done, Is.False);
            Assert.That(countdown.Remaining, Is.EqualTo(0.6f).Within(Tolerance));
        }

        [Test]
        public void Tick_PastDuration_DoneAndClampedToZero()
        {
            var countdown = new Countdown();
            countdown.Start(1f);

            bool done = countdown.Tick(1.5f);

            Assert.That(done, Is.True);
            Assert.That(countdown.Remaining, Is.EqualTo(0f));
        }

        [Test]
        public void Tick_NegativeDelta_Ignored()
        {
            var countdown = new Countdown();
            countdown.Start(1f);

            countdown.Tick(-5f);

            Assert.That(countdown.Remaining, Is.EqualTo(1f).Within(Tolerance));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Start_NonPositiveDuration_IsDone(float duration)
        {
            var countdown = new Countdown();
            countdown.Start(duration);

            Assert.That(countdown.IsDone, Is.True);
            Assert.That(countdown.Remaining, Is.EqualTo(0f));
        }

        [Test]
        public void Start_AfterDone_Restarts()
        {
            var countdown = new Countdown();
            countdown.Start(0.5f);
            countdown.Tick(1f);

            countdown.Start(2f);

            Assert.That(countdown.IsDone, Is.False);
            Assert.That(countdown.Remaining, Is.EqualTo(2f).Within(Tolerance));
        }
    }
}
