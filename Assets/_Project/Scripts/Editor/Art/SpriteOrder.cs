namespace Game.Editor.Art
{
    /// <summary>Order of everything in the world, all in the Default sorting layer. Score popups are at 20.</summary>
    internal static class SpriteOrder
    {
        public const int Floor = -10;
        public const int ShadowAndRing = -2; // scorch marks are at -5
        public const int Obstacle = -1; // above shadows, below robots
        public const int EnemyLower = 0;
        public const int Enemy = 1;
        public const int PlayerHull = 1;
        public const int PlayerTurret = 2;
        public const int Boss = 2;
        public const int PlayerBullet = 3;
        public const int Explosion = 4;
        public const int MuzzleFlash = 4;
        public const int HitSpark = 5;
        public const int EnemyBullet = 10;
    }
}
