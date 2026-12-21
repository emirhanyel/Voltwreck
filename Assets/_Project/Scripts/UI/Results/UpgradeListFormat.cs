using System.Collections.Generic;
using System.Text;
using Game.Core.Events;

namespace Game.UI.Results
{
    /// <summary>Formats the upgrades of a run as one line.</summary>
    public static class UpgradeListFormat
    {
        private const string Separator = ", ";

        /// <summary>
        /// "Rapid Fire x2, Armor Plating", in the order given; empty without upgrades. Allocates: once per run.
        /// </summary>
        public static string OneLine(IReadOnlyList<UpgradeInfo> upgrades)
        {
            var text = new StringBuilder();
            for (int i = 0; i < upgrades.Count; i++)
            {
                if (i > 0)
                {
                    text.Append(Separator);
                }

                text.Append(upgrades[i].Name);
                if (upgrades[i].Stacks > 1)
                {
                    text.Append(" x").Append(upgrades[i].Stacks);
                }
            }

            return text.ToString();
        }
    }
}
