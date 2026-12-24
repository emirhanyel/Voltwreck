using System;

namespace Game.Services.Audio
{
    /// <summary>
    /// Decides whether a sound may start: not too soon after the last one and not too many at once, per sound.
    /// Pure logic; allocates nothing after construction.
    /// </summary>
    public sealed class SoundLimiter
    {
        private readonly SoundEntry[] _sounds;
        private readonly double[] _lastStarts;
        private readonly int[] _voices;

        /// <summary>Creates the limiter.</summary>
        /// <param name="sounds">From <see cref="SoundLibrarySO.CreateSoundTable"/>.</param>
        public SoundLimiter(SoundEntry[] sounds)
        {
            _sounds = sounds ?? throw new ArgumentNullException(nameof(sounds));
            _voices = new int[sounds.Length];
            _lastStarts = new double[sounds.Length];
            for (int i = 0; i < _lastStarts.Length; i++)
            {
                _lastStarts[i] = double.NegativeInfinity;
            }
        }

        /// <summary>How many of a sound are playing.</summary>
        public int VoicesOf(SoundId id)
        {
            return _voices[(int)id];
        }

        /// <summary>Takes a voice if the sound may start now. Give it back with <see cref="Release"/>.</summary>
        /// <param name="id">The sound.</param>
        /// <param name="now">Seconds on the audio clock.</param>
        public bool TryStart(SoundId id, double now)
        {
            int index = (int)id;
            SoundEntry entry = _sounds[index];
            if (entry == null || _voices[index] >= entry.MaxVoices || now - _lastStarts[index] < entry.MinInterval)
            {
                return false;
            }

            _voices[index]++;
            _lastStarts[index] = now;
            return true;
        }

        /// <summary>Gives a voice back when its sound has ended.</summary>
        public void Release(SoundId id)
        {
            if (_voices[(int)id] > 0)
            {
                _voices[(int)id]--;
            }
        }
    }
}
