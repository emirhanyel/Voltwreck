using System;

namespace Game.Services.Audio
{
    /// <summary>
    /// The volumes of two music decks: one plays, the other fades out. Also lowers both while ducked.
    /// Pure logic; <see cref="MusicPlayer"/> carries it out.
    /// </summary>
    /// <remarks>
    /// Going back to a track that is still fading out turns the fade around, without a restart. A track sent to
    /// silence has ended instead: asking for it again starts it from the beginning, even during its fade-out.
    /// </remarks>
    public sealed class MusicFader
    {
        /// <summary>Number of decks.</summary>
        public const int DeckCount = 2;

        private const int NoDeck = -1;

        private readonly Deck[] _decks = new Deck[DeckCount];
        private readonly float _fadeSeconds;
        private readonly float _duckVolume;
        private readonly float _duckSeconds;
        private int _active = NoDeck;
        private float _duck = 1f;

        /// <summary>Creates a silent fader.</summary>
        /// <param name="fadeSeconds">Seconds of a full fade.</param>
        /// <param name="duckVolume">Volume factor while ducked.</param>
        /// <param name="duckSeconds">Seconds to reach it.</param>
        public MusicFader(float fadeSeconds, float duckVolume, float duckSeconds)
        {
            _fadeSeconds = fadeSeconds;
            _duckVolume = duckVolume;
            _duckSeconds = duckSeconds;
        }

        /// <summary>The track that plays or fades in.</summary>
        public MusicTrack Target { get; private set; }

        /// <summary>Whether the music should be quieter.</summary>
        public bool IsDucked { get; set; }

        /// <summary>The track on a deck, or None when the deck is silent.</summary>
        public MusicTrack TrackOf(int deck)
        {
            return _decks[deck].Track;
        }

        /// <summary>How often a track was started on a deck. When it changes, play the deck from the beginning.</summary>
        public int StartsOf(int deck)
        {
            return _decks[deck].Starts;
        }

        /// <summary>The volume of a deck from 0 to 1.</summary>
        public float VolumeOf(int deck)
        {
            // A quarter sine keeps the total loudness even; two straight lines would dip in the middle.
            return (float)Math.Sin(_decks[deck].Gain * Math.PI / 2) * _duck;
        }

        /// <summary>Fades to a track, or to silence. Does nothing if it is the target already.</summary>
        public void SetTarget(MusicTrack track)
        {
            if (track == Target)
            {
                return;
            }

            Target = track;
            if (track == MusicTrack.None)
            {
                _active = NoDeck;
                for (int i = 0; i < DeckCount; i++)
                {
                    _decks[i].HasEnded = true;
                }

                return;
            }

            for (int i = 0; i < DeckCount; i++)
            {
                if (_decks[i].Track == track && !_decks[i].HasEnded)
                {
                    _active = i;
                    return;
                }
            }

            _active = _decks[0].Gain <= _decks[1].Gain ? 0 : 1; // the quieter one
            _decks[_active] = new Deck { Track = track, Starts = _decks[_active].Starts + 1 };
        }

        /// <summary>Advances the fades.</summary>
        /// <param name="deltaTime">Seconds on the audio clock.</param>
        public void Tick(float deltaTime)
        {
            float step = _fadeSeconds > 0f ? deltaTime / _fadeSeconds : 1f;
            for (int i = 0; i < DeckCount; i++)
            {
                _decks[i].Gain = MoveTowards(_decks[i].Gain, i == _active ? 1f : 0f, step);
                if (i != _active && _decks[i].Gain <= 0f)
                {
                    _decks[i].Track = MusicTrack.None;
                }
            }

            float duckStep = _duckSeconds > 0f ? (1f - _duckVolume) * deltaTime / _duckSeconds : 1f;
            _duck = MoveTowards(_duck, IsDucked ? _duckVolume : 1f, duckStep);
        }

        private static float MoveTowards(float value, float target, float step)
        {
            return value < target ? Math.Min(value + step, target) : Math.Max(value - step, target);
        }

        private struct Deck
        {
            public MusicTrack Track;
            public float Gain;
            public int Starts;
            public bool HasEnded;
        }
    }
}
