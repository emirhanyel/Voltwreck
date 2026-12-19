using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.UI.Touch
{
    /// <summary>
    /// Enables the touch controls only where there is a touchscreen (phones, tablets, mobile browsers),
    /// so they never run on a desktop without one.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TouchControlsVisibility : MonoBehaviour
    {
        [Tooltip("The object holding the touch controls. Not this object itself.")]
        [SerializeField] private GameObject _controlsRoot;

        [Tooltip("Enable the touch controls in the Editor even without a touchscreen. Test them with the Device Simulator.")]
        [SerializeField] private bool _forceShowInEditor;

        private void Start()
        {
            if (_controlsRoot == null)
            {
                Debug.LogError($"{nameof(TouchControlsVisibility)} on '{name}' has no controls root.", this);
                return;
            }

            bool hasTouch = Application.isMobilePlatform || Touchscreen.current != null;
            bool forced = Application.isEditor && _forceShowInEditor;
            _controlsRoot.SetActive(hasTouch || forced);
        }
    }
}
