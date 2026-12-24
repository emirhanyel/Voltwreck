using Game.Services.Audio;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Bootstrap.Audio
{
    /// <summary>
    /// Scene object that runs the <see cref="AudioEngine"/>: ticks it, and tells it about focus, background and the
    /// first tap. Which event makes which sound is up to <see cref="GameAudioEvents"/>.
    /// </summary>
    /// <remarks>
    /// It survives scene loads, because RESTART, RETRY and MENU reload the scene: the click would be cut off and
    /// the music would start over. The copy in the reloaded scene removes itself.
    /// Runs its LateUpdate after the game's, so sounds of a frame play in that frame.
    /// </remarks>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GameAudioEvents))]
    public sealed class GameAudio : MonoBehaviour
    {
        [SerializeField] private SoundLibrarySO _library;

        // Only tells a copy that it is one. Nothing else can reach the running object.
        private static bool _isRunning;

        private AudioEngine _engine;
        private GameAudioEvents _events;

        /// <summary>For tests. Null in a copy that is about to be destroyed.</summary>
        internal AudioEngine Engine => _engine;

        // Statics survive when "Enter Play Mode Options" skips the domain reload; this resets the flag at the
        // start of every play session.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSessionState()
        {
            _isRunning = false;
        }

        private void Awake()
        {
            if (_isRunning)
            {
                gameObject.SetActive(false); // Destroy only happens at the end of the frame
                Destroy(gameObject);
                return;
            }

            if (_library == null)
            {
                Debug.LogError($"{nameof(GameAudio)} on '{name}' has no sound library.", this);
                enabled = false; // Unity then skips OnEnable
                return;
            }

            _isRunning = true;
            transform.SetParent(null); // DontDestroyOnLoad only works on root objects
            DontDestroyOnLoad(gameObject);
            _engine = new AudioEngine(_library, transform, AudioGate.NeedsInput(Application.platform));
            _events = GetComponent<GameAudioEvents>();
            _events.Bind(_engine);
            ApplyGate();
        }

        private void OnEnable()
        {
            Application.focusChanged += OnFocusChanged;
        }

        private void OnDisable()
        {
            Application.focusChanged -= OnFocusChanged;
        }

        private void OnDestroy()
        {
            if (_engine == null)
            {
                return;
            }

            _events.Unbind();
            AudioListener.pause = false; // global, like the time scale
            _isRunning = false;
        }

        private void LateUpdate()
        {
            // Before the tick: the tap that unlocks the sound may also be the click of a button.
            if (_engine.IsWaitingForInput && WasAnythingPressed())
            {
                _engine.RegisterInput();
                ApplyGate();
            }

            _engine.Tick(Time.unscaledDeltaTime);
        }

        // Unity message: Android and iOS going to the background and coming back.
        private void OnApplicationPause(bool paused)
        {
            if (_engine != null)
            {
                _engine.SetPaused(paused);
                ApplyGate();
            }
        }

        private void OnFocusChanged(bool hasFocus)
        {
            _engine.SetFocus(hasFocus);
            ApplyGate();
        }

        // Pauses every AudioSource at once, music and sounds.
        private void ApplyGate()
        {
            AudioListener.pause = !_engine.IsOpen;
        }

        private static bool WasAnythingPressed()
        {
            UnityEngine.InputSystem.Pointer pointer = UnityEngine.InputSystem.Pointer.current;
            Keyboard keyboard = Keyboard.current;
            return (pointer != null && pointer.press.wasPressedThisFrame)
                || (keyboard != null && keyboard.anyKey.wasPressedThisFrame);
        }
    }
}
