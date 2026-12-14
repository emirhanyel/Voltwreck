using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Raised whenever a character's current or max HP changes (the player's, for the HUD).
    /// Lives in Core so UI can listen without referencing Gameplay.
    /// </summary>
    [CreateAssetMenu(fileName = "HealthChangedChannel", menuName = "Voltwreck/Events/Health Changed Channel")]
    public sealed class HealthChangedEventChannelSO : EventChannelSO<HealthInfo>
    {
    }
}
