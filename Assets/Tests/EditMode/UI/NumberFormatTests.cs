using System;
using Game.UI.Common;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class NumberFormatTests
    {
        [TestCase(0, "0")]
        [TestCase(7, "7")]
        [TestCase(999, "999")]
        [TestCase(1000, "1,000")]
        [TestCase(1250, "1,250")]
        [TestCase(1000005, "1,000,005")]
        [TestCase(-1234, "-1,234")]
        [TestCase(int.MaxValue, "2,147,483,647")]
        [TestCase(int.MinValue, "-2,147,483,648")]
        public void WriteGrouped_WritesSeparators(int value, string expected)
        {
            var buffer = new char[NumberFormat.MaxLength];

            int length = NumberFormat.WriteGrouped(value, buffer);

            Assert.AreEqual(expected, new string(buffer, 0, length));
        }

        [Test]
        public void WriteGrouped_BufferTooSmall_Throws()
        {
            Assert.Throws<ArgumentException>(() => NumberFormat.WriteGrouped(1, new char[3]));
            Assert.Throws<ArgumentException>(() => NumberFormat.WriteGrouped(1, null));
        }
    }
}
