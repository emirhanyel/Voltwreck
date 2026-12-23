using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Publishes where this object is on the screen, in pixels, so the HUD can fade a panel that covers it.
    /// Raised only when it changes, and once more when the object is disabled.
    /// </summary>
    /// <remarks>
    /// Finds the camera itself: the boss is a prefab, and a prefab can't refer to a scene object.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ScreenPositionPublisher : MonoBehaviour
    {
        [SerializeField] private ScreenPositionEventChannelSO _positionChanged;

        private Camera _camera;
        private CameraFollow _follow;
        private Vector2 _last;
        private bool _hasLast;

        private void Awake()
        {
            _camera = Camera.main;
            if (_positionChanged == null || _camera == null || !_camera.TryGetComponent(out _follow))
            {
                Debug.LogError($"{nameof(ScreenPositionPublisher)} on '{name}' needs a channel and a main camera "
                    + $"with a {nameof(CameraFollow)}.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            // The follow position has no shake in it, so a panel doesn't flicker when the camera trembles.
            Vector2 position = OrthographicView.WorldToScreen(transform.position, _camera.pixelRect,
                _follow.FollowPosition, _camera.orthographicSize);
            if (!_hasLast || position != _last)
            {
                _last = position;
                _hasLast = true;
                _positionChanged.Raise(new ScreenPositionInfo(position));
            }
        }

        private void OnDisable()
        {
            if (_hasLast)
            {
                _hasLast = false;
                _positionChanged.Raise(ScreenPositionInfo.Gone);
            }
        }
    }
}
