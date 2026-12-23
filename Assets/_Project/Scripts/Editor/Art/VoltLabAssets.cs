using Game.Gameplay.Arena;
using Game.Gameplay.Effects;
using UnityEngine;

namespace Game.Editor.Art
{
    /// <summary>The Volt Lab sprites and assets that go into the scene and prefabs. Filled by
    /// <see cref="VoltLabAssetLoader"/>, or by a test.</summary>
    internal sealed class VoltLabAssets
    {
        public Sprite PlayerHull { get; set; }
        public Sprite PlayerTurret { get; set; }
        public Sprite PlayerRing { get; set; }
        public Sprite ChaserBody { get; set; }
        public Sprite ChaserBlade { get; set; }
        public Sprite Gunner { get; set; }
        public Sprite Charger { get; set; }
        public Sprite Boss { get; set; }
        public Sprite Shadow { get; set; }

        public Sprite PlayerBullet { get; set; }
        public Sprite EnemyBullet { get; set; }
        public Sprite MuzzleFlash { get; set; }

        /// <summary>Shared by every enemy's attack warning.</summary>
        public Material TelegraphOverlay { get; set; }

        public ShardBurstSO Shards { get; set; }
        public ArenaThemeSO Theme { get; set; }
    }
}
