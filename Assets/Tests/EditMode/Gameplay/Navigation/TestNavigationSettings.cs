using Game.Gameplay.Enemies.Navigation;

namespace Game.Tests.EditMode.Gameplay.Navigation
{
    /// <summary>The NavigationConfigSO defaults, for tests that don't load the asset.</summary>
    internal static class TestNavigationSettings
    {
        public const float CheckInterval = 0.1f;
        public const float CornerMargin = 0.25f;
        public const float CommitSeconds = 0.8f;
        public const float SwitchCostRatio = 0.75f;
        public const float CornerArriveDistance = 0.3f;
        public const float LookAhead = 0.8f;
        public const float CastSkin = 0.05f;
        public const float GrazeTolerance = 0.3f;
        public const float SeparationRange = 0.6f;
        public const float SeparationWeight = 0.35f;
        public const float DefaultTargetRadius = 0.5f;

        public static NavigationSettings Default => new NavigationSettings(
            CheckInterval, CornerMargin, CommitSeconds, SwitchCostRatio, CornerArriveDistance,
            LookAhead, CastSkin, GrazeTolerance, SeparationRange, SeparationWeight, DefaultTargetRadius);
    }
}
