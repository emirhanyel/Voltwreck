using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Navigation tuning shared by all enemy types (and the boss), referenced by each enemy prefab's
    /// <see cref="EnemyNavigator"/>. Sizes come from each enemy's own collider, so one asset fits all.
    /// </summary>
    [CreateAssetMenu(fileName = "NavigationConfig", menuName = "Voltwreck/Navigation Config")]
    public sealed class NavigationConfigSO : ScriptableObject
    {
        [Header("Checks")]
        [Tooltip("Seconds between two wall and neighbour checks per enemy (0.1 = 10 per second).")]
        [SerializeField, Min(0.02f)] private float _checkInterval = 0.1f;

        [Header("Walking around walls")]
        [Tooltip("Extra clearance from a wall's corners, past the body radius.")]
        [SerializeField, Min(0f)] private float _cornerMargin = 0.25f;

        [Tooltip("Seconds an enemy keeps the wall end it picked, so it doesn't flip between the two ends.")]
        [SerializeField, Min(0f)] private float _commitSeconds = 0.8f;

        [Tooltip("After the commitment, it switches ends only if the other end's path is shorter than this fraction of the current one.")]
        [SerializeField, Range(0.1f, 1f)] private float _switchCostRatio = 0.75f;

        [Tooltip("Within this distance of a detour corner, it counts as reached and the route is checked again right away.")]
        [SerializeField, Min(0.01f)] private float _cornerArriveDistance = 0.3f;

        [Header("Wall sliding")]
        [Tooltip("How far ahead of its movement an enemy looks for a wall to slide along.")]
        [SerializeField, Min(0f)] private float _lookAhead = 0.8f;

        [Tooltip("Casts use the body radius minus this, so a wall the body already touches doesn't block every direction.")]
        [SerializeField, Min(0f)] private float _castSkin = 0.05f;

        [Tooltip("A wall hit counts only if it faces the movement more than this (dot of normal and direction below minus this). Shallower hits are grazes the body slides past.")]
        [SerializeField, Range(0f, 0.9f)] private float _grazeTolerance = 0.3f;

        [Header("Separation")]
        [Tooltip("Other enemies closer than this, surface to surface, push the enemy away.")]
        [SerializeField, Min(0f)] private float _separationRange = 0.6f;

        [Tooltip("Strength of that push, as a fraction of the move speed. Top speed is never exceeded.")]
        [SerializeField, Range(0f, 1f)] private float _separationWeight = 0.35f;

        [Header("Target")]
        [Tooltip("Target radius used when the target has no CircleCollider2D.")]
        [SerializeField, Min(0f)] private float _defaultTargetRadius = 0.5f;

        /// <summary>These values as a plain struct for <see cref="NavigationSteering"/>.</summary>
        public NavigationSettings ToSettings()
        {
            return new NavigationSettings(
                _checkInterval, _cornerMargin, _commitSeconds, _switchCostRatio, _cornerArriveDistance,
                _lookAhead, _castSkin, _grazeTolerance, _separationRange, _separationWeight, _defaultTargetRadius);
        }
    }
}
