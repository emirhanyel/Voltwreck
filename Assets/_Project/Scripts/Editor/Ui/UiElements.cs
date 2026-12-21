using Game.Core.Events;
using Game.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Editor.Ui
{
    /// <summary>The building blocks of the UI: rectangles, texts, panels and buttons in the game's style.</summary>
    /// <remarks>
    /// Nothing here is a raycast target unless it must be, because the touch controls ignore every finger
    /// that lands on a raycast target.
    /// </remarks>
    internal sealed class UiElements
    {
        private readonly UiAssets _assets;

        public UiElements(UiAssets assets)
        {
            _assets = assets;
        }

        /// <summary>An empty object with a RectTransform that fills its parent.</summary>
        public static RectTransform NewRect(Transform parent, string name, params System.Type[] components)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            foreach (System.Type component in components)
            {
                rect.gameObject.AddComponent(component);
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        /// <summary>Fixes a rectangle to one point of its parent, e.g. (0, 1) for the top-left corner.</summary>
        public static RectTransform Pin(RectTransform rect, Vector2 corner, Vector2 position, Vector2 size)
        {
            rect.anchorMin = corner;
            rect.anchorMax = corner;
            rect.pivot = corner;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        /// <summary>A row across the parent, measured from its top.</summary>
        public static RectTransform Row(RectTransform rect, float top, float height, float left = 0f, float right = 0f)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(left, -top - height);
            rect.offsetMax = new Vector2(-right, -top);
            return rect;
        }

        /// <summary>A part of the parent given as fractions, with a margin inside it.</summary>
        public static RectTransform Cell(RectTransform rect, float xMin, float xMax, float yMin, float yMax, float margin)
        {
            rect.anchorMin = new Vector2(xMin, yMin);
            rect.anchorMax = new Vector2(xMax, yMax);
            rect.offsetMin = Vector2.one * margin;
            rect.offsetMax = Vector2.one * -margin;
            return rect;
        }

        /// <summary>A horizontal part of the parent, vertically centered with a fixed height.</summary>
        public static RectTransform Column(RectTransform rect, float xMin, float xMax, float height)
        {
            rect.anchorMin = new Vector2(xMin, 0.5f);
            rect.anchorMax = new Vector2(xMax, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(0f, -height * 0.5f);
            rect.offsetMax = new Vector2(0f, height * 0.5f);
            return rect;
        }

        /// <summary>A one-line text. It shrinks rather than overflows.</summary>
        public static TMP_Text NewText(Transform parent, string name, string content, TMP_FontAsset font, float size,
            Color color, TextAlignmentOptions alignment)
        {
            var text = NewRect(parent, name).gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.enableAutoSizing = true;
            text.fontSizeMax = size;
            text.fontSizeMin = size * 0.5f;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            return text;
        }

        /// <summary>A plain image that fills its parent.</summary>
        public static Image NewImage(Transform parent, string name, Sprite sprite, Color color)
        {
            var image = NewRect(parent, name).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Makes a full-screen object dark and stops clicks and touches from reaching what is behind it.</summary>
        public static Image AddBackdrop(RectTransform root, Color color)
        {
            var image = root.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        /// <summary>A dark panel with one cut corner and a thin accent border.</summary>
        public RectTransform NewPanel(Transform parent, string name, Color accent)
        {
            Image fill = NewSliced(parent, name, _assets.PanelFill, UiTheme.Panel);
            accent.a = UiTheme.BorderAlpha;
            NewSliced(fill.transform, "Border", _assets.PanelBorder, accent);
            return fill.rectTransform;
        }

        /// <summary>
        /// A button that raises a channel. The returned object is its touch area; the visible shape is a child
        /// and can be smaller.
        /// </summary>
        /// <param name="parent">Parent object.</param>
        /// <param name="name">Object name.</param>
        /// <param name="label">Text, or null for none.</param>
        /// <param name="accent">Fill color of a filled button; border and text color of an outlined one.</param>
        /// <param name="isFilled">Filled for the main action, outlined for others.</param>
        /// <param name="channel">Raised on click.</param>
        /// <param name="inset">How much smaller the visible shape is on each side.</param>
        public Button NewButton(Transform parent, string name, string label, Color accent, bool isFilled,
            VoidEventChannelSO channel, Vector2 inset = default)
        {
            // Invisible, but still catches touches.
            Image area = NewImage(parent, name, null, Color.clear);
            area.raycastTarget = true;

            Image shape = NewSliced(area.transform, "Shape", _assets.PanelFill, isFilled ? accent : UiTheme.Panel);
            shape.rectTransform.offsetMin = inset;
            shape.rectTransform.offsetMax = -inset;
            if (!isFilled)
            {
                NewSliced(shape.transform, "Border", _assets.PanelBorder, accent);
            }

            if (!string.IsNullOrEmpty(label))
            {
                NewText(shape.transform, "Label", label, _assets.HeadingFont, UiTheme.ButtonTextSize,
                    isFilled ? UiTheme.Dark : accent, TextAlignmentOptions.Center);
            }

            var button = area.gameObject.AddComponent<Button>();
            button.targetGraphic = shape;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.selectedColor = Color.white;
            colors.highlightedColor = new Color(0.88f, 0.88f, 0.88f);
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            colors.disabledColor = Color.white; // disabled only while a panel slides in; no gray flash
            button.colors = colors;

            SerializedWiring.Set(area.gameObject.AddComponent<ButtonChannelRaiser>(), "_channel", channel);
            return button;
        }

        private static Image NewSliced(Transform parent, string name, Sprite sprite, Color color)
        {
            Image image = NewImage(parent, name, sprite, color);
            image.type = Image.Type.Sliced;
            return image;
        }
    }
}
