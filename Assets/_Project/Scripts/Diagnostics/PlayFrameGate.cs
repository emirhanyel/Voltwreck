using Game.Core.Events;

namespace Game.Diagnostics
{
    /// <summary>
    /// Decides which frames count: only those that were <see cref="GamePhase.Playing"/> from start to end.
    /// Menu, pause, upgrade screen, loading and the frame of each switch are left out.
    /// </summary>
    public sealed class PlayFrameGate
    {
        private bool _isPlaying;
        private bool _hasPhaseChanged = true; // the first frame contains the loading

        /// <summary>Call when the phase changes.</summary>
        public void SetPhase(GamePhase phase)
        {
            _isPlaying = phase == GamePhase.Playing;
            _hasPhaseChanged = true;
        }

        /// <summary>
        /// Call once at the start of every frame. A frame time always describes the frame before, so this answers
        /// for that one.
        /// </summary>
        /// <returns>True if the frame that just ended counts.</returns>
        public bool AcceptLastFrame()
        {
            bool accepted = _isPlaying && !_hasPhaseChanged;
            _hasPhaseChanged = false;
            return accepted;
        }
    }
}
