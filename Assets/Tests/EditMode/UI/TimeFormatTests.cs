using Game.UI.Common;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class TimeFormatTests
    {
        [TestCase(0, "0:00.0")]
        [TestCase(5, "0:00.5")]
        [TestCase(599, "0:59.9")]
        [TestCase(600, "1:00.0")]
        [TestCase(2212, "3:41.2")]
        [TestCase(36005, "60:00.5")]
        [TestCase(-3, "0:00.0")]
        public void MinutesSecondsTenths_Formats(int tenths, string expected)
        {
            Assert.AreEqual(expected, TimeFormat.MinutesSecondsTenths(tenths));
        }
    }
}
