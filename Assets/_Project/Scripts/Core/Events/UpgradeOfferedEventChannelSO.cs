using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>Raised when the player gets to choose an upgrade, with the choices.</summary>
    [CreateAssetMenu(fileName = "UpgradeOfferedChannel", menuName = "Voltwreck/Events/Upgrade Offered Channel")]
    public sealed class UpgradeOfferedEventChannelSO : EventChannelSO<UpgradeOffer>
    {
    }
}
