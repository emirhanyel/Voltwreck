namespace Game.Gameplay.Weapons
{
    /// <summary>
    /// Decides how many shots a weapon fires each frame, given the trigger state and a fire rate.
    /// </summary>
    /// <remarks>
    /// - Pressing the trigger after being idle fires immediately.
    /// - While held, leftover time carries over between frames, so a low framerate does not
    ///   lower the effective fire rate (several shots can come out in one long frame).
    /// - While released, the cooldown runs out but shots never bank up.
    /// </remarks>
    public sealed class FireCooldown
    {
        // Safety cap for one frame (e.g. after a breakpoint or a long hitch).
        private const int MaxShotsPerTick = 8;

        // Time until the next shot may fire. <= 0 means ready.
        private float _timeUntilNextShot;

        /// <summary>Advances the cooldown by one frame.</summary>
        /// <param name="deltaTime">Seconds since the last tick.</param>
        /// <param name="triggerHeld">Whether the weapon wants to fire this frame.</param>
        /// <param name="shotsPerSecond">Current fire rate. Zero or less never fires.</param>
        /// <returns>The number of shots to fire this frame.</returns>
        public int Tick(float deltaTime, bool triggerHeld, float shotsPerSecond)
        {
            if (deltaTime > 0f)
            {
                _timeUntilNextShot -= deltaTime;
            }

            if (!triggerHeld || shotsPerSecond <= 0f)
            {
                // Idle: let the cooldown finish, but don't bank shots.
                if (_timeUntilNextShot < 0f)
                {
                    _timeUntilNextShot = 0f;
                }

                return 0;
            }

            float interval = 1f / shotsPerSecond;
            int shots = 0;
            while (_timeUntilNextShot <= 0f && shots < MaxShotsPerTick)
            {
                _timeUntilNextShot += interval;
                shots++;
            }

            // Hit the cap: drop the backlog instead of carrying it to later frames.
            if (_timeUntilNextShot <= 0f)
            {
                _timeUntilNextShot = interval;
            }

            return shots;
        }

        /// <summary>Makes the weapon ready to fire on the next tick (e.g. when it is reset or pooled).</summary>
        public void Reset()
        {
            _timeUntilNextShot = 0f;
        }
    }
}
