using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>Raised after a picked upgrade was applied, with its new stack count.</summary>
    [CreateAssetMenu(fileName = "UpgradePickedChannel", menuName = "Voltwreck/Events/Upgrade Picked Channel")]
    public sealed class UpgradePickedEventChannelSO : EventChannelSO<UpgradeInfo>
    {
    }
}
