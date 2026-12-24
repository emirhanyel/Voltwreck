using System;
using Game.Core.Events;

namespace Game.Services.Saving
{
    /// <summary>
    /// The player's records and the rules for beating them: any run can set the best score, only a won run the best
    /// time. A tie beats nothing.
    /// </summary>
    public sealed class RecordStore
    {
        private readonly ISaveStore _store;

        /// <summary>Creates the store.</summary>
        public RecordStore(ISaveStore store)
        {
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        /// <summary>Reads the saved records. Missing or invalid ones count as none.</summary>
        public RunRecords Load()
        {
            return new RunRecords(
                Math.Max(0, _store.GetInt(SaveKeys.BestScore, 0)),
                Math.Max(0, _store.GetInt(SaveKeys.BestTimeTenths, 0)));
        }

        /// <summary>Compares a finished run with the records. Writes to disk only if one changed.</summary>
        /// <returns>The records including this run, with the ones it beat marked as new.</returns>
        public RunRecords Submit(RunSummary run)
        {
            RunRecords old = Load();
            int tenths = run.DurationTenths;
            bool setsScore = run.Score > old.BestScore;
            bool setsTime = run.Won && tenths > 0 && (!old.HasTime || tenths < old.BestTimeTenths);
            if (setsScore)
            {
                _store.SetInt(SaveKeys.BestScore, run.Score);
            }

            if (setsTime)
            {
                _store.SetInt(SaveKeys.BestTimeTenths, tenths);
            }

            if (setsScore || setsTime)
            {
                _store.Save();
            }

            // The very first result is a record, but it didn't beat one.
            return new RunRecords(
                setsScore ? run.Score : old.BestScore,
                setsTime ? tenths : old.BestTimeTenths,
                setsScore && old.HasScore,
                setsTime && old.HasTime);
        }
    }
}
