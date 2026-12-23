using Game.UI.Touch;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Gives the on-screen joystick the Volt Lab look. The touch controls are not rebuilt with the rest of the UI, so
    /// this only changes sprites and colors and adds two outlines. Sizes, positions and input stay as they are.
    /// </summary>
    /// <remarks>Aiming has no joystick on screen, so there is only the move stick to style.</remarks>
    internal static class UiStickStyler
    {
        /// <summary>Name of the outline added to the base and to the knob.</summary>
        public const string OutlineName = "Outline";

        /// <summary>Styles the stick. Safe to run repeatedly.</summary>
        public static void Apply(Transform touchControls, UiAssets assets)
        {
            // As a MonoBehaviour: the stick's own base class is in the Input System, which this assembly does not reference.
            var stick = SerializedWiring.Get<MonoBehaviour>(touchControls.GetComponent<TouchInputRouter>(), "_moveStick");
            Style(SerializedWiring.Get<RectTransform>(stick, "_ring"), assets, UiTheme.StickBase, UiTheme.StickRing);
            Style(SerializedWiring.Get<RectTransform>(stick, "_knob"), assets, UiTheme.StickKnob, UiTheme.StickKnobRing);
        }

        private static void Style(RectTransform circle, UiAssets assets, Color fill, Color outline)
        {
            var image = circle.GetComponent<Image>();
            image.sprite = assets.CircleFill;
            image.color = fill;

            Transform existing = circle.Find(OutlineName);
            Image ring = existing != null
                ? existing.GetComponent<Image>()
                : UiElements.NewImage(circle, OutlineName, null, outline);
            ring.sprite = assets.CircleRing;
            ring.color = outline;
            ring.transform.SetAsFirstSibling(); // the knob is a child of the base and must stay in front
        }
    }
}
