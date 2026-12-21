using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Smoothly follows a target on the XY plane, keeping the camera's own Z and its view inside the arena.
    /// On an axis where the arena is smaller than the view, the camera stays centered on it.
    /// A stand-in until Cinemachine is added (it is not installed).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [Tooltip("Seconds to roughly catch up with the target. 0 = locked to it.")]
        [SerializeField, Min(0f)] private float _smoothTime = 0.15f;

        [Tooltip("World area to keep the view inside, including the walls. "
            + "Drawn as a yellow rectangle while the camera is selected.")]
        [SerializeField] private Rect _arenaBounds = new Rect(-10.5f, -6.5f, 21f, 13f);

        [Tooltip("Optional. Its offset is added on top of the follow position.")]
        [SerializeField] private CameraShake _shake;

        // The smoothed position without shake. Smoothing from transform.position instead would feed
        // the shake back into the follow, and the two would fight.
        private Vector3 _followPosition;
        private Vector3 _velocity;
        private Camera _camera;

        /// <summary>Where the camera is without shake.</summary>
        public Vector2 FollowPosition => _followPosition;

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _followPosition = ClampToArena(transform.position); // no glide in from outside at the start
        }

        // LateUpdate runs after all Updates and after the target's interpolated physics pose
        // has been applied, so the camera doesn't lag a frame or jitter.
        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (deltaTime > 0f)
            {
                // Clamping the goal, not the result, keeps the smoothing when the camera reaches an edge.
                Vector3 goal = ClampToArena(_target.position);
                goal.z = _followPosition.z;
                _followPosition = Vector3.SmoothDamp(_followPosition, goal, ref _velocity, _smoothTime);
            }

            // Also while frozen, so a shake cleared on Game Over re-centers the camera.
            Vector2 offset = _shake != null ? _shake.Advance(deltaTime) : Vector2.zero;
            transform.position = _followPosition + (Vector3)offset;
        }

        private Vector3 ClampToArena(Vector3 position)
        {
            // Read every time: the aspect changes when the window is resized.
            Vector2 halfSize = OrthographicView.HalfSize(_camera.orthographicSize, _camera.aspect);
            Vector2 clamped = CameraClamp.Clamp(position, halfSize, _arenaBounds);
            return new Vector3(clamped.x, clamped.y, position.z);
        }

        // Editor-only: shows the bounds in the Scene view.
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(_arenaBounds.center, _arenaBounds.size);
        }
    }
}
