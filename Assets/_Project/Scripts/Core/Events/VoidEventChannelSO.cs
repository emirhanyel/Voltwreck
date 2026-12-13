using System;
using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// An event channel with no payload, for signals like "wave cleared" or "player died".
    /// See <see cref="EventChannelSO{T}"/> for the pattern.
    /// </summary>
    [CreateAssetMenu(fileName = "VoidEventChannel", menuName = "Voltwreck/Events/Void Event Channel")]
    public sealed class VoidEventChannelSO : ScriptableObject
    {
        /// <summary>Raised by <see cref="Raise"/>. Subscribe in OnEnable, unsubscribe in OnDisable.</summary>
        public event Action OnEventRaised;

        /// <summary>Notifies every subscriber. Does nothing if there are none.</summary>
        public void Raise()
        {
            OnEventRaised?.Invoke();
        }
    }
}
