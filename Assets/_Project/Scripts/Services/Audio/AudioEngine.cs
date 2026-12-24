using System;
using Game.Core.Events;
using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>
    /// The whole audio system without any Unity messages: collects sound requests, plays them once per frame and
    /// keeps the music in line with the game. Its owner calls <see cref="Tick"/> at the end of every frame.
    /// </summary>
    /// <remarks>
    /// It has its own clock. It runs on unscaled time, so hit-stop and pause don't matter, and it stands still
    /// while the gate is closed, because the AudioSources are paused then too.
    /// </remarks>
    public sealed class AudioEngine
    {
        // A longer frame is a loading hitch or a return from the background; it must not skip a fade.
        private const float MaxStepSeconds = 0.1f;

        private readonly SoundRequests _requests = new SoundRequests();
        private readonly MusicDirector _director = new MusicDirector();
        private readonly AudioGate _gate;
        private readonly SoundPlayer _sounds;
        private readonly MusicFader _fader;
        private readonly MusicPlayer _music;
        private float _musicVolume = 1f;
        private float _sfxVolume = 1f;

        /// <summary>Creates the system and its AudioSources.</summary>
        /// <param name="library">Clips and numbers.</param>
        /// <param name="parent">Parent of the AudioSources.</param>
        /// <param name="needsInput">See <see cref="AudioGate.NeedsInput"/>.</param>
        public AudioEngine(SoundLibrarySO library, Transform parent, bool needsInput)
        {
            if (library == null)
            {
                throw new ArgumentNullException(nameof(library));
            }

            _gate = new AudioGate(needsInput);
            _sounds = new SoundPlayer(library.CreateSoundTable(), parent);
            _fader = new MusicFader(library.CrossfadeSeconds, library.DuckVolume, library.DuckSeconds);
            _music = new MusicPlayer(library.CreateMusicTable(), _fader, parent);
        }

        /// <summary>Music volume from 0 to 1.</summary>
        public float MusicVolume
        {
            get => _musicVolume;
            set => _musicVolume = Mathf.Clamp01(value);
        }

        /// <summary>Sound effect volume from 0 to 1. Applies to sounds that start from now on.</summary>
        public float SfxVolume
        {
            get => _sfxVolume;
            set => _sfxVolume = Mathf.Clamp01(value);
        }

        /// <summary>True while audio may run. The owner pauses the AudioListener otherwise.</summary>
        public bool IsOpen => _gate.IsOpen;

        /// <summary>True while a first tap is needed: look for one and call <see cref="RegisterInput"/>.</summary>
        public bool IsWaitingForInput => _gate.IsWaitingForInput;

        /// <summary>Seconds on the audio clock, for tests.</summary>
        internal double Clock { get; private set; }

        /// <summary>For tests.</summary>
        internal SoundPlayer Sounds => _sounds;

        /// <summary>For tests.</summary>
        internal MusicFader Music => _fader;

        /// <summary>Asks for a sound this frame. Dropped if the gate is closed when the frame ends.</summary>
        public void Request(SoundId id)
        {
            _requests.Add(id);
        }

        /// <summary>For tests.</summary>
        internal bool IsRequested(SoundId id)
        {
            return _requests.Contains(id);
        }

        /// <summary>The game changed its phase.</summary>
        public void SetPhase(GamePhase phase)
        {
            _director.SetPhase(phase);
        }

        /// <summary>A wave started.</summary>
        public void SetWave(WaveInfo wave)
        {
            _director.SetWave(wave);
        }

        /// <summary>The app got or lost focus.</summary>
        public void SetFocus(bool hasFocus)
        {
            _gate.SetFocus(hasFocus);
            DropRequestsIfClosed();
        }

        /// <summary>The app went to the background or came back.</summary>
        public void SetPaused(bool isPaused)
        {
            _gate.SetPaused(isPaused);
            DropRequestsIfClosed();
        }

        /// <summary>The player tapped, clicked or pressed a key. Call before <see cref="Tick"/>.</summary>
        public void RegisterInput()
        {
            _gate.RegisterInput();
        }

        /// <summary>Plays this frame's requests and advances the music, or drops the requests if the gate is closed.</summary>
        /// <param name="unscaledDeltaTime">Real seconds since the last frame.</param>
        public void Tick(float unscaledDeltaTime)
        {
            if (!_gate.IsOpen)
            {
                _requests.Clear();
                return;
            }

            float step = Mathf.Clamp(unscaledDeltaTime, 0f, MaxStepSeconds);
            Clock += step;
            _sounds.ReleaseFinished(Clock);
            for (int i = 0; i < SoundLibrarySO.SoundCount; i++)
            {
                if (_requests.Contains((SoundId)i))
                {
                    _sounds.TryPlay((SoundId)i, Clock, _sfxVolume);
                }
            }

            _requests.Clear();
            _fader.SetTarget(_director.Track);
            _fader.IsDucked = _director.IsDucked;
            _fader.Tick(step);
            _music.Apply(_musicVolume);
        }

        private void DropRequestsIfClosed()
        {
            if (!_gate.IsOpen)
            {
                _requests.Clear();
            }
        }
    }
}
