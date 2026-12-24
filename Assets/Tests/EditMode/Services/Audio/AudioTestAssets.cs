using System.Collections.Generic;
using System.Reflection;
using Game.Editor.Audio;
using Game.Services.Audio;
using UnityEngine;

namespace Game.Tests.EditMode.Services.Audio
{
    /// <summary>Makes clips, libraries and channels in memory, and destroys them again.</summary>
    internal sealed class AudioTestAssets
    {
        private const int Frequency = 8000;

        private readonly List<Object> _created = new List<Object>();

        public AudioClip Clip(float seconds)
        {
            return Track(AudioClip.Create("Test", (int)(Frequency * seconds), 1, Frequency, false));
        }

        public SoundLibrarySO Library(SoundEntry[] sounds, params MusicEntry[] music)
        {
            var library = Track(ScriptableObject.CreateInstance<SoundLibrarySO>());
            library.Configure(sounds, music);
            return library;
        }

        public Transform Parent()
        {
            return Track(new GameObject("Audio")).transform;
        }

        /// <summary>A new channel for every property.</summary>
        public AudioChannelAssets Channels()
        {
            var channels = new AudioChannelAssets();
            foreach (PropertyInfo property in typeof(AudioChannelAssets).GetProperties())
            {
                property.SetValue(channels, Track(ScriptableObject.CreateInstance(property.PropertyType)));
            }

            return channels;
        }

        public T Track<T>(T created) where T : Object
        {
            _created.Add(created);
            return created;
        }

        public void DestroyAll()
        {
            foreach (Object created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }
    }
}
