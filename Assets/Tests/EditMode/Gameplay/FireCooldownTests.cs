using Game.Gameplay.Weapons;
using NUnit.Framework;

namespace Game.Tests.EditMode.Gameplay
{
    public class FireCooldownTests
    {
        private const float Frame = 1f / 60f;

        // Simulates holding (or not) the trigger for a number of equal frames; returns total shots.
        private static int Run(FireCooldown cooldown, int frames, float deltaTime, bool held, float rate)
        {
            int total = 0;
            for (int i = 0; i < frames; i++)
            {
                total += cooldown.Tick(deltaTime, held, rate);
            }

            return total;
        }

        [Test]
        public void Tick_FirstPress_FiresImmediately()
        {
            var cooldown = new FireCooldown();

            Assert.That(cooldown.Tick(Frame, true, 5f), Is.EqualTo(1));
        }

        [Test]
        public void Tick_NotHeld_NeverFires()
        {
            var cooldown = new FireCooldown();

            Assert.That(Run(cooldown, 120, Frame, false, 10f), Is.EqualTo(0));
        }

        // Holding for time T at rate R fires floor(T * R) + 1 shots (one right away, then one per interval).
        // The durations below keep T * R away from whole numbers so float rounding can't flip the count.

        [Test]
        public void Tick_HeldAlmostOneSecond_FiresAtRate()
        {
            var cooldown = new FireCooldown();

            // 55 frames ~ 0.917 s at 5 shots/s: shots at t = 0, 0.2, 0.4, 0.6, 0.8.
            Assert.That(Run(cooldown, 55, Frame, true, 5f), Is.EqualTo(5));
        }

        [Test]
        public void Tick_LowFramerate_SameTotalAsHighFramerate()
        {
            const float Rate = 25.5f; // 1 s * 25.5 -> 26 shots

            int lowFps = Run(new FireCooldown(), 10, 0.1f, true, Rate);       // ~2.5 shots per frame
            int highFps = Run(new FireCooldown(), 600, 1f / 600f, true, Rate);

            Assert.That(lowFps, Is.EqualTo(26));
            Assert.That(highFps, Is.EqualTo(26));
        }

        [Test]
        public void Tick_SecondShot_WaitsForInterval()
        {
            var cooldown = new FireCooldown();
            cooldown.Tick(Frame, true, 2f);

            // Interval 0.5 s: nothing during the next 0.4 s.
            Assert.That(Run(cooldown, 24, Frame, true, 2f), Is.EqualTo(0));
        }

        [Test]
        public void Tick_IdleForLong_DoesNotBankShots()
        {
            var cooldown = new FireCooldown();
            Run(cooldown, 600, Frame, false, 10f);

            Assert.That(cooldown.Tick(Frame, true, 10f), Is.EqualTo(1));
        }

        [Test]
        public void Tick_RepressBeforeCooldownEnds_Waits()
        {
            var cooldown = new FireCooldown();
            cooldown.Tick(Frame, true, 1f);
            cooldown.Tick(Frame, false, 1f);

            // Re-pressing 2 frames after a shot at 1 shot/s must not fire again (no tap-to-bypass).
            Assert.That(cooldown.Tick(Frame, true, 1f), Is.EqualTo(0));
        }

        [TestCase(0f)]
        [TestCase(-3f)]
        public void Tick_NonPositiveRate_NeverFires(float rate)
        {
            var cooldown = new FireCooldown();

            Assert.That(Run(cooldown, 60, Frame, true, rate), Is.EqualTo(0));
        }

        [Test]
        public void Tick_HugeDelta_IsCapped()
        {
            var cooldown = new FireCooldown();

            int shots = cooldown.Tick(10f, true, 100f);

            Assert.That(shots, Is.GreaterThan(1));
            Assert.That(shots, Is.LessThanOrEqualTo(8));
            // The backlog is dropped, not carried to the next frame.
            Assert.That(cooldown.Tick(Frame / 10f, true, 100f), Is.EqualTo(0));
        }

        [Test]
        public void Tick_RateIncreasesWhileHeld_UsesNewRate()
        {
            // 0.25 s frames and rates 2 / 4 are exact in binary floats.
            var cooldown = new FireCooldown();
            Assert.That(cooldown.Tick(0.25f, true, 2f), Is.EqualTo(1));

            // At 2 shots/s the next second would give 2 shots; at 4 shots/s it gives one per frame.
            Assert.That(Run(cooldown, 4, 0.25f, true, 4f), Is.EqualTo(4));
        }

        [Test]
        public void Reset_MakesReadyImmediately()
        {
            var cooldown = new FireCooldown();
            cooldown.Tick(Frame, true, 0.5f);

            cooldown.Reset();

            Assert.That(cooldown.Tick(Frame, true, 0.5f), Is.EqualTo(1));
        }
    }
}
