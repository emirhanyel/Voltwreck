using System;
using System.Collections.Generic;

namespace Game.Services.Saving
{
    /// <summary>Every key the game saves. Renaming one loses the players' data.</summary>
    public static class SaveKeys
    {
        /// <summary>1 if music is on, 0 if off.</summary>
        public const string MusicOn = "voltwreck.audio.music_on";

        /// <summary>Music slider from 0 to 1.</summary>
        public const string MusicVolume = "voltwreck.audio.music_volume";

        /// <summary>1 if sound effects are on, 0 if off.</summary>
        public const string SfxOn = "voltwreck.audio.sfx_on";

        /// <summary>Sound slider from 0 to 1.</summary>
        public const string SfxVolume = "voltwreck.audio.sfx_volume";

        /// <summary>Highest score.</summary>
        public const string BestScore = "voltwreck.records.best_score";

        /// <summary>Fastest win in tenths of a second.</summary>
        public const string BestTimeTenths = "voltwreck.records.best_time_tenths";

        /// <summary>All keys above.</summary>
        public static readonly IReadOnlyList<string> All = new[]
        {
            MusicOn, MusicVolume, SfxOn, SfxVolume, BestScore, BestTimeTenths,
        };

        /// <summary>Deletes the game's own keys, and nothing else, and writes that to disk.</summary>
        public static void Clear(ISaveStore store)
        {
            if (store == null)
            {
                throw new ArgumentNullException(nameof(store));
            }

            foreach (string key in All)
            {
                store.Delete(key);
            }

            store.Save();
        }
    }
}
