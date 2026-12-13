using UnityEngine;

namespace Game.Gameplay.Cameras
{
    /// <summary>
    /// Smoothly follows a target on the XY plane, keeping the camera's own Z.
    /// A stand-in until Cinemachine is added (it is not installed).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;

        [Tooltip("Seconds to roughly catch up with the target. 0 = locked to it.")]
        [SerializeField, Min(0f)] private float _smoothTime = 0.15f;

        private Vector3 _velocity;

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        // LateUpdate runs after all Updates and after the target's interpolated physics pose
        // has been applied, so the camera doesn't lag a frame or jitter.
        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 position = transform.position;
            Vector3 targetPosition = _target.position;
            var goal = new Vector3(targetPosition.x, targetPosition.y, position.z);
            transform.position = Vector3.SmoothDamp(position, goal, ref _velocity, _smoothTime);
        }
    }
}
