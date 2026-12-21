using Game.UI.Common;

namespace Game.UI.Hud
{
    /// <summary>
    /// Pure logic of the white trail on the HP bar: after a hit, the segments just lost stay visible for a
    /// moment and fade out. A new hit during the fade extends the trail and restarts it.
    /// </summary>
    public sealed class DamageTrail
    {
        private readonly FadeEnvelope _envelope;
        private float _time;
        private int _filled = -1; // -1 = no value yet

        /// <param name="hold">Seconds at full strength.</param>
        /// <param name="fadeOut">Seconds to fade out.</param>
        public DamageTrail(float hold, float fadeOut)
        {
            _envelope = new FadeEnvelope(0f, hold, fadeOut);
        }

        /// <summary>First segment of the trail (0-based).</summary>
        public int Start { get; private set; }

        /// <summary>One past the last segment of the trail. Equal to <see cref="Start"/> when there is none.</summary>
        public int End { get; private set; }

        /// <summary>True while the trail is visible.</summary>
        public bool IsActive => End > Start;

        /// <summary>Strength of the trail, 0..1.</summary>
        public float Alpha => IsActive ? _envelope.Evaluate(_time) : 0f;

        /// <summary>Reports how many segments are lit now. The first call only sets the starting point.</summary>
        public void SetFilled(int filled)
        {
            if (_filled >= 0 && filled < _filled)
            {
                End = IsActive ? End : _filled;
                Start = filled;
                _time = 0f;
            }
            else if (IsActive && filled > Start)
            {
                Start = filled < End ? filled : End; // healed: lit segments cover part of the trail, or all of it
            }

            _filled = filled;
        }

        /// <summary>Advances the fade.</summary>
        public void Tick(float deltaTime)
        {
            if (!IsActive)
            {
                return;
            }

            _time += deltaTime;
            if (_time >= _envelope.Duration)
            {
                Start = End;
            }
        }
    }
}
