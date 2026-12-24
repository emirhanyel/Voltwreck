using Game.Core.Events;
using Game.UI.Common;

namespace Game.UI.Records
{
    /// <summary>Formats the player's records for display. Allocates: for the menu and the result screens.</summary>
    public static class RecordText
    {
        /// <summary>Shown instead of a record that the last run set.</summary>
        public const string NewBest = "NEW BEST!";

        /// <summary>"BEST 1,250", <see cref="NewBest"/> if the last run beat it, or empty without a record.</summary>
        /// <param name="records">The records.</param>
        /// <param name="kind">Which one.</param>
        /// <param name="prefix">Text before the value, e.g. "BEST ".</param>
        public static string Of(RunRecords records, RecordKind kind, string prefix)
        {
            if (IsNew(records, kind))
            {
                return NewBest;
            }

            if (kind == RecordKind.Time)
            {
                return records.HasTime ? prefix + TimeFormat.MinutesSecondsTenths(records.BestTimeTenths) : string.Empty;
            }

            return records.HasScore ? prefix + NumberFormat.Grouped(records.BestScore) : string.Empty;
        }

        /// <summary>Whether the last run beat this record.</summary>
        public static bool IsNew(RunRecords records, RecordKind kind)
        {
            return kind == RecordKind.Time ? records.IsNewBestTime : records.IsNewBestScore;
        }
    }
}
