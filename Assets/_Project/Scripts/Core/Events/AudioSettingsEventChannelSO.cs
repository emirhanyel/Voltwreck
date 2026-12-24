using UnityEngine;

namespace Game.Core.Events
{
    /// <summary>
    /// Carries the player's audio settings. Two assets use it: one from the saved data to the settings screen, one
    /// back when the player finished a change that should be saved.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioSettingsChannel", menuName = "Voltwreck/Events/Audio Settings Channel")]
    public sealed class AudioSettingsEventChannelSO : EventChannelSO<AudioSettingsInfo>
    {
    }
}
