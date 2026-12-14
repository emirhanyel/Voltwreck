using Game.Core.Events;
using TMPro;
using UnityEngine;

namespace Game.UI.Hud
{
    /// <summary>
    /// HP bar: stretches a fill RectTransform from the left edge to the health ratio, and optionally
    /// shows "current/max". Listens to a <see cref="HealthChangedEventChannelSO"/>, so it knows nothing
    /// about the player.
    /// </summary>
    /// <remarks>
    /// The fill is resized through its anchors instead of <c>Image.fillAmount</c>, so it works with a
    /// plain Image that has no sprite. Updates allocate nothing.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class HealthBarView : MonoBehaviour
    {
        [SerializeField] private HealthChangedEventChannelSO _healthChanged;

        [Tooltip("Child of the bar background, anchored to its left edge and stretched vertically.")]
        [SerializeField] private RectTransform _fill;

        [Tooltip("Optional text showing current/max HP.")]
        [SerializeField] private TMP_Text _label;

        private void OnEnable()
        {
            if (_healthChanged == null || _fill == null)
            {
                Debug.LogError($"{nameof(HealthBarView)} on '{name}' has unassigned references.", this);
                return;
            }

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
            Vector2 anchorMax = _fill.anchorMax;
            anchorMax.x = info.Normalized;
            _fill.anchorMax = anchorMax;

            if (_label != null)
            {
                // Ceil, so a sliver of HP left never reads as 0. SetText formats without allocating.
                _label.SetText("{0}/{1}", Mathf.Ceil(info.Current), Mathf.Ceil(info.Max));
            }
        }
    }
}
