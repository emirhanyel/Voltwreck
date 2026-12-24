using System;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Services.Audio
{
    /// <summary>Plays sound effects on pooled AudioSources, within the limits of <see cref="SoundLimiter"/>.</summary>
    /// <remarks>
    /// The pool has one source per allowed voice, all created up front, so it can't run out and playing
    /// allocates nothing. A voice ends by the audio clock instead of AudioSource.isPlaying, which is also false
    /// while the listener is paused.
    /// </remarks>
    public sealed class SoundPlayer
    {
        // The sound starts a few audio buffers after Play; without this its end could be cut off.
        private const double ReleaseMarginSeconds = 0.1;

        private readonly SoundEntry[] _sounds;
        private readonly SoundLimiter _limiter;
        private readonly Transform _parent;
        private readonly ObjectPool<AudioSource> _pool;
        private readonly Voice[] _voices;
        private readonly System.Random _random = new System.Random();

        /// <summary>Creates the player and all its AudioSources.</summary>
        /// <param name="sounds">From <see cref="SoundLibrarySO.CreateSoundTable"/>.</param>
        /// <param name="parent">Parent of the AudioSources.</param>
        public SoundPlayer(SoundEntry[] sounds, Transform parent)
        {
            _sounds = sounds ?? throw new ArgumentNullException(nameof(sounds));
            _parent = parent;
            _limiter = new SoundLimiter(sounds);

            int capacity = 0;
            foreach (SoundEntry entry in sounds)
            {
                capacity += entry != null ? entry.MaxVoices : 0;
            }

            _voices = new Voice[capacity];
            int size = Mathf.Max(1, capacity); // ObjectPool refuses 0
            _pool = new ObjectPool<AudioSource>(CreateSource, collectionCheck: false, defaultCapacity: size, maxSize: size);
            Prewarm(capacity);
        }

        /// <summary>Sounds playing now.</summary>
        public int ActiveCount { get; private set; }

        /// <summary>AudioSources created. Never grows after construction.</summary>
        public int SourceCount => _pool.CountAll;

        /// <summary>Plays a sound, unless it has no clip or a limit forbids it.</summary>
        /// <param name="id">The sound.</param>
        /// <param name="now">Seconds on the audio clock.</param>
        /// <param name="volume">Factor on the entry's volume.</param>
        /// <returns>True if it started.</returns>
        public bool TryPlay(SoundId id, double now, float volume)
        {
            SoundEntry entry = _sounds[(int)id];
            AudioClip clip = entry?.PickClip(_random.Next());
            if (clip == null || !_limiter.TryStart(id, now))
            {
                return false;
            }

            float pitch = Mathf.Lerp(entry.PitchMin, entry.PitchMax, (float)_random.NextDouble());
            AudioSource source = _pool.Get();
            source.clip = clip;
            source.volume = entry.Volume * volume;
            source.pitch = pitch;
            source.Play();
            _voices[ActiveCount++] = new Voice(source, id, now + clip.length / pitch + ReleaseMarginSeconds);
            return true;
        }

        /// <summary>Returns the sources of ended sounds to the pool. Call every frame.</summary>
        /// <param name="now">Seconds on the audio clock.</param>
        public void ReleaseFinished(double now)
        {
            for (int i = ActiveCount - 1; i >= 0; i--)
            {
                Voice voice = _voices[i];
                if (now < voice.EndTime)
                {
                    continue;
                }

                voice.Source.Stop();
                _pool.Release(voice.Source);
                _limiter.Release(voice.Id);
                ActiveCount--;
                _voices[i] = _voices[ActiveCount]; // the last one fills the gap
                _voices[ActiveCount] = default;
            }
        }

        private void Prewarm(int count)
        {
            var warm = new AudioSource[count];
            for (int i = 0; i < count; i++)
            {
                warm[i] = _pool.Get();
            }

            foreach (AudioSource source in warm)
            {
                _pool.Release(source);
            }
        }

        private AudioSource CreateSource()
        {
            return AudioSourceFactory.Create("Voice", _parent);
        }

        private readonly struct Voice
        {
            public Voice(AudioSource source, SoundId id, double endTime)
            {
                Source = source;
                Id = id;
                EndTime = endTime;
            }

            public AudioSource Source { get; }
            public SoundId Id { get; }
            public double EndTime { get; }
        }
    }
}
