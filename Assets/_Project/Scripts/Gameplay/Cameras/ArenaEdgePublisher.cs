using Game.Core.Events;
using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Publishes where the arena's left wall is on the screen, in pixels, so the touch controls can end
    /// the move zone there without referencing gameplay. Raised only when it changes.
    /// </summary>
    /// <remarks>
    /// Raises in LateUpdate, which first runs after every Start, so listeners switched on in a Start
    /// still get the first value.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera), typeof(CameraFollow))]
    public sealed class ArenaEdgePublisher : MonoBehaviour
    {
        [Tooltip("World x of the left wall's inner face.")]
        [SerializeField] private float _leftWallX = -9.5f;

        [Tooltip("Raised with the wall's screen x in pixels. Can be negative when the wall is off screen.")]
        [SerializeField] private FloatEventChannelSO _leftEdgeChanged;

        private Camera _camera;
        private CameraFollow _follow;
        private float _lastEdge = float.NaN; // never equal to anything, so the first value is always raised

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _follow = GetComponent<CameraFollow>();
            if (_leftEdgeChanged == null)
            {
                Debug.LogError($"{nameof(ArenaEdgePublisher)} on '{name}' has no channel.", this);
                enabled = false;
            }
        }

        private void LateUpdate()
        {
            // The follow position has no shake in it, so the zone doesn't tremble with the camera.
            float edge = OrthographicView.WorldToScreen(new Vector2(_leftWallX, 0f), _camera.pixelRect,
                _follow.FollowPosition, _camera.orthographicSize).x;
            if (edge != _lastEdge)
            {
                _lastEdge = edge;
                _leftEdgeChanged.Raise(edge);
            }
        }
    }
}
