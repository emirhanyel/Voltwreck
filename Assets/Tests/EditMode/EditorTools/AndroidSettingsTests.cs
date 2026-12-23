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
            Assert.AreEqual("0.3.0", AndroidSettingsMenu.Version);
            Assert.AreEqual(4, AndroidSettingsMenu.MinVersionCode);
        }

        [TestCase(1, 4)]
        [TestCase(3, 4)]
        [TestCase(4, 4)]
        [TestCase(9, 9)]
        public void VersionCode_IsRaisedToTheMinimum_ButNeverLowered(int current, int expected)
        {
            Assert.AreEqual(expected, AndroidSettingsMenu.NextVersionCode(current));
        }
    }
}
