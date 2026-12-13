using System;
using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// A ScriptableObject asset that acts as a shared publish/subscribe channel for a payload of type
    /// <typeparamref name="T"/>. Systems that both reference the same asset can talk to each other
    /// without referencing each other.
    /// </summary>
    /// <remarks>
    /// Unity cannot create assets of a generic type, so make a concrete subclass per payload,
    /// in its own file with the same name, e.g. <c>FloatEventChannelSO : EventChannelSO&lt;float&gt;</c>
    /// with a <c>[CreateAssetMenu]</c> attribute. Raising does not allocate; use struct payloads to avoid boxing.
    /// </remarks>
    /// <typeparam name="T">The payload type.</typeparam>
    public abstract class EventChannelSO<T> : ScriptableObject
    {
        /// <summary>Raised by <see cref="Raise"/>. Subscribe in OnEnable, unsubscribe in OnDisable.</summary>
        public event Action<T> OnEventRaised;

        /// <summary>Notifies every subscriber. Does nothing if there are none.</summary>
        /// <param name="value">The payload passed to subscribers.</param>
        public void Raise(T value)
        {
            OnEventRaised?.Invoke(value);
        }
    }
}
