using UnityEngine;

namespace Game.UI.Layout
{
    /// <summary>
    /// Shrinks this RectTransform to the device's safe area, so notches, punch-hole cameras and
    /// rounded corners never cover the HUD. Put it on a full-screen child of the Canvas and parent
    /// the HUD to it.
    /// </summary>
    /// <remarks>
    /// Re-checks every frame (a rect compare, no allocation) because flipping a landscape phone
    /// moves the notch to the other side.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        private void Awake()
        {
            _rect = (RectTransform)transform;
        }

        private void OnEnable()
        {
            Apply();
        }

        private void Update()
        {
            if (Screen.safeArea != _lastSafeArea
                || Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
            {
                Apply();
            }
        }

        private void Apply()
        {
            _lastSafeArea = Screen.safeArea;
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

            SafeAreaMath.ToAnchors(_lastSafeArea, _lastScreenSize, out Vector2 min, out Vector2 max);
            _rect.anchorMin = min;
            _rect.anchorMax = max;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}
