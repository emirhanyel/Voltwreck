using Game.Core.Stats;
using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>Moves the player's Rigidbody2D from the move input and the move speed stat.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [DisallowMultipleComponent]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private Rigidbody2D _body;
        private Stat _moveSpeed;
        private Vector2 _moveInput;

        /// <summary>Gives the motor its speed stat. Until then it doesn't move the body.</summary>
        public void Initialize(Stat moveSpeed)
        {
            _moveSpeed = moveSpeed;
        }

        /// <summary>Sets the input to apply on the next physics step.</summary>
        public void SetMoveInput(Vector2 moveInput)
        {
            _moveInput = moveInput;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
        }

        // Physics runs on its own fixed clock: velocity is written here, input is read in Update.
        private void FixedUpdate()
        {
            if (_moveSpeed == null)
            {
                return;
            }

            _body.linearVelocity = TopDownMovement.Velocity(_moveInput, _moveSpeed.Value);
        }

        // Editor-only: called when the component is added or "Reset" is clicked.
        // Configures the body for top-down movement so the scene setup can't get it wrong.
        private void Reset()
        {
            var body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }
}
