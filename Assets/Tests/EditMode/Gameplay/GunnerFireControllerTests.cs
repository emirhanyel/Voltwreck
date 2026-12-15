using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class GunnerFireControllerTests
    {
        private const float Cooldown = 1.8f;
        private const float WindUp = 0.4f;
        private const float Grace = 1f;
        private const float Tolerance = 1e-4f;

        private static GunnerFireController Create() => new GunnerFireController(Cooldown, WindUp, Grace);

        /// <summary>Ticks in small steps; returns how many shots fired.</summary>
        private static int Run(GunnerFireController fire, float seconds, bool inRange, float step = 0.05f)
        {
            int shots = 0;
            for (float t = 0f; t < seconds - 1e-5f; t += step)
            {
                if (fire.Tick(step, inRange))
                {
                    shots++;
                }
            }

            return shots;
        }

        [Test]
        public void New_IsNotWindingUp()
        {
            var fire = Create();

            Assert.That(fire.IsWindingUp, Is.False);
            Assert.That(fire.WindUpProgress, Is.EqualTo(0f));
        }

        [Test]
        public void DuringSpawnGrace_NeverStartsWindUpOrFires()
        {
            var fire = Create();

            Assert.That(Run(fire, 0.8f, true), Is.Zero);
            Assert.That(fire.IsWindingUp, Is.False);
        }

        [Test]
        public void AfterGrace_InRange_StartsWindUp()
        {
            var fire = Create();

            Assert.That(fire.Tick(Grace, true), Is.False);
            Assert.That(fire.IsWindingUp, Is.True);
        }

        [Test]
        public void AfterGrace_OutOfRange_DoesNotWindUp()
        {
            var fire = Create();
            fire.Tick(Grace, false);

            Assert.That(fire.IsWindingUp, Is.False);
            Assert.That(fire.Tick(5f, false), Is.False);
        }

        [Test]
        public void ReadyAndOutOfRange_StartsAsSoonAsTargetComesInRange()
        {
            var fire = Create();
            fire.Tick(3f, false);

            fire.Tick(0.01f, true);

            Assert.That(fire.IsWindingUp, Is.True);
        }

        [Test]
        public void WindUp_FiresWhenItEnds()
        {
            var fire = Create();
            fire.Tick(Grace, true);

            Assert.That(fire.Tick(WindUp - 0.02f, true), Is.False);
            Assert.That(fire.Tick(0.04f, true), Is.True);
            Assert.That(fire.IsWindingUp, Is.False);
        }

        [Test]
        public void WindUpProgress_GoesFromZeroToOne()
        {
            var fire = Create();
            fire.Tick(Grace, true);
            Assert.That(fire.WindUpProgress, Is.EqualTo(0f).Within(Tolerance));

            fire.Tick(WindUp * 0.5f, true);
            Assert.That(fire.WindUpProgress, Is.EqualTo(0.5f).Within(Tolerance));

            fire.Tick(WindUp * 0.5f, true);
            Assert.That(fire.WindUpProgress, Is.EqualTo(0f), "Back to 0 once the shot fires.");
        }

        [Test]
        public void StartedWindUp_IsCommitted_EvenIfTargetLeavesRange()
        {
            var fire = Create();
            fire.Tick(Grace, true);

            Assert.That(fire.Tick(WindUp, false), Is.True);
        }

        [Test]
        public void AfterShot_WaitsCooldownBeforeNextWindUp()
        {
            var fire = Create();
            fire.Tick(Grace, true);
            fire.Tick(WindUp, true); // shot 1

            fire.Tick(Cooldown - 0.02f, true);
            Assert.That(fire.IsWindingUp, Is.False);

            fire.Tick(0.04f, true);
            Assert.That(fire.IsWindingUp, Is.True);
        }

        [Test]
        public void SustainedInRange_ShotsAreSpacedByCooldownPlusWindUp()
        {
            var fire = Create();
            // Grace 1 + wind-up 0.4 = first shot at 1.4; then every 1.8 + 0.4 = 2.2 s: 3.6, 5.8 (next 8.0).
            Assert.That(Run(fire, 6.9f, true), Is.EqualTo(3));
        }

        [Test]
        public void HugeTick_FiresAtMostOncePerTick()
        {
            var fire = Create();
            fire.Tick(Grace, true);

            Assert.That(fire.Tick(100f, true), Is.True);
            Assert.That(fire.IsWindingUp, Is.False);
        }

        [Test]
        public void Reset_CancelsWindUpAndRestartsGrace()
        {
            var fire = Create();
            fire.Tick(Grace, true);
            fire.Tick(WindUp * 0.5f, true);
            Assert.That(fire.IsWindingUp, Is.True);

            fire.Reset();

            Assert.That(fire.IsWindingUp, Is.False);
            Assert.That(fire.WindUpProgress, Is.EqualTo(0f));
            Assert.That(Run(fire, 0.8f, true), Is.Zero, "Grace applies again after a reset.");
        }

        [Test]
        public void Reset_AfterShot_ClearsCooldownBackToGrace()
        {
            var fire = Create();
            fire.Tick(Grace, true);
            fire.Tick(WindUp, true); // shot; cooldown 1.8 running

            fire.Reset();
            fire.Tick(Grace, true);

            Assert.That(fire.IsWindingUp, Is.True, "Only the grace period remains, not the old cooldown.");
        }

        [Test]
        public void ZeroWindUp_FiresOnTheTickItBecomesReady()
        {
            var fire = new GunnerFireController(Cooldown, 0f, Grace);

            Assert.That(fire.Tick(Grace, true), Is.True);
            Assert.That(fire.IsWindingUp, Is.False);
        }

        [Test]
        public void ZeroGrace_CanStartImmediately()
        {
            var fire = new GunnerFireController(Cooldown, WindUp, 0f);

            fire.Tick(0.01f, true);

            Assert.That(fire.IsWindingUp, Is.True);
        }

        [TestCase(8f, true)]
        [TestCase(7.99f, true)]
        [TestCase(8.01f, false)]
        public void IsInRange_IsInclusive(float distance, bool expected)
        {
            Assert.That(GunnerFireController.IsInRange(Vector2.zero, new Vector2(0f, distance), 8f), Is.EqualTo(expected));
        }
    }
}
