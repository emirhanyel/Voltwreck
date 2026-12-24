using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>
    /// Pure aim logic: picks the aim source and turns raw stick / pointer input into a direction.
    /// </summary>
    public sealed class AimResolver
    {
        // Below this distance (world units, squared) the pointer is on top of the player and
        // gives no usable direction.
        private const float MinPointerDistanceSqr = 1e-6f;

        private readonly float _deadzoneSqr;
        private readonly float _autoFireThresholdSqr;

        /// <param name="deadzone">Stick magnitude (0..1) below which the stick counts as idle.</param>
        /// <param name="autoFireThreshold">Stick magnitude (0..1) at or above which the weapon auto fires.</param>
        public AimResolver(float deadzone, float autoFireThreshold)
        {
            _deadzoneSqr = deadzone * deadzone;
            _autoFireThresholdSqr = autoFireThreshold * autoFireThreshold;
        }

        /// <summary>
        /// Chooses the aim source after an input change. Any pointer movement switches to the pointer.
        /// The stick only takes over when pushed past the deadzone, so stick drift cannot steal the aim
        /// from the mouse.
        /// </summary>
        /// <param name="current">The source in use so far.</param>
        /// <param name="lastInputWasPointer">Whether the latest aim input came from the mouse.</param>
        /// <param name="stick">The latest stick value.</param>
        public AimSource SelectSource(AimSource current, bool lastInputWasPointer, Vector2 stick)
        {
            if (lastInputWasPointer)
            {
                return AimSource.Pointer;
            }

            return stick.sqrMagnitude >= _deadzoneSqr ? AimSource.Stick : current;
        }

        /// <summary>
        /// Whether a pointer position is a real place on the screen. The Device Simulator reports infinity while
        /// the mouse is outside the simulated screen.
        /// </summary>
        public static bool IsValidPointer(Vector2 screenPosition)
        {
            return float.IsFinite(screenPosition.x) && float.IsFinite(screenPosition.y);
        }

        /// <summary>Resolves the aim direction for this frame.</summary>
        /// <param name="source">The active aim source.</param>
        /// <param name="stick">Aim stick value (used when the source is <see cref="AimSource.Stick"/>).</param>
        /// <param name="pointerWorld">Mouse or finger position in world space (used when the source is
        /// <see cref="AimSource.Pointer"/> or <see cref="AimSource.Touch"/>).</param>
        /// <param name="origin">World position the aim starts from (the weapon pivot).</param>
        /// <param name="moveInput">Move input; with an idle aim stick the player faces where it moves.</param>
        /// <param name="previousDirection">Last frame's direction, kept when nothing gives a new one.</param>
        public AimResult Resolve(AimSource source, Vector2 stick, Vector2 pointerWorld, Vector2 origin,
            Vector2 moveInput, Vector2 previousDirection)
        {
            Vector2 fallback = previousDirection.sqrMagnitude > 0f ? previousDirection.normalized : Vector2.right;

            if (source == AimSource.Pointer || source == AimSource.Touch)
            {
                Vector2 toPointer = pointerWorld - origin;
                Vector2 direction = toPointer.sqrMagnitude > MinPointerDistanceSqr ? toPointer.normalized : fallback;
                return new AimResult(direction, source == AimSource.Touch);
            }

            float stickSqr = stick.sqrMagnitude;
            if (stickSqr >= _deadzoneSqr && stickSqr > 0f)
            {
                return new AimResult(stick.normalized, stickSqr >= _autoFireThresholdSqr);
            }

            float moveSqr = moveInput.sqrMagnitude;
            if (moveSqr >= _deadzoneSqr && moveSqr > 0f)
            {
                return new AimResult(moveInput.normalized, false);
            }

            return new AimResult(fallback, false);
        }

        /// <summary>Z rotation in degrees that makes a transform's +X axis point along <paramref name="direction"/>.</summary>
        public static float ToAngleDegrees(Vector2 direction)
        {
            return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        }
    }
}
