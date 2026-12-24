using Game.Core.Audio;

namespace Game.Core.Events
{
    /// <summary>
    /// Payload of <see cref="AudioSettingsEventChannelSO"/>: the player's audio settings. The volumes are slider
    /// positions; <see cref="MusicLevel"/> and <see cref="SfxLevel"/> are what the audio system should get.
    /// </summary>
    public readonly struct AudioSettingsInfo
    {
        /// <summary>Creates the payload.</summary>
        /// <param name="isMusicOn">Whether music is on.</param>
        /// <param name="musicVolume">Music slider from 0 to 1, kept while the music is off.</param>
        /// <param name="isSfxOn">Whether sound effects are on.</param>
        /// <param name="sfxVolume">Sound slider from 0 to 1, kept while the sounds are off.</param>
        public AudioSettingsInfo(bool isMusicOn, float musicVolume, bool isSfxOn, float sfxVolume)
        {
            IsMusicOn = isMusicOn;
            MusicVolume = musicVolume;
            IsSfxOn = isSfxOn;
            SfxVolume = sfxVolume;
        }

        /// <summary>The settings of a new player: everything on at full volume.</summary>
        public static AudioSettingsInfo Default => new AudioSettingsInfo(true, 1f, true, 1f);

        /// <summary>Whether music is on.</summary>
        public bool IsMusicOn { get; }

        /// <summary>Music slider from 0 to 1.</summary>
        public float MusicVolume { get; }

        /// <summary>Whether sound effects are on.</summary>
        public bool IsSfxOn { get; }

        /// <summary>Sound slider from 0 to 1.</summary>
        public float SfxVolume { get; }

        /// <summary>Level for the music volume channel: 0 when off, otherwise see <see cref="VolumeCurve"/>.</summary>
        public float MusicLevel => IsMusicOn ? VolumeCurve.ToLevel(MusicVolume) : 0f;

        /// <summary>Level for the sound effect volume channel: 0 when off, otherwise see <see cref="VolumeCurve"/>.</summary>
        public float SfxLevel => IsSfxOn ? VolumeCurve.ToLevel(SfxVolume) : 0f;
    }
}
