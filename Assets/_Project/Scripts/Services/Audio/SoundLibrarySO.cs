using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>
    /// All clips and audio numbers of the game. Voltwreck > Audio > Set Up Audio creates it and assigns the clips
    /// by file name. Missing entries and clips are silent.
    /// </summary>
    [CreateAssetMenu(fileName = "SoundLibrary", menuName = "Voltwreck/Audio/Sound Library")]
    public sealed class SoundLibrarySO : ScriptableObject
    {
        /// <summary>Number of <see cref="SoundId"/> values.</summary>
        public const int SoundCount = (int)SoundId.GameOver + 1;

        /// <summary>Number of <see cref="MusicTrack"/> values, None included.</summary>
        public const int TrackCount = (int)MusicTrack.Boss + 1;

        [SerializeField] private SoundEntry[] _sounds = new SoundEntry[0];
        [SerializeField] private MusicEntry[] _music = new MusicEntry[0];

        [Tooltip("Seconds of a full change from one track to another, or to silence.")]
        [SerializeField, Min(0f)] private float _crossfadeSeconds = 0.8f;

        [Tooltip("Music volume while paused and on the upgrade screen.")]
        [SerializeField, Range(0f, 1f)] private float _duckVolume = 0.35f;
        [SerializeField, Min(0f)] private float _duckSeconds = 0.25f;

        /// <summary>Seconds of a full crossfade.</summary>
        public float CrossfadeSeconds => _crossfadeSeconds;

        /// <summary>Music volume factor while paused and on the upgrade screen.</summary>
        public float DuckVolume => _duckVolume;

        /// <summary>Seconds to lower or raise the volume.</summary>
        public float DuckSeconds => _duckSeconds;

        /// <summary>The sounds indexed by <see cref="SoundId"/>. Null = no entry. The first of two duplicates counts.</summary>
        public SoundEntry[] CreateSoundTable()
        {
            var table = new SoundEntry[SoundCount];
            foreach (SoundEntry entry in _sounds)
            {
                int index = (int)entry.Id;
                if (index >= 0 && index < SoundCount && table[index] == null)
                {
                    table[index] = entry;
                }
            }

            return table;
        }

        /// <summary>The tracks indexed by <see cref="MusicTrack"/>. Null = no entry.</summary>
        public MusicEntry[] CreateMusicTable()
        {
            var table = new MusicEntry[TrackCount];
            foreach (MusicEntry entry in _music)
            {
                int index = (int)entry.Track;
                if (index > 0 && index < TrackCount && table[index] == null)
                {
                    table[index] = entry;
                }
            }

            return table;
        }

        /// <summary>Fills a library made in memory, for tests.</summary>
        internal void Configure(SoundEntry[] sounds, MusicEntry[] music)
        {
            _sounds = sounds;
            _music = music;
        }
    }
}
