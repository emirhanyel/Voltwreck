using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>Creates the AudioSources of the game. All are 2D: equally loud wherever the camera is.</summary>
    internal static class AudioSourceFactory
    {
        public static AudioSource Create(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.dopplerLevel = 0f;
            return source;
        }
    }
}
