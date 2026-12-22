using Game.Core.Events;
using Game.UI.Common;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>Shows a health bar only while its owner is alive: from the first HP report until 0. Used for the boss.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HealthBarVisibility : MonoBehaviour
    {
        [SerializeField] private HealthChangedEventChannelSO _healthChanged;

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false); // only its alpha changes later, so it never blocks raycasts
            if (_healthChanged == null)
            {
                Debug.LogError($"{nameof(HealthBarVisibility)} on '{name}' has no channel.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _healthChanged.OnEventRaised += OnHealthChanged;
        }

        private void OnDisable()
        {
            if (_healthChanged != null)
            {
                _healthChanged.OnEventRaised -= OnHealthChanged;
            }
        }

        private void OnHealthChanged(HealthInfo info)
        {
            _group.alpha = info.Current > 0f ? 1f : 0f;
        }
    }
}
