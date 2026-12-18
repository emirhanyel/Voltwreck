using Game.Services.Performance;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Services
{
    public class FrameRatePolicyTests
    {
        [TestCase(RuntimePlatform.Android)]
        [TestCase(RuntimePlatform.IPhonePlayer)]
        public void NativeMobile_Targets60(RuntimePlatform platform)
        {
            Assert.IsTrue(FrameRatePolicy.TryGetTarget(platform, out int frameRate));
            Assert.AreEqual(60, frameRate);
        }

        [TestCase(RuntimePlatform.WebGLPlayer)]
        [TestCase(RuntimePlatform.WindowsPlayer)]
        [TestCase(RuntimePlatform.WindowsEditor)]
        public void OtherPlatforms_AreLeftAlone(RuntimePlatform platform)
        {
            Assert.IsFalse(FrameRatePolicy.TryGetTarget(platform, out int frameRate));
            Assert.AreEqual(0, frameRate);
        }
    }
}
