using UnityEngine;

namespace Game.Gameplay.Enemies
{
    /// <summary>
    /// Smoothly rotates the enemy's visual child toward the direction given by the
    /// <see cref="IFacingSource"/> on the same GameObject. Sprites must face +X at rotation 0.
    /// </summary>
    /// <remarks>
    /// Only the child rotates, never the root with its Rigidbody2D and collider. It writes only the
    /// child's rotation and <see cref="TelegraphCue"/> only its scale, so both can share one child.
    /// Turns with scaled <c>Time.deltaTime</c>, so it freezes while the game is paused.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class EnemyFacing : MonoBehaviour, IEnemyBehaviour
    {
        [Tooltip("Child holding the sprite. Never the root or anything with a collider.")]
        [SerializeField] private Transform _visual;

        [Tooltip("Fastest turn, in degrees per second.")]
        [SerializeField, Min(0f)] private float _turnSpeed = 540f;

        private IFacingSource _source;
        private float _angle;
        private bool _canRotate;
        private bool _isActive;

        public void Initialize(EnemyStats stats)
        {
            _source = GetComponent<IFacingSource>();
            if (_source == null)
            {
                Debug.LogWarning($"{nameof(EnemyFacing)} on '{name}' found no {nameof(IFacingSource)}; it will only face the target on spawn.", this);
            }

            _canRotate = IsSafeToRotate(_visual);
            if (!_canRotate)
            {
                Debug.LogError($"{nameof(EnemyFacing)} on '{name}' needs a visual child without physics; it won't turn.", this);
            }
        }

        public void OnSpawn(Transform target)
        {
            // Snaps straight to the target instead of asking the source: the motor's own OnSpawn may
            // run after this one, depending on the component order on the prefab.
            Vector2 toTarget = target != null ? (Vector2)(target.position - transform.position) : Vector2.zero;
            FacingMath.TryGetAngle(toTarget, out float angle);
            SetAngle(angle);
            _isActive = true;
        }

        public void OnDespawn()
        {
            _isActive = false;
            SetAngle(0f);
        }

        private void Update()
        {
            if (!_isActive || _source == null)
            {
                return;
            }

            float angle = FacingMath.TurnToward(_angle, _source.FacingDirection, _turnSpeed * Time.deltaTime);
            if (angle != _angle)
            {
                SetAngle(angle);
            }
        }

        private void SetAngle(float angle)
        {
            _angle = angle;
            if (_canRotate)
            {
                _visual.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private bool IsSafeToRotate(Transform visual)
        {
            return visual != null
                && visual != transform
                && !visual.TryGetComponent(out Collider2D _)
                && !visual.TryGetComponent(out Rigidbody2D _);
        }

        // Editor-only: fills in the child that holds the sprite.
        private void Reset()
        {
            SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.transform != transform)
            {
                _visual = spriteRenderer.transform;
            }
        }
    }
}
