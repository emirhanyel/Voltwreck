using Game.Core.Events;
using Game.UI.Records;
using NUnit.Framework;

namespace Game.Tests.EditMode.UI
{
    public class RecordTextTests
    {
        [Test]
        public void WithoutARecord_IsEmpty()
        {
            Assert.AreEqual(string.Empty, RecordText.Of(default, RecordKind.Score, "BEST "));
            Assert.AreEqual(string.Empty, RecordText.Of(new RunRecords(10, 0), RecordKind.Time, "BEST "));
        }

        [Test]
        public void ARecord_IsShownWithItsPrefix()
        {
            var records = new RunRecords(1250, 2212);

            Assert.AreEqual("BEST 1,250", RecordText.Of(records, RecordKind.Score, "BEST "));
            Assert.AreEqual("BEST TIME 3:41.2", RecordText.Of(records, RecordKind.Time, "BEST TIME "));
        }

        [Test]
        public void ANewBest_IsAnnounced_OnlyForItsKind()
        {
            var records = new RunRecords(1250, 2212, isNewBestTime: true);

            Assert.AreEqual("BEST 1,250", RecordText.Of(records, RecordKind.Score, "BEST "));
            Assert.AreEqual("NEW BEST!", RecordText.Of(records, RecordKind.Time, "BEST "));
        }
    }
}
