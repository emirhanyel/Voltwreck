using Game.Core.Events;
using Game.Gameplay.Cameras;
using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>Rotates the weapon pivot toward the aim. The math lives in <see cref="AimResolver"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerAim : MonoBehaviour
    {
        [Tooltip("Camera used to turn the mouse or finger position into a world position.")]
        [SerializeField] private Camera _camera;

        [Tooltip("Child transform that rotates to face the aim. Its +X axis is 'forward'.")]
        [SerializeField] private Transform _weaponPivot;

        private AimResolver _resolver;
        private AimSource _source = AimSource.Stick;
        private Vector2 _direction = Vector2.right;

        /// <summary>Current normalized aim direction.</summary>
        public Vector2 Direction => _direction;

        /// <summary>True when the aim stick is pushed past the auto-fire threshold or a finger aims.</summary>
        public bool AutoFire { get; private set; }

        public void Initialize(float aimDeadzone, float autoFireThreshold)
        {
            _resolver = new AimResolver(aimDeadzone, autoFireThreshold);
        }

        /// <summary>Updates the aim for this frame and rotates the pivot.</summary>
        public void Tick(Vector2 aimStick, bool lastAimInputWasPointer, Vector2 pointerScreenPosition,
            AimTouchInfo touch, Vector2 moveInput)
        {
            if (_resolver == null)
            {
                return;
            }

            _source = _resolver.SelectSource(_source, lastAimInputWasPointer, aimStick);

            Vector2 origin = _weaponPivot.position;
            Vector2 pointerWorld = origin;

            // A held finger wins for as long as it is down; _source keeps what to go back to.
            AimSource source = touch.IsHeld ? AimSource.Touch : _source;
            if (source == AimSource.Touch)
            {
                pointerWorld = OrthographicView.ScreenToWorld(touch.ScreenPosition, _camera.pixelRect,
                    _camera.transform.position, _camera.orthographicSize);
            }
            else if (source == AimSource.Pointer && AimResolver.IsValidPointer(pointerScreenPosition))
            {
                // Without a valid position the pointer stays on the pivot, which keeps the last direction.
                pointerWorld = ScreenToWorld(pointerScreenPosition);
            }

            AimResult result = _resolver.Resolve(source, aimStick, pointerWorld, origin, moveInput, _direction);
            _direction = result.Direction;
            AutoFire = result.AutoFire;

            _weaponPivot.rotation = Quaternion.Euler(0f, 0f, AimResolver.ToAngleDegrees(_direction));
        }

        private Vector2 ScreenToWorld(Vector2 screenPosition)
        {
            // z = distance from the camera to the gameplay plane (z = 0).
            float depth = -_camera.transform.position.z;
            return _camera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
        }
    }
}
