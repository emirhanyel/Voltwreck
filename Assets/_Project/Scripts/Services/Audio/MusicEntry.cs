using System;
using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>The settings of one music track in the <see cref="SoundLibrarySO"/>.</summary>
    [Serializable]
    public sealed class MusicEntry
    {
        [SerializeField] private MusicTrack _track;

        [Tooltip("Plays as a loop. Empty = silent.")]
        [SerializeField] private AudioClip _clip;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        /// <summary>Creates an entry.</summary>
        /// <param name="track">The track.</param>
        /// <param name="volume">Volume from 0 to 1.</param>
        /// <param name="clip">The clip, or null.</param>
        public MusicEntry(MusicTrack track, float volume, AudioClip clip = null)
        {
            _track = track;
            _volume = volume;
            _clip = clip;
        }

        /// <summary>The track.</summary>
        public MusicTrack Track => _track;

        /// <summary>The clip, or null.</summary>
        public AudioClip Clip => _clip;

        /// <summary>Volume from 0 to 1.</summary>
        public float Volume => _volume;
    }
}
