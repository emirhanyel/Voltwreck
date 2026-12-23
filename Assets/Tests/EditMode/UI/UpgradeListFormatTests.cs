using Game.Core.Events;
using Game.UI.Results;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.UI
{
    public class UpgradeListFormatTests
    {
        private static UpgradeInfo Upgrade(string name, int stacks)
        {
            return new UpgradeInfo(name, name, string.Empty, null, Color.white, stacks, 3);
        }

        [Test]
        public void OneLine_WithoutUpgrades_IsEmpty()
        {
            Assert.AreEqual(string.Empty, UpgradeListFormat.OneLine(default(RunSummary).Upgrades));
        }

        [Test]
        public void OneLine_ShowsStacksOnlyAboveOne()
        {
            var upgrades = new[] { Upgrade("Rapid Fire", 2), Upgrade("Armor Plating", 1) };

            Assert.AreEqual("Rapid Fire x2, Armor Plating", UpgradeListFormat.OneLine(upgrades));
        }
    }
}
