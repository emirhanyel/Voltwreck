using Game.UI.Hud;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class HudRulesTests
    {
        private const int Segments = 10;
        private const float Tolerance = 1e-4f;

        [TestCase(1f, 10)]
        [TestCase(0.95f, 10)]
        [TestCase(0.9f, 9)]
        [TestCase(0.7f, 7)]
        [TestCase(0.3f, 3)]
        [TestCase(0.000001f, 1)] // still alive
        [TestCase(0f, 0)]
        [TestCase(-1f, 0)]
        [TestCase(2f, 10)]
        [TestCase(float.NaN, 0)]
        public void FilledCount_RoundsUp(float normalized, int expected)
        {
            Assert.AreEqual(expected, HealthSegments.FilledCount(normalized, Segments));
        }

        [TestCase(1f, HealthTone.Healthy)]
        [TestCase(0.51f, HealthTone.Healthy)]
        [TestCase(0.5f, HealthTone.Warning)]
        [TestCase(0.26f, HealthTone.Warning)]
        [TestCase(0.25f, HealthTone.Critical)]
        [TestCase(0f, HealthTone.Critical)]
        public void Tone_ChangesAtHalfAndQuarter(float normalized, HealthTone expected)
        {
            Assert.AreEqual(expected, HealthSegments.Tone(normalized));
        }

        [TestCase(0, 0, false)]
        [TestCase(0, 1, true)]
        [TestCase(1, 1, false)]
        [TestCase(4, 5, true)]
        public void WavePip_IsFilledOnceItsWaveStarted(int index, int wave, bool expected)
        {
            Assert.AreEqual(expected, WavePips.IsReached(index, wave));
        }

        private static DamageTrail CreateTrail(int filled)
        {
            var trail = new DamageTrail(hold: 0.2f, fadeOut: 0.4f);
            trail.SetFilled(filled);
            return trail;
        }

        private static void AssertRange(DamageTrail trail, int start, int end)
        {
            Assert.AreEqual(start, trail.Start, "start");
            Assert.AreEqual(end, trail.End, "end");
        }

        [Test]
        public void Trail_FirstValue_ShowsNothing()
        {
            DamageTrail trail = CreateTrail(7);

            Assert.IsFalse(trail.IsActive);
            Assert.AreEqual(0f, trail.Alpha);
        }

        [Test]
        public void Trail_CoversTheLostSegments_HoldsFadesAndEnds()
        {
            DamageTrail trail = CreateTrail(10);

            trail.SetFilled(7);
            AssertRange(trail, 7, 10);
            Assert.AreEqual(1f, trail.Alpha, Tolerance);

            trail.Tick(0.2f);
            Assert.AreEqual(1f, trail.Alpha, Tolerance);
            trail.Tick(0.2f);
            Assert.AreEqual(0.5f, trail.Alpha, Tolerance);
            trail.Tick(0.25f);
            Assert.IsFalse(trail.IsActive);
            Assert.AreEqual(0f, trail.Alpha);
        }

        [Test]
        public void Trail_HitDuringTheFade_ExtendsAndRestarts()
        {
            DamageTrail trail = CreateTrail(10);
            trail.SetFilled(9);
            trail.Tick(0.4f);

            trail.SetFilled(8);

            AssertRange(trail, 8, 10);
            Assert.AreEqual(1f, trail.Alpha, Tolerance);
        }

        [Test]
        public void Trail_HitAfterItEnded_CoversOnlyTheNewLoss()
        {
            DamageTrail trail = CreateTrail(10);
            trail.SetFilled(9);
            trail.Tick(1f);

            trail.SetFilled(8);

            AssertRange(trail, 8, 9);
        }

        [Test]
        public void Trail_DamageWithinASegment_ShowsNothing()
        {
            DamageTrail trail = CreateTrail(9);

            trail.SetFilled(9);

            Assert.IsFalse(trail.IsActive);
        }

        [Test]
        public void Trail_Healing_ShrinksOrEndsIt()
        {
            DamageTrail trail = CreateTrail(10);
            trail.SetFilled(6);

            trail.SetFilled(8);
            AssertRange(trail, 8, 10);

            trail.SetFilled(10);
            Assert.IsFalse(trail.IsActive);
        }
    }
}
