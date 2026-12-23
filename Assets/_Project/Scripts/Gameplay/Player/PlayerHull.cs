using Game.Gameplay.Enemies;
using UnityEngine;

namespace Game.Gameplay.Player
{
    /// <summary>
    /// Turns the player's hull sprite smoothly toward the move direction. Standing still keeps its angle.
    /// Only visual: the turret and the bullets follow <see cref="PlayerAim"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerHull : MonoBehaviour
    {
        [Tooltip("Child holding the hull sprite, drawn facing +X. Never the root.")]
        [SerializeField] private Transform _hull;

        [Tooltip("Fastest turn, in degrees per second.")]
        [SerializeField, Min(0f)] private float _turnSpeed = 540f;

        private float _angle;

        /// <summary>Turns the hull for this frame. Called by <see cref="PlayerController"/>.</summary>
        public void Tick(Vector2 moveInput, float deltaTime)
        {
            float angle = FacingMath.TurnToward(_angle, moveInput, _turnSpeed * deltaTime);
            if (angle == _angle || _hull == null)
            {
                return;
            }

            _angle = angle;
            _hull.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
