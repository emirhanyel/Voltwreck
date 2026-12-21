using Game.Gameplay.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    public class ChargerBrainTests
    {
        private const float Range = 5f;
        private const float WindUp = 0.6f;
        private const float Dash = 0.45f;
        private const float Recover = 1f;
        private const float Grace = 1f;
        private const float Tolerance = 1e-4f;

        private static readonly Vector2 InRange = new Vector2(3f, 0f);
        private static readonly Vector2 OutOfRange = new Vector2(10f, 0f);

        private static ChargerBrain Create() => new ChargerBrain(Range, WindUp, Dash, Recover, Grace);

        /// <summary>A brain that just entered WindUp, aimed at <paramref name="toTarget"/>.</summary>
        private static ChargerBrain InWindUp(Vector2 toTarget)
        {
            var brain = Create();
            brain.Tick(Grace, toTarget, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp), "setup");
            return brain;
        }

        private static ChargerBrain InDash()
        {
            var brain = InWindUp(InRange);
            brain.Tick(WindUp, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash), "setup");
            return brain;
        }

        private static ChargerBrain InRecover()
        {
            var brain = InDash();
            brain.Tick(Dash, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Recover), "setup");
            return brain;
        }

        [Test]
        public void New_IsApproachingWithNoTelegraph()
        {
            var brain = Create();

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
            Assert.That(brain.WindUpProgress, Is.EqualTo(0f));
            Assert.That(brain.TelegraphProgress, Is.EqualTo(0f));
            Assert.That(brain.DashDirection, Is.EqualTo(ChargerBrain.DefaultDirection));
        }

        [Test]
        public void DuringGrace_InRange_KeepsApproaching()
        {
            var brain = Create();

            for (int i = 0; i < 18; i++)
            {
                brain.Tick(0.05f, InRange, false); // 0.9 s
            }

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
        }

        [Test]
        public void AfterGrace_OutOfRange_KeepsApproaching()
        {
            var brain = Create();

            brain.Tick(Grace, OutOfRange, false);
            brain.Tick(5f, OutOfRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
        }

        [Test]
        public void AfterGrace_TargetComesInRange_StartsWindUp()
        {
            var brain = Create();
            brain.Tick(3f, OutOfRange, false);

            brain.Tick(0.01f, InRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
        }

        [TestCase(5f, true)]
        [TestCase(4.99f, true)]
        [TestCase(5.01f, false)]
        public void TriggerRange_IsInclusive(float distance, bool triggers)
        {
            var brain = Create();

            brain.Tick(Grace, new Vector2(0f, distance), false);

            Assert.That(brain.Phase == ChargerPhase.WindUp, Is.EqualTo(triggers));
        }

        [Test]
        public void WindUp_LocksNormalizedDirectionTowardTargetAtStart()
        {
            var brain = InWindUp(new Vector2(0f, 4f));

            Assert.That(brain.DashDirection.x, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(brain.DashDirection.y, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void LockedDirection_DoesNotFollowTheTargetDuringWindUpAndDash()
        {
            var brain = InWindUp(new Vector2(3f, 0f));
            Vector2 locked = brain.DashDirection;

            brain.Tick(WindUp * 0.5f, new Vector2(0f, -3f), false);
            Assert.That(brain.DashDirection, Is.EqualTo(locked));

            brain.Tick(WindUp, new Vector2(-3f, 0f), false); // -> Dash
            brain.Tick(Dash * 0.5f, new Vector2(0f, 3f), false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));
            Assert.That(brain.DashDirection, Is.EqualTo(locked));
        }

        [Test]
        public void TargetOnTopOfCharger_KeepsDefaultDirection()
        {
            var brain = InWindUp(Vector2.zero);

            Assert.That(brain.DashDirection, Is.EqualTo(ChargerBrain.DefaultDirection));
        }

        [Test]
        public void NextWindUp_LocksANewDirection()
        {
            var brain = InRecover();
            brain.Tick(Recover, InRange, false); // -> Approach

            brain.Tick(0.01f, new Vector2(0f, -2f), false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
            Assert.That(brain.DashDirection.y, Is.EqualTo(-1f).Within(Tolerance));
        }

        [Test]
        public void WindUp_IsCommitted_EvenIfTargetLeavesRange()
        {
            var brain = InWindUp(InRange);

            brain.Tick(WindUp, OutOfRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));
        }

        [Test]
        public void WindUp_EndsInDashAfterItsDuration()
        {
            var brain = InWindUp(InRange);

            brain.Tick(WindUp - 0.02f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));

            brain.Tick(0.04f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));
        }

        [Test]
        public void WindUpProgress_GoesFromZeroToOne()
        {
            var brain = InWindUp(InRange);
            Assert.That(brain.WindUpProgress, Is.EqualTo(0f).Within(Tolerance));

            brain.Tick(WindUp * 0.5f, InRange, false);
            Assert.That(brain.WindUpProgress, Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(brain.TelegraphProgress, Is.EqualTo(0.5f).Within(Tolerance));
        }

        [Test]
        public void TelegraphProgress_IsFullDuringDashAndZeroInRecover()
        {
            var brain = InDash();
            Assert.That(brain.WindUpProgress, Is.EqualTo(0f));
            Assert.That(brain.TelegraphProgress, Is.EqualTo(1f));

            brain.Tick(Dash, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Recover));
            Assert.That(brain.TelegraphProgress, Is.EqualTo(0f));
        }

        [Test]
        public void Dash_EndsAfterItsDuration()
        {
            var brain = InDash();

            brain.Tick(Dash - 0.02f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));

            brain.Tick(0.04f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Recover));
        }

        [Test]
        public void Dash_EndsEarlyWhenInterrupted()
        {
            var brain = InDash();

            brain.Tick(0.01f, InRange, true);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Recover));
        }

        [Test]
        public void Interrupted_IsIgnoredOutsideTheDash()
        {
            var brain = Create();
            brain.Tick(Grace, InRange, true);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp), "Approach ignores it");

            brain.Tick(0.01f, InRange, true);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp), "WindUp ignores it");
        }

        [Test]
        public void InterruptedDash_StillRecoversForTheFullDuration()
        {
            var brain = InDash();
            brain.Tick(0.01f, InRange, true);

            brain.Tick(Recover - 0.02f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Recover));

            brain.Tick(0.04f, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
        }

        [Test]
        public void AfterRecover_InRange_CanWindUpAgainWithoutGrace()
        {
            var brain = InRecover();
            brain.Tick(Recover, InRange, false);
            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));

            brain.Tick(0.01f, InRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
        }

        [Test]
        public void SustainedInRange_FullCycleTiming()
        {
            var brain = Create();
            const float step = 0.01f;
            int dashes = 0;
            ChargerPhase previous = brain.Phase;

            // Cycle: grace 1 -> windUp 0.6 -> dash 0.45 -> recover 1 -> approach (1 tick) -> ...
            // Dash starts ≈ 1.6 and ≈ 1.6 + 2.06 = 3.66; the next one would start ≈ 5.72.
            for (float t = 0f; t < 5.5f; t += step)
            {
                brain.Tick(step, InRange, false);
                if (brain.Phase == ChargerPhase.Dash && previous != ChargerPhase.Dash)
                {
                    dashes++;
                }

                previous = brain.Phase;
            }

            Assert.That(dashes, Is.EqualTo(2));
        }

        [Test]
        public void HugeTick_ChangesPhaseAtMostOnce()
        {
            var brain = InWindUp(InRange);

            brain.Tick(100f, InRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));
        }

        [Test]
        public void Reset_FromEveryPhase_BackToApproachWithGrace()
        {
            ChargerBrain[] brains = { InWindUp(new Vector2(0f, 3f)), InDash(), InRecover() };

            foreach (ChargerBrain brain in brains)
            {
                brain.Reset();

                Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
                Assert.That(brain.TelegraphProgress, Is.EqualTo(0f));
                Assert.That(brain.DashDirection, Is.EqualTo(ChargerBrain.DefaultDirection));

                brain.Tick(Grace - 0.1f, InRange, false);
                Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach), "Grace applies again after a reset.");

                brain.Tick(0.2f, InRange, false);
                Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
            }
        }

        [Test]
        public void ZeroGrace_CanWindUpOnTheFirstTick()
        {
            var brain = new ChargerBrain(Range, WindUp, Dash, Recover, 0f);

            brain.Tick(0.01f, InRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
        }

        [Test]
        public void ZeroWindUp_DashesOnTheNextTick()
        {
            var brain = new ChargerBrain(Range, 0f, Dash, Recover, Grace);
            brain.Tick(Grace, InRange, false);
            Assert.That(brain.WindUpProgress, Is.EqualTo(0f));

            brain.Tick(0.01f, InRange, false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash));
        }

        [Test]
        public void DashPathBlocked_InRange_DoesNotWindUp()
        {
            var brain = Create();

            brain.Tick(Grace, InRange, false, dashPathClear: false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Approach));
            Assert.That(brain.TelegraphProgress, Is.EqualTo(0f));
        }

        [Test]
        public void DashPathClearsAgain_WindsUpRightAway()
        {
            var brain = Create();
            brain.Tick(Grace, InRange, false, dashPathClear: false);

            brain.Tick(0.01f, InRange, false, dashPathClear: true);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.WindUp));
        }

        [Test]
        public void DashPathBlockedDuringWindUp_StillDashes()
        {
            var brain = InWindUp(InRange);

            brain.Tick(WindUp, InRange, false, dashPathClear: false);

            Assert.That(brain.Phase, Is.EqualTo(ChargerPhase.Dash), "a started wind-up is a promise");
        }
    }
}
