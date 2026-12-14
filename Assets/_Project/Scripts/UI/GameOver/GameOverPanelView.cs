using Game.Core.Events;
using Game.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI.GameOver
{
    /// <summary>
    /// Game Over panel: hidden until the run ends, then shows the outcome (VICTORY / GAME OVER),
    /// final score, kills and run time.
    /// The Restart button only raises a channel; the game manager decides what restarting means.
    /// </summary>
    /// <remarks>
    /// Hidden with a CanvasGroup instead of SetActive, so this component stays enabled and subscribed.
    /// uGUI buttons keep working at time scale 0 because UI uses unscaled time.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class GameOverPanelView : MonoBehaviour
    {
        [Header("Channels")]
        [SerializeField] private RunEndedEventChannelSO _runEnded;
        [SerializeField] private VoidEventChannelSO _restartRequested;

        [Header("Widgets")]
        [SerializeField] private TMP_Text _scoreLabel;
        [SerializeField] private TMP_Text _killsLabel;
        [SerializeField] private TMP_Text _timeLabel;
        [SerializeField] private Button _restartButton;
        [Tooltip("Optional: shows the victory or defeat title.")]
        [SerializeField] private TMP_Text _titleLabel;

        [Header("Titles")]
        [SerializeField] private string _victoryTitle = "VICTORY";
        [SerializeField] private string _defeatTitle = "GAME OVER";

        [Header("Formats ({0} is the value)")]
        [SerializeField] private string _scoreFormat = "SCORE {0}";
        [SerializeField] private string _killsFormat = "KILLS {0}";
        [SerializeField] private string _timePrefix = "TIME ";

        private CanvasGroup _group;
        private bool _isValid;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _isValid = _runEnded != null && _restartRequested != null && _scoreLabel != null
                && _killsLabel != null && _timeLabel != null && _restartButton != null;
            if (!_isValid)
            {
                Debug.LogError($"{nameof(GameOverPanelView)} on '{name}' has unassigned references.", this);
            }

            SetVisible(false);
        }

        private void OnEnable()
        {
            if (!_isValid)
            {
                return;
            }

            _runEnded.OnEventRaised += OnRunEnded;
            _restartButton.onClick.AddListener(OnRestartClicked);
        }

        private void OnDisable()
        {
            if (!_isValid)
            {
                return;
            }

            _runEnded.OnEventRaised -= OnRunEnded;
            _restartButton.onClick.RemoveListener(OnRestartClicked);
        }

        private void OnRunEnded(RunSummary summary)
        {
            if (_titleLabel != null)
            {
                _titleLabel.text = summary.Won ? _victoryTitle : _defeatTitle;
            }

            _scoreLabel.SetText(_scoreFormat, summary.Score);
            _killsLabel.SetText(_killsFormat, summary.Kills);
            _timeLabel.text = _timePrefix + TimeFormat.MinutesSeconds(summary.DurationSeconds); // once per run

            SetVisible(true);

            // Lets keyboard/gamepad press Restart without a pointer.
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(_restartButton.gameObject);
            }
        }

        private void OnRestartClicked()
        {
            _restartButton.interactable = false; // no double restart
            _restartRequested.Raise();
        }

        private void SetVisible(bool visible)
        {
            _group.alpha = visible ? 1f : 0f;
            _group.interactable = visible;
            _group.blocksRaycasts = visible;
        }
    }
}
