using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>Raised with the player's records when the scene starts and after every run that ended.</summary>
    [CreateAssetMenu(fileName = "RunRecordsChannel", menuName = "Voltwreck/Events/Run Records Channel")]
    public sealed class RunRecordsEventChannelSO : EventChannelSO<RunRecords>
    {
    }
}
