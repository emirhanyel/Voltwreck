using UnityEngine;

namespace Game.Services.Audio
{
    /// <summary>
    /// Decides whether audio may run: only in the foreground and, on WebGL, only after the first tap, click or key,
    /// because browsers block sound before that. Pure logic.
    /// </summary>
    public sealed class AudioGate
    {
        private readonly bool _needsInput;
        private bool _hadInput;
        private bool _hasFocus = true;
        private bool _isPaused;

        /// <summary>Creates the gate.</summary>
        /// <param name="needsInput">See <see cref="NeedsInput"/>.</param>
        public AudioGate(bool needsInput)
        {
            _needsInput = needsInput;
        }

        /// <summary>True while audio may run.</summary>
        public bool IsOpen => _hasFocus && !_isPaused && (_hadInput || !_needsInput);

        /// <summary>True while a tap would open the gate, so the caller should look for one.</summary>
        public bool IsWaitingForInput => _needsInput && !IsOpen;

        /// <summary>Whether a platform needs a first input before it plays sound.</summary>
        /// <param name="platform">The running platform, normally <c>Application.platform</c>.</param>
        public static bool NeedsInput(RuntimePlatform platform)
        {
            return platform == RuntimePlatform.WebGLPlayer;
        }

        /// <summary>The app got or lost focus.</summary>
        public void SetFocus(bool hasFocus)
        {
            _hasFocus = hasFocus;
        }

        /// <summary>The app went to the background or came back.</summary>
        public void SetPaused(bool isPaused)
        {
            _isPaused = isPaused;
        }

        /// <summary>
        /// The player tapped, clicked or pressed a key. In a browser that also proves the game has the focus,
        /// in case the browser didn't report it.
        /// </summary>
        public void RegisterInput()
        {
            if (_needsInput)
            {
                _hadInput = true;
                _hasFocus = true;
            }
        }
    }
}
