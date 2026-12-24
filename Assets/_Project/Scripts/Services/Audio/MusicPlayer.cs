using System;
using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>Plays the two decks of a <see cref="MusicFader"/> on two looping AudioSources.</summary>
    public sealed class MusicPlayer
    {
        private readonly MusicEntry[] _music;
        private readonly MusicFader _fader;
        private readonly AudioSource[] _sources = new AudioSource[MusicFader.DeckCount];
        private readonly int[] _starts = new int[MusicFader.DeckCount];

        /// <summary>Creates the player and its AudioSources.</summary>
        /// <param name="music">From <see cref="SoundLibrarySO.CreateMusicTable"/>.</param>
        /// <param name="fader">Decides what plays, and how loud.</param>
        /// <param name="parent">Parent of the AudioSources.</param>
        public MusicPlayer(MusicEntry[] music, MusicFader fader, Transform parent)
        {
            _music = music ?? throw new ArgumentNullException(nameof(music));
            _fader = fader ?? throw new ArgumentNullException(nameof(fader));
            for (int i = 0; i < _sources.Length; i++)
            {
                _sources[i] = AudioSourceFactory.Create("Music", parent);
                _sources[i].loop = true;
            }
        }

        /// <summary>Brings the AudioSources in line with the fader. Call every frame.</summary>
        /// <param name="volume">Music volume from 0 to 1.</param>
        public void Apply(float volume)
        {
            for (int i = 0; i < _sources.Length; i++)
            {
                AudioSource source = _sources[i];
                MusicEntry entry = _music[(int)_fader.TrackOf(i)]; // null for None and missing entries
                source.volume = entry != null ? entry.Volume * _fader.VolumeOf(i) * volume : 0f;
                if (entry == null || entry.Clip == null)
                {
                    if (!ReferenceEquals(source.clip, null))
                    {
                        source.Stop();
                        source.clip = null;
                    }

                    _starts[i] = _fader.StartsOf(i);
                    continue;
                }

                if (_starts[i] != _fader.StartsOf(i))
                {
                    _starts[i] = _fader.StartsOf(i);
                    source.Stop();
                    source.clip = entry.Clip;
                    source.Play(); // from the beginning
                }
            }
        }
    }
}
