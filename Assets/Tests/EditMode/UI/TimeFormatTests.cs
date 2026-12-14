using Game.UI.Common;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class TimeFormatTests
    {
        [TestCase(0f, "0:00")]
        [TestCase(5f, "0:05")]
        [TestCase(59.99f, "0:59")]
        [TestCase(60f, "1:00")]
        [TestCase(75.9f, "1:15")]
        [TestCase(3600f, "60:00")]
        [TestCase(-3f, "0:00")]
        [TestCase(float.NaN, "0:00")]
        public void MinutesSeconds_Formats(float seconds, string expected)
        {
            Assert.AreEqual(expected, TimeFormat.MinutesSeconds(seconds));
        }
    }
}
