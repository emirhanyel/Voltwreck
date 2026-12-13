using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.UI.Touch
{
    /// <summary>
    /// Shows the on-screen sticks only where there is a touchscreen (phones, tablets, mobile browsers),
    /// so desktop players don't see them.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TouchControlsVisibility : MonoBehaviour
    {
        [Tooltip("The object holding the on-screen sticks. Not this object itself.")]
        [SerializeField] private GameObject _controlsRoot;

        [Tooltip("Show the sticks in the Editor even without a touchscreen, to test them with the mouse.")]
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
