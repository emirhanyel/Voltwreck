using System;
using UnityEngine;

namespace Game.Gameplay.Enemies.Navigation
{
    /// <summary>
    /// Everything one enemy needs to move around walls and other enemies: a waypoint around the wall in
    /// the way, whether its path and its line of fire are clear, wall sliding and separation. Plain C#;
    /// the world comes in through <see cref="IWallQuery"/> and <see cref="INeighbourQuery"/>.
    /// </summary>
    /// <remarks>
    /// Queries run only on path checks, every <see cref="NavigationSettings.CheckInterval"/> seconds, and the
    /// first check of each life is delayed by a per-enemy offset, so a wave's checks spread over frames.
    /// Between checks the cached results are reused. One exception: reaching a detour corner (a distance
    /// test, no query) triggers a check at once, so the enemy turns the corner without waiting.
    /// Allocates nothing after construction.
    /// </remarks>
    public sealed class NavigationSteering
    {
        // Smallest radius a cast may use, whatever the skin.
        private const float MinCastRadius = 0.01f;

        // Timer slack: 0.1 s made of five 0.02 s float steps leaves a tiny positive remainder.
        private const float TimerEpsilon = 1e-5f;

        private readonly NavigationSettings _settings;
        private readonly IWallQuery _walls;
        private readonly INeighbourQuery _neighbours;
        private readonly DetourPlanner _planner;
        private readonly WallSlide _slide = new WallSlide();
        private readonly Vector2[] _neighbourPositions;
        private readonly float[] _neighbourRadii;
        private Vector2 _tieBreak = Vector2.right;
        private float _untilCheck;
        private bool _probePending;
        private bool _arrivalHandled;

        /// <param name="maxNeighbours">Most neighbours considered for separation.</param>
        public NavigationSteering(NavigationSettings settings, IWallQuery walls, INeighbourQuery neighbours, int maxNeighbours)
        {
            _settings = settings;
            _walls = walls ?? throw new ArgumentNullException(nameof(walls));
            _neighbours = neighbours ?? throw new ArgumentNullException(nameof(neighbours));
            _planner = new DetourPlanner(settings.CornerMargin, settings.CommitSeconds, settings.SwitchCostRatio,
                settings.CornerArriveDistance);
            _neighbourPositions = new Vector2[Mathf.Max(0, maxNeighbours)];
            _neighbourRadii = new float[_neighbourPositions.Length];
            TargetRadius = settings.DefaultTargetRadius;
            Reset(0f, Vector2.right, 1);
        }

        /// <summary>The enemy's radius.</summary>
        public float BodyRadius { get; private set; }

        /// <summary>The target's radius: path checks end where the two would touch.</summary>
        public float TargetRadius { get; private set; }

        /// <summary>Radius of the shots used for <see cref="HasLineOfFire"/>; 0 = this enemy doesn't shoot.</summary>
        public float LineOfFireRadius { get; private set; }

        /// <summary>Where to steer: the goal, or a corner around the wall in the way.</summary>
        public Vector2 Waypoint { get; private set; }

        /// <summary>No wall between the body and the target (as of the last check).</summary>
        public bool HasClearPath { get; private set; }

        /// <summary>
        /// No wall between the enemy and the target for a shot of <see cref="LineOfFireRadius"/> (as of the last
        /// check). Same as <see cref="HasClearPath"/> when the radius is 0.
        /// </summary>
        public bool HasLineOfFire { get; private set; }

        /// <summary>True while walking around a wall.</summary>
        public bool IsDetouring => _planner.HasDetour;

        /// <summary>Push away from nearby enemies, at most 1 long (as of the last check).</summary>
        public Vector2 SeparationPush { get; private set; }

        /// <summary>True if the last <see cref="Update"/> ran a path check.</summary>
        public bool CheckedThisStep { get; private set; }

        /// <summary>Sets the enemy's radius.</summary>
        public void SetBodyRadius(float radius)
        {
            BodyRadius = Mathf.Max(0f, radius);
        }

        /// <summary>Sets the target's radius.</summary>
        public void SetTargetRadius(float radius)
        {
            TargetRadius = Mathf.Max(0f, radius);
        }

        /// <summary>Sets the shot radius for <see cref="HasLineOfFire"/>; 0 turns that check off.</summary>
        public void SetLineOfFireRadius(float radius)
        {
            LineOfFireRadius = Mathf.Max(0f, radius);
        }

        /// <summary>Clears all per-life state. Call on spawn.</summary>
        /// <param name="firstCheckDelay">Seconds until the first check, to spread the checks of many enemies over frames.</param>
        /// <param name="tieBreak">Unit direction to push in when another enemy sits exactly on this one.</param>
        /// <param name="slideSide">Preferred direction (+1 or -1) along a wall hit head-on.</param>
        public void Reset(float firstCheckDelay, Vector2 tieBreak, int slideSide)
        {
            _planner.Reset();
            _slide.Reset(slideSide);
            _untilCheck = Mathf.Max(0f, firstCheckDelay);
            _tieBreak = tieBreak;
            _probePending = false;
            _arrivalHandled = false;
            HasClearPath = true;
            HasLineOfFire = true;
            SeparationPush = Vector2.zero;
            CheckedThisStep = false;
        }

        /// <summary>Advances the timers and, when a check is due, queries walls and neighbours. Call once per physics step, before <see cref="Refine"/>.</summary>
        public void Update(float deltaTime, Vector2 position, Vector2 goal)
        {
            _planner.Tick(deltaTime);
            CheckedThisStep = false;

            _untilCheck -= Mathf.Max(0f, deltaTime);
            if (_untilCheck <= TimerEpsilon)
            {
                // Carry the remainder so the average rate stays at one check per interval.
                _untilCheck = Mathf.Max(_untilCheck + _settings.CheckInterval, TimerEpsilon * 2f);
                Check(position, goal);
            }
            else if (_planner.HasDetour && !_arrivalHandled && HasReached(position, _planner.Waypoint))
            {
                _arrivalHandled = true;
                _untilCheck = _settings.CheckInterval;
                Check(position, goal);
            }

            // Without a detour, follow the goal every step: it moves between checks.
            Waypoint = _planner.HasDetour ? _planner.Waypoint : goal;
        }

        /// <summary>
        /// Adds the separation push to <paramref name="desired"/>, keeps the result at most
        /// <paramref name="speed"/> long, and slides it along a wall ahead.
        /// </summary>
        /// <param name="blocked">True at a dead end (walls ahead and on both sides): the result is then zero.</param>
        public Vector2 Refine(Vector2 position, Vector2 desired, float speed, out bool blocked)
        {
            Vector2 velocity = Vector2.ClampMagnitude(desired + SeparationPush * (_settings.SeparationWeight * speed), speed);

            if (_probePending)
            {
                _probePending = false;
                _slide.Probe(position, CastRadius, velocity, _settings.LookAhead, _walls);
            }

            blocked = !_slide.Apply(ref velocity);
            return velocity;
        }

        private float CastRadius => Mathf.Max(MinCastRadius, BodyRadius - _settings.CastSkin);

        private void Check(Vector2 position, Vector2 goal)
        {
            CheckedThisStep = true;
            _probePending = true;

            Vector2 previousCorner = _planner.Waypoint;
            bool wasDetouring = _planner.HasDetour;
            _planner.Plan(position, goal, BodyRadius, CastRadius, TargetRadius, _walls);
            if (!wasDetouring || _planner.Waypoint != previousCorner)
            {
                _arrivalHandled = false;
            }

            HasClearPath = _planner.PathClear;
            HasLineOfFire = LineOfFireRadius > 0f
                ? _walls.IsPathClear(position, goal, LineOfFireRadius, LineOfFireRadius + TargetRadius, out _)
                : HasClearPath;

            int count = _neighbours.FindNeighbours(position, BodyRadius + _settings.SeparationRange, _neighbourPositions, _neighbourRadii);
            SeparationPush = Separation.Push(
                position, BodyRadius, _neighbourPositions, _neighbourRadii, count, _settings.SeparationRange, _tieBreak);
        }

        private bool HasReached(Vector2 position, Vector2 point)
        {
            float distance = _settings.CornerArriveDistance;
            return (point - position).sqrMagnitude <= distance * distance;
        }
    }
}
