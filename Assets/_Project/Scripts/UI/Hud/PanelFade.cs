using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>
    /// Pure logic of a HUD panel that fades while something important is under it: the overlap check and the
    /// alpha, which moves at a constant speed toward its target.
    /// </summary>
    public sealed class PanelFade
    {
        private readonly float _coveringAlpha;
        private readonly float _speed; // alpha per second

        /// <param name="coveringAlpha">Alpha while the panel covers something, 0..1.</param>
        /// <param name="seconds">Seconds from fully visible to that alpha. 0 or less = at once.</param>
        public PanelFade(float coveringAlpha, float seconds)
        {
            _coveringAlpha = Mathf.Clamp01(coveringAlpha);
            _speed = seconds > 0f ? (1f - _coveringAlpha) / seconds : float.PositiveInfinity;
        }

        /// <summary>Current alpha. Starts fully visible.</summary>
        public float Alpha { get; private set; } = 1f;

        /// <summary>Whether a point is on the panel, edges included. Both in screen pixels.</summary>
        public static bool Covers(Vector2 panelMin, Vector2 panelMax, Vector2 point)
        {
            return point.x >= panelMin.x && point.x <= panelMax.x && point.y >= panelMin.y && point.y <= panelMax.y;
        }

        /// <summary>Moves the alpha toward its target and returns it.</summary>
        public float Tick(bool isCovering, float deltaTime)
        {
            float target = isCovering ? _coveringAlpha : 1f;
            Alpha = float.IsInfinity(_speed) ? target : Mathf.MoveTowards(Alpha, target, _speed * deltaTime);
            return Alpha;
        }
    }
}
