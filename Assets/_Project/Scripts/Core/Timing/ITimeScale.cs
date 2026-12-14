namespace Game.Core.Timing
{
    /// <summary>
    /// The global game speed (1 = normal, 0 = frozen). An interface so game states can set it
    /// without touching <c>UnityEngine.Time</c>, and tests can use a fake.
    /// </summary>
    public interface ITimeScale
    {
        /// <summary>Current time scale. Not negative.</summary>
        float Value { get; set; }
    }
}
