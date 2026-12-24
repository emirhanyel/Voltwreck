using Game.Services.Audio;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Game.Tests.EditMode.Services.Audio
{
    /// <summary>The pure rules: requests per frame, limits per sound, and when audio may run.</summary>
    public class SoundRulesTests
    {
        private static SoundLimiter CreateLimiter(float interval, int voices)
        {
            var table = new SoundEntry[SoundLibrarySO.SoundCount];
            table[(int)SoundId.Hit] = new SoundEntry(SoundId.Hit, 1f, 1f, 1f, interval, voices);
            table[(int)SoundId.Explosion] = new SoundEntry(SoundId.Explosion, 1f, 1f, 1f, interval, voices);
            return new SoundLimiter(table);
        }

        [Test]
        public void Requests_BossExplosionReplacesTheNormalOne_InAnyOrder([Values] bool bossFirst)
        {
            var requests = new SoundRequests();
            requests.Add(bossFirst ? SoundId.BossExplosion : SoundId.Explosion);
            requests.Add(bossFirst ? SoundId.Explosion : SoundId.BossExplosion);

            Assert.IsTrue(requests.Contains(SoundId.BossExplosion));
            Assert.IsFalse(requests.Contains(SoundId.Explosion));

            requests.Clear();
            requests.Add(SoundId.Explosion);
            Assert.IsTrue(requests.Contains(SoundId.Explosion), "the next frame is normal again");
            Assert.IsFalse(requests.Contains(SoundId.BossExplosion));
        }

        [Test]
        public void Limiter_MinInterval_CountsFromTheLastSoundThatStarted()
        {
            SoundLimiter limiter = CreateLimiter(0.1f, 10);

            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 0));
            Assert.IsFalse(limiter.TryStart(SoundId.Hit, 0.06));
            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 0.11), "the refused one must not delay it");
        }

        [Test]
        public void Limiter_VoiceLimit_FreesUpOnRelease()
        {
            SoundLimiter limiter = CreateLimiter(0f, 2);

            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 0));
            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 1));
            Assert.IsFalse(limiter.TryStart(SoundId.Hit, 2));

            limiter.Release(SoundId.Hit);
            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 3));
            Assert.AreEqual(2, limiter.VoicesOf(SoundId.Hit));
        }

        [Test]
        public void Limiter_SoundsAreIndependent_AndUnknownOnesAreRefused()
        {
            SoundLimiter limiter = CreateLimiter(1f, 1);

            Assert.IsTrue(limiter.TryStart(SoundId.Hit, 0));
            Assert.IsTrue(limiter.TryStart(SoundId.Explosion, 0));
            Assert.IsFalse(limiter.TryStart(SoundId.Victory, 0));

            limiter.Release(SoundId.Victory); // must not go below zero
            Assert.AreEqual(0, limiter.VoicesOf(SoundId.Victory));
        }

        [Test]
        public void RequestsAndLimiter_DontAllocate()
        {
            SoundLimiter limiter = CreateLimiter(0f, 4);
            var requests = new SoundRequests();
            void Frame()
            {
                requests.Add(SoundId.Hit);
                if (requests.Contains(SoundId.Hit) && limiter.TryStart(SoundId.Hit, 0))
                {
                    limiter.Release(SoundId.Hit);
                }

                requests.Clear();
            }

            Frame(); // compile it first
            TestDelegate frame = Frame;
            Assert.That(frame, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void Gate_Android_NeedsFocusAndForeground_ButNoInput()
        {
            var gate = new AudioGate(AudioGate.NeedsInput(RuntimePlatform.Android));
            Assert.IsTrue(gate.IsOpen);

            gate.SetFocus(false);
            gate.SetPaused(true);
            Assert.IsFalse(gate.IsOpen);
            Assert.IsFalse(gate.IsWaitingForInput);

            gate.SetFocus(true);
            Assert.IsFalse(gate.IsOpen, "still in the background");
            gate.SetPaused(false);
            Assert.IsTrue(gate.IsOpen);

            gate.SetFocus(false);
            gate.RegisterInput();
            Assert.IsFalse(gate.IsOpen, "a tap says nothing here");
        }

        [Test]
        public void Gate_WebGl_WaitsForTheFirstInput_Once()
        {
            var gate = new AudioGate(AudioGate.NeedsInput(RuntimePlatform.WebGLPlayer));
            gate.SetFocus(true);
            Assert.IsFalse(gate.IsOpen);
            Assert.IsTrue(gate.IsWaitingForInput);

            gate.RegisterInput();
            Assert.IsTrue(gate.IsOpen);
            Assert.IsFalse(gate.IsWaitingForInput);

            gate.SetFocus(false);
            Assert.IsFalse(gate.IsOpen);
            gate.SetFocus(true);
            Assert.IsTrue(gate.IsOpen, "no second tap needed");
        }

        [Test]
        public void Gate_WebGl_ATapAlsoProvesTheFocus()
        {
            var gate = new AudioGate(true);
            gate.SetFocus(false);

            gate.RegisterInput();

            Assert.IsTrue(gate.IsOpen);
        }
    }
}
