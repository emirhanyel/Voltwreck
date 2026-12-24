using Game.Core.Audio;
using Game.Core.Events;
using NUnit.Framework;

namespace Game.Tests.EditMode.Core
{
    public class SavedDataPayloadTests
    {
        [TestCase(0f, 0f)]
        [TestCase(0.5f, 0.25f)]
        [TestCase(1f, 1f)]
        [TestCase(-0.5f, 0f)]
        [TestCase(3f, 1f)]
        [TestCase(float.NaN, 0f)]
        public void VolumeCurve_SquaresTheSlider(float slider, float expected)
        {
            Assert.AreEqual(expected, VolumeCurve.ToLevel(slider));
        }

        [Test]
        public void Levels_UseTheCurve_WhileTheVolumesStayLinear()
        {
            var settings = new AudioSettingsInfo(true, 0.5f, true, 0.2f);

            Assert.AreEqual(0.5f, settings.MusicVolume);
            Assert.AreEqual(0.25f, settings.MusicLevel);
            Assert.AreEqual(0.2f, settings.SfxVolume);
            Assert.AreEqual(0.04f, settings.SfxLevel, 1e-6f);
        }

        [Test]
        public void Off_IsSilent_AndKeepsTheVolume()
        {
            var settings = new AudioSettingsInfo(false, 0.5f, false, 1f);

            Assert.AreEqual(0f, settings.MusicLevel);
            Assert.AreEqual(0f, settings.SfxLevel);
            Assert.AreEqual(0.5f, settings.MusicVolume);
            Assert.AreEqual(1f, settings.SfxVolume);
        }

        [TestCase(0f, 0)]
        [TestCase(75.25f, 752)]
        [TestCase(75.99f, 759)]
        [TestCase(0.05f, 0)]
        [TestCase(-3f, 0)]
        [TestCase(float.NaN, 0)]
        public void RunTime_InTenths_IsRoundedDown(float seconds, int expected)
        {
            Assert.AreEqual(expected, new RunSummary(0, 0, seconds, true, default, default).DurationTenths);
        }
    }
}
