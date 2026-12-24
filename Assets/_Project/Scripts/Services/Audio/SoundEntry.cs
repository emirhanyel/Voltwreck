using System;
using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>The settings of one sound effect in the <see cref="SoundLibrarySO"/>.</summary>
    [Serializable]
    public sealed class SoundEntry
    {
        [SerializeField] private SoundId _id;

        [Tooltip("One is picked at random per play. Empty = silent.")]
        [SerializeField] private AudioClip[] _clips = new AudioClip[0];

        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        [Tooltip("The pitch is random between Min and Max. 1 = as recorded.")]
        [SerializeField, Range(0.1f, 3f)] private float _pitchMin = 1f;
        [SerializeField, Range(0.1f, 3f)] private float _pitchMax = 1f;

        [Tooltip("Seconds before it can play again. Extra requests are skipped.")]
        [SerializeField, Min(0f)] private float _minInterval;

        [Tooltip("How many can play at the same time. Extra requests are skipped.")]
        [SerializeField, Min(1)] private int _maxVoices = 1;

        /// <summary>Creates an entry.</summary>
        /// <param name="id">The sound.</param>
        /// <param name="volume">Volume from 0 to 1.</param>
        /// <param name="pitchMin">Lowest pitch.</param>
        /// <param name="pitchMax">Highest pitch.</param>
        /// <param name="minInterval">Seconds before it can play again.</param>
        /// <param name="maxVoices">How many can play at the same time.</param>
        /// <param name="clips">Clips to pick from.</param>
        public SoundEntry(SoundId id, float volume, float pitchMin, float pitchMax, float minInterval, int maxVoices,
            params AudioClip[] clips)
        {
            _id = id;
            _volume = volume;
            _pitchMin = pitchMin;
            _pitchMax = pitchMax;
            _minInterval = minInterval;
            _maxVoices = maxVoices;
            _clips = clips;
        }

        /// <summary>The sound.</summary>
        public SoundId Id => _id;

        /// <summary>Volume from 0 to 1.</summary>
        public float Volume => _volume;

        /// <summary>Lowest pitch.</summary>
        public float PitchMin => _pitchMin;

        /// <summary>Highest pitch.</summary>
        public float PitchMax => _pitchMax;

        /// <summary>Seconds before it can play again.</summary>
        public float MinInterval => _minInterval;

        /// <summary>How many can play at the same time; at least 1.</summary>
        public int MaxVoices => Mathf.Max(1, _maxVoices);

        /// <summary>Picks a clip, skipping empty slots.</summary>
        /// <param name="random">Any whole number that isn't negative.</param>
        /// <returns>The clip, or null if there is none.</returns>
        public AudioClip PickClip(int random)
        {
            int count = _clips != null ? _clips.Length : 0;
            for (int i = 0; i < count; i++)
            {
                AudioClip clip = _clips[(random % count + i) % count];
                if (clip != null)
                {
                    return clip;
                }
            }

            return null;
        }
    }
}
