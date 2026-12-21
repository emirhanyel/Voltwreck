using Game.Core.Events;
using Game.UI.Common;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>Shows the HUD only during a run (playing or paused), not in the menu or on the result panels.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HudVisibility : MonoBehaviour
    {
        [SerializeField] private GamePhaseChangedEventChannelSO _phaseChanged;

        private CanvasGroup _group;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            if (_phaseChanged == null)
            {
                Debug.LogError($"{nameof(HudVisibility)} on '{name}' has no channel.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _phaseChanged.OnEventRaised += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (_phaseChanged != null)
            {
                _phaseChanged.OnEventRaised -= OnPhaseChanged;
            }
        }

        private void OnPhaseChanged(GamePhase phase)
        {
            _group.SetShown(phase == GamePhase.Playing || phase == GamePhase.Paused);
        }
    }
}
