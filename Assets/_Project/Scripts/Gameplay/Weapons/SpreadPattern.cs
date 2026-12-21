using UnityEngine;

namespace Game.Gameplay.Weapons
{
    /// <summary>Pure math for shots with several projectiles: an even fan centered on the aim.</summary>
    public static class SpreadPattern
    {
        /// <summary>Angle of one projectile relative to the aim, in degrees. A single projectile flies straight.</summary>
        /// <param name="index">0-based index of the projectile.</param>
        /// <param name="count">Projectiles in the shot.</param>
        /// <param name="spacing">Degrees between neighbours.</param>
        public static float AngleOffset(int index, int count, float spacing)
        {
            return count > 1 ? (index - (count - 1) * 0.5f) * spacing : 0f;
        }

        /// <summary>The aim turned by <see cref="AngleOffset"/>.</summary>
        public static Vector2 Direction(Vector2 aim, int index, int count, float spacing)
        {
            float radians = AngleOffset(index, count, spacing) * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);
            return new Vector2(aim.x * cos - aim.y * sin, aim.x * sin + aim.y * cos);
        }
    }
}
