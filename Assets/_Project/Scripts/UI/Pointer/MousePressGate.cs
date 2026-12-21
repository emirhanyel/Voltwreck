namespace Game.UI.Pointer
{
    /// <summary>
    /// Decides whether a mouse press belongs to the UI. Only where the press starts counts: one that starts
    /// on UI stays blocked until released, and one that starts in the arena is never blocked.
    /// </summary>
    public sealed class MousePressGate
    {
        /// <summary>True while the current press belongs to the UI.</summary>
        public bool IsBlocked { get; private set; }

        /// <summary>Call once per frame.</summary>
        /// <param name="pressedThisFrame">The button went down this frame.</param>
        /// <param name="isHeld">The button is down now.</param>
        /// <param name="isOverUi">The pointer is over UI now. Only used on the frame of the press.</param>
        public void Tick(bool pressedThisFrame, bool isHeld, bool isOverUi)
        {
            if (pressedThisFrame)
            {
                IsBlocked = isOverUi;
            }

            if (!isHeld)
            {
                IsBlocked = false;
            }
        }
    }
}
