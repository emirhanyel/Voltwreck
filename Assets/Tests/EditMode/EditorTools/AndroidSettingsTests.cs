using Game.Editor;
using NUnit.Framework;

namespace Game.Tests.EditMode.EditorTools
{
    /// <summary>The release version. Only the rules: running the menu would change the project's settings.</summary>
    public class AndroidSettingsTests
    {
        [Test]
        public void Version_IsTheCurrentRelease()
        {
            Assert.AreEqual("0.4.0", AndroidSettingsMenu.Version);
            Assert.AreEqual(5, AndroidSettingsMenu.MinVersionCode);
        }

        [TestCase(1, 5)]
        [TestCase(4, 5)]
        [TestCase(5, 5)]
        [TestCase(9, 9)]
        public void VersionCode_IsRaisedToTheMinimum_ButNeverLowered(int current, int expected)
        {
            Assert.AreEqual(expected, AndroidSettingsMenu.NextVersionCode(current));
        }
    }
}
