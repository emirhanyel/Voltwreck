using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>Shared Rigidbody2D settings for top-down enemies, applied from the motors' editor Reset.</summary>
    internal static class EnemyBodySetup
    {
        public static void Configure(Rigidbody2D body)
        {
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            // A sleeping body stops reporting OnCollisionStay2D, which contact damage relies on.
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }
    }
}
