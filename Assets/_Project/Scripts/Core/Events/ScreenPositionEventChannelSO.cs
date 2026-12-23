using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>Raised when a character's center moves on the screen, and when the character leaves the scene.</summary>
    [CreateAssetMenu(fileName = "ScreenPositionChannel", menuName = "Voltwreck/Events/Screen Position Channel")]
    public sealed class ScreenPositionEventChannelSO : EventChannelSO<ScreenPositionInfo>
    {
    }
}
