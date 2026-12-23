using UnityEngine;

namespace Game.Gameplay.Arena
{
    /// <summary>Shows an <see cref="ArenaThemeSO"/> on the scene's floor, obstacle and camera. Never touches colliders.</summary>
    [DisallowMultipleComponent]
    public sealed class ArenaThemeView : MonoBehaviour
    {
        [SerializeField] private ArenaThemeSO _theme;
        [SerializeField] private SpriteRenderer _floor;
        [SerializeField] private SpriteRenderer _obstacle;
        [SerializeField] private Camera _camera;

        private void Awake()
        {
            if (_theme == null || _floor == null || _obstacle == null || _camera == null)
            {
                Debug.LogError($"{nameof(ArenaThemeView)} on '{name}' has unassigned references.", this);
                return;
            }

            Apply(_theme);
        }

        /// <summary>Switches to <paramref name="theme"/>.</summary>
        public void Apply(ArenaThemeSO theme)
        {
            _theme = theme;
            _floor.sprite = theme.Arena;
            _obstacle.sprite = theme.Obstacle;
            _camera.backgroundColor = theme.BackgroundColor;
        }
    }
}
