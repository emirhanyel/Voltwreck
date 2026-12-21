namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Tuning values for enemy navigation, built by <see cref="NavigationConfigSO.ToSettings"/>. A plain
    /// struct so the logic and its tests don't depend on a ScriptableObject.
    /// </summary>
    public readonly struct NavigationSettings
    {
        public NavigationSettings(
            float checkInterval, float cornerMargin, float commitSeconds, float switchCostRatio,
            float cornerArriveDistance, float lookAhead, float castSkin, float grazeTolerance,
            float separationRange, float separationWeight, float defaultTargetRadius)
        {
            CheckInterval = checkInterval;
            CornerMargin = cornerMargin;
            CommitSeconds = commitSeconds;
            SwitchCostRatio = switchCostRatio;
            CornerArriveDistance = cornerArriveDistance;
            LookAhead = lookAhead;
            CastSkin = castSkin;
            GrazeTolerance = grazeTolerance;
            SeparationRange = separationRange;
            SeparationWeight = separationWeight;
            DefaultTargetRadius = defaultTargetRadius;
        }

        /// <summary>Seconds between two wall and neighbour checks.</summary>
        public float CheckInterval { get; }

        /// <summary>Extra clearance, past the body radius, kept from a wall's corners when walking around it.</summary>
        public float CornerMargin { get; }

        /// <summary>Seconds an enemy keeps the wall end it picked before it may switch to the other end.</summary>
        public float CommitSeconds { get; }

        /// <summary>After the commitment, it switches ends only if the other costs less than this fraction of the current one.</summary>
        public float SwitchCostRatio { get; }

        /// <summary>Within this distance of a detour corner, it counts as reached and the route is checked again right away.</summary>
        public float CornerArriveDistance { get; }

        /// <summary>How far ahead of its movement an enemy looks for walls to slide along.</summary>
        public float LookAhead { get; }

        /// <summary>Casts use the body radius minus this, so a wall the body already touches isn't hit by every cast.</summary>
        public float CastSkin { get; }

        /// <summary>A hit counts only if dot(normal, direction) is below minus this; shallower hits are grazes the body slides past.</summary>
        public float GrazeTolerance { get; }

        /// <summary>Other enemies closer than this (surface to surface) push the enemy away.</summary>
        public float SeparationRange { get; }

        /// <summary>Strength of the separation push, as a fraction of the move speed.</summary>
        public float SeparationWeight { get; }

        /// <summary>Target radius used when the target has no CircleCollider2D.</summary>
        public float DefaultTargetRadius { get; }
    }
}
