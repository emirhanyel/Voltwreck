using Game.Core.Events;
using Game.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI.Results
{
    /// <summary>
    /// A result panel: slides up when a run ends with its outcome and shows the stats. The scene has two,
    /// one for a lost run (fourth stat: wave) and one for a won run (fourth stat: HP left).
    /// The records on it are separate <see cref="Records.RecordLabel"/>s. Its buttons raise channels through <see cref="ButtonChannelRaiser"/>s.
    /// </summary>
    /// <remarks>
    /// Uses unscaled time, because the game is frozen (time scale 0) by then. The buttons work only after
    /// the slide, so a player still tapping to shoot doesn't press one by accident.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class RunResultPanelView : MonoBehaviour
    {
        [SerializeField] private RunEndedEventChannelSO _runEnded;

        [Tooltip("On: shown for a won run. Off: shown for a lost run.")]
        [SerializeField] private bool _isVictory;

        [Header("Widgets")]
        [Tooltip("The part that slides. The dimmed background around it only fades.")]
        [SerializeField] private RectTransform _window;
        [SerializeField] private TMP_Text _scoreLabel;
        [SerializeField] private TMP_Text _killsLabel;
        [SerializeField] private TMP_Text _timeLabel;
        [Tooltip("HP left on the victory panel, wave reached on the other.")]
        [SerializeField] private TMP_Text _fourthStatLabel;
        [Tooltip("The upgrades picked in the run, in one line. Optional.")]
        [SerializeField] private TMP_Text _upgradesLabel;
        [Tooltip("Selected for keyboard and gamepad.")]
        [SerializeField] private Button _mainButton;
        [Tooltip("Optional.")]
        [SerializeField] private TMP_Text _subtitleLabel;
        [Tooltip("TextMeshPro SetText format; {0} is the wave reached, {1} the total.")]
        [SerializeField] private string _subtitleFormat = "You reached wave {0} of {1}";

        [Header("Slide")]
        [SerializeField, Min(0.01f)] private float _slideDuration = 0.35f;
        [Tooltip("How far below its place it starts, in canvas units.")]
        [SerializeField, Min(0f)] private float _slideDistance = 240f;

        private readonly char[] _buffer = new char[NumberFormat.MaxLength];
        private CanvasGroup _group;
        private Vector2 _restPosition;
        private float _slideTime;
        private bool _isSliding;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _group.SetShown(false);
            if (_runEnded == null || _window == null || _scoreLabel == null || _killsLabel == null
                || _timeLabel == null || _fourthStatLabel == null || _mainButton == null)
            {
                Debug.LogError($"{nameof(RunResultPanelView)} on '{name}' has unassigned references.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _restPosition = _window.anchoredPosition;
        }

        private void OnEnable()
        {
            _runEnded.OnEventRaised += OnRunEnded;
        }

        private void OnDisable()
        {
            if (_runEnded != null)
            {
                _runEnded.OnEventRaised -= OnRunEnded;
            }
        }

        private void Update()
        {
            if (!_isSliding)
            {
                return;
            }

            _slideTime += Time.unscaledDeltaTime;
            ApplySlide(_slideTime / _slideDuration);
            if (_slideTime >= _slideDuration)
            {
                _isSliding = false;
                _group.interactable = true;
                UiSelection.Select(_mainButton);
            }
        }

        private void OnRunEnded(RunSummary summary)
        {
            if (summary.Won != _isVictory)
            {
                return;
            }

            _scoreLabel.SetText(_buffer, 0, NumberFormat.WriteGrouped(summary.Score, _buffer));
            _killsLabel.SetText(_buffer, 0, NumberFormat.WriteGrouped(summary.Kills, _buffer));
            _timeLabel.text = TimeFormat.MinutesSecondsTenths(summary.DurationTenths); // once per run
            if (_isVictory)
            {
                _fourthStatLabel.SetText("{0} / {1}", Mathf.Ceil(summary.Health.Current), Mathf.Ceil(summary.Health.Max));
            }
            else
            {
                _fourthStatLabel.SetText("{0} / {1}", summary.Wave.Number, summary.Wave.Total);
            }

            if (_upgradesLabel != null)
            {
                _upgradesLabel.text = UpgradeListFormat.OneLine(summary.Upgrades); // once per run
            }

            if (_subtitleLabel != null)
            {
                _subtitleLabel.SetText(_subtitleFormat, summary.Wave.Number, summary.Wave.Total);
            }

            _group.SetShown(true);
            _group.interactable = false; // until the slide ends
            _slideTime = 0f;
            _isSliding = true;
            ApplySlide(0f);
        }

        private void ApplySlide(float progress)
        {
            float eased = UiEase.OutCubic(progress);
            _group.alpha = eased;
            _window.anchoredPosition = _restPosition + Vector2.down * (_slideDistance * (1f - eased));
        }
    }
}
