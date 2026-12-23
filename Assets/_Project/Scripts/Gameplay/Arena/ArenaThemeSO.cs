using UnityEngine;

namespace Game.Gameplay.Arena
{
    /// <summary>The look of one arena. A new arena with the same walls needs only a new asset.</summary>
    [CreateAssetMenu(fileName = "ArenaTheme", menuName = "Voltwreck/Arena Theme")]
    public sealed class ArenaThemeSO : ScriptableObject
    {
        [Tooltip("One picture with the floor and the outer walls, centered on the arena.")]
        [SerializeField] private Sprite _arena;

        [Tooltip("The free-standing wall inside the arena.")]
        [SerializeField] private Sprite _obstacle;

        [Tooltip("Camera color around the arena picture.")]
        [SerializeField] private Color _backgroundColor = Color.black;

        public Sprite Arena => _arena;
        public Sprite Obstacle => _obstacle;
        public Color BackgroundColor => _backgroundColor;
    }
}
