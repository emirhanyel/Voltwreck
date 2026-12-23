using Game.Core.Events;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>Fades its panel while the player or the boss is under it. The rules live in <see cref="PanelFade"/>.</summary>
    /// <remarks>
    /// Owns the alpha of its CanvasGroup, so nothing else may set it. The canvas is Screen Space - Overlay, where
    /// world corners are screen pixels.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HudPanelFader : MonoBehaviour
    {
        [SerializeField] private ScreenPositionEventChannelSO _playerMoved;
        [SerializeField] private ScreenPositionEventChannelSO _bossMoved;

        [Tooltip("Alpha while someone is under the panel.")]
        [SerializeField, Range(0f, 1f)] private float _coveringAlpha = 0.35f;
        [Tooltip("Seconds to fade out, and back in.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 0.15f;

        private readonly Vector3[] _corners = new Vector3[4];
        private RectTransform _rect;
        private CanvasGroup _group;
        private PanelFade _fade;
        private ScreenPositionInfo _player;
        private ScreenPositionInfo _boss;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            _group = GetComponent<CanvasGroup>();
            _fade = new PanelFade(_coveringAlpha, _fadeSeconds);
            if (_playerMoved == null || _bossMoved == null)
            {
                Debug.LogError($"{nameof(HudPanelFader)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
            }
        }

        private void OnEnable()
        {
            _playerMoved.OnEventRaised += OnPlayerMoved;
            _bossMoved.OnEventRaised += OnBossMoved;
        }

        private void OnDisable()
        {
            if (_playerMoved != null)
            {
                _playerMoved.OnEventRaised -= OnPlayerMoved;
            }

            if (_bossMoved != null)
            {
                _bossMoved.OnEventRaised -= OnBossMoved;
            }
        }

        private void LateUpdate()
        {
            // Every frame, because the safe area can move the panel. Fills the cached array, so nothing is allocated.
            _rect.GetWorldCorners(_corners);
            Vector2 min = _corners[0]; // bottom left
            Vector2 max = _corners[2]; // top right
            bool isCovering = (_player.IsPresent && PanelFade.Covers(min, max, _player.Position))
                || (_boss.IsPresent && PanelFade.Covers(min, max, _boss.Position));

            // Unscaled, so a hit-stop doesn't stretch the fade.
            float alpha = _fade.Tick(isCovering, Time.unscaledDeltaTime);
            if (alpha != _group.alpha)
            {
                _group.alpha = alpha;
            }
        }

        private void OnPlayerMoved(ScreenPositionInfo info)
        {
            _player = info;
        }

        private void OnBossMoved(ScreenPositionInfo info)
        {
            _boss = info;
        }
    }
}
