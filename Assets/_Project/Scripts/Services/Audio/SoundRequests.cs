namespace Game.Services.Audio
{
    /// <summary>
    /// The sounds asked for during one frame, each at most once. That makes one sound out of a volley, however
    /// many bullets report themselves.
    /// </summary>
    public sealed class SoundRequests
    {
        private readonly bool[] _requested = new bool[SoundLibrarySO.SoundCount];

        /// <summary>Asks for a sound.</summary>
        public void Add(SoundId id)
        {
            _requested[(int)id] = true;
        }

        /// <summary>
        /// Whether to play the sound this frame. The boss also dies as a normal enemy, so its own explosion
        /// replaces the normal one.
        /// </summary>
        public bool Contains(SoundId id)
        {
            return _requested[(int)id] && !(id == SoundId.Explosion && _requested[(int)SoundId.BossExplosion]);
        }

        /// <summary>Forgets everything. Call at the end of every frame.</summary>
        public void Clear()
        {
            System.Array.Clear(_requested, 0, _requested.Length);
        }
    }
}
