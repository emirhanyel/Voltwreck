using Game.UI.Common;
using Game.UI.Layout;
using Game.UI.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Game.Editor.Ui.UiElements;

namespace Game.Editor.Ui
{
    /// <summary>Builds the settings screen: a window with one row for the music, one for the sounds, and BACK.</summary>
    internal static class UiSettingsBuilder
    {
        private const float Padding = 50f;
        private const float Width = 1100f;
        private const float TitleHeight = 100f;
        private const float ButtonHeight = 120f;
        private const float RowHeight = 120f;
        private const float RowGap = 20f;

        // Parts of a row, from its left edge. The window leaves 1000 units for it.
        private const float LabelWidth = 210f;
        private const float ToggleLeft = 220f;
        private const float ToggleWidth = 160f;
        private const float SliderLeft = 410f;
        private const float SliderRight = 140f;
        private const float PercentWidth = 125f;

        private const int VolumeSteps = 20; // 5% each
        private const float KnobSize = 64f;
        private const float KnobInset = 14f; // of its dark center
        private const float TrackHeight = 22f;

        public static void Build(Transform canvas, UiElements elements, UiAssets assets)
        {
            RectTransform panel = NewRect(canvas, "SettingsPanel", typeof(CanvasGroup));
            AddBackdrop(panel, UiTheme.ScreenDim);
            RectTransform safeArea = NewRect(panel, "SafeArea", typeof(SafeAreaFitter));
            RectTransform window = elements.NewPlate(safeArea, "Window", UiTheme.Window, UiTheme.Cyan);

            TMP_Text title = NewText(window, "Title", "SETTINGS", assets.TitleFont, UiTheme.TitleSize, UiTheme.Text,
                TextAlignmentOptions.Center);
            Row(title.rectTransform, Padding, TitleHeight, Padding, Padding);

            float top = Padding + TitleHeight + 30f;
            VolumeRowView music = BuildRow(window, elements, assets, "MusicRow", "MUSIC", top);
            top += RowHeight + RowGap;
            VolumeRowView sfx = BuildRow(window, elements, assets, "SoundRow", "SOUND", top);
            top += RowHeight + 30f;
            Button back = elements.NewButton(window, "BackButton", "BACK", UiTheme.Orange, UiTheme.Dark,
                assets.SettingsCloseRequested);
            Row((RectTransform)back.transform, top, ButtonHeight, 300f, 300f);
            Pin(window, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Width, top + ButtonHeight + Padding));

            LinkVertically(music.Toggle, music.GetComponentInChildren<VolumeSlider>(), sfx.Toggle,
                sfx.GetComponentInChildren<VolumeSlider>(), back);

            var view = panel.gameObject.AddComponent<SettingsView>();
            SerializedWiring.Set(view, "_openRequested", assets.SettingsOpenRequested);
            SerializedWiring.Set(view, "_closeRequested", assets.SettingsCloseRequested);
            SerializedWiring.Set(view, "_settingsLoaded", assets.AudioSettingsLoaded);
            SerializedWiring.Set(view, "_settingsChanged", assets.AudioSettingsChanged);
            SerializedWiring.Set(view, "_musicVolumeChanged", assets.MusicVolumeChanged);
            SerializedWiring.Set(view, "_sfxVolumeChanged", assets.SfxVolumeChanged);
            SerializedWiring.Set(view, "_uiClicked", assets.UiClicked);
            SerializedWiring.Set(view, "_music", music);
            SerializedWiring.Set(view, "_sfx", sfx);
        }

        private static VolumeRowView BuildRow(Transform window, UiElements elements, UiAssets assets, string name,
            string caption, float top)
        {
            RectTransform row = Row(NewRect(window, name), top, RowHeight, Padding, Padding);
            TMP_Text label = NewText(row, "Label", caption, assets.HeadingFont, UiTheme.ButtonTextSize, UiTheme.Text,
                TextAlignmentOptions.Left);
            FromLeft(label.rectTransform, 0f, LabelWidth);

            Image toggleArea = NewTouchArea(row, "Toggle");
            FromLeft(toggleArea.rectTransform, ToggleLeft, ToggleWidth);
            RectTransform visual = NewRect(toggleArea.transform, VisualName);
            visual.offsetMin = new Vector2(0f, 10f);
            visual.offsetMax = new Vector2(0f, -10f);
            Image face = elements.AddLippedFace(visual, UiTheme.Cyan, out Image lip);
            TMP_Text state = NewText(face.transform, "Label", "ON", assets.HeadingFont, UiTheme.ButtonTextSize, UiTheme.Dark,
                TextAlignmentOptions.Center);
            var toggle = toggleArea.gameObject.AddComponent<Toggle>();
            toggle.isOn = true;
            StyleStates(toggle, face);
            var press = toggleArea.gameObject.AddComponent<ButtonPress>();
            SerializedWiring.Set(press, "_face", face.rectTransform);
            SerializedWiring.Set(press, "_depth", UiTheme.LipHeight);

            VolumeSlider slider = BuildSlider(row, assets);
            TMP_Text percent = NewText(row, "Percent", "100%", assets.NumberFont, UiTheme.NumberSize, UiTheme.Text,
                TextAlignmentOptions.Right);
            RectTransform percentRect = percent.rectTransform;
            percentRect.anchorMin = new Vector2(1f, 0f);
            percentRect.offsetMin = new Vector2(-PercentWidth, 0f);

            var view = row.gameObject.AddComponent<VolumeRowView>();
            SerializedWiring.Set(view, "_toggle", toggle);
            SerializedWiring.Set(view, "_slider", slider);
            SerializedWiring.Set(view, "_percentLabel", percent);
            SerializedWiring.Set(view, "_stateLabel", state);
            SerializedWiring.Set(view, "_face", face);
            SerializedWiring.Set(view, "_lip", lip);
            SerializedWiring.Set(view, "_fill", slider.fillRect.GetComponent<Image>());
            SerializedWiring.Set(view, "_onColor", UiTheme.Cyan);
            SerializedWiring.Set(view, "_offColor", UiTheme.SecondaryButton);
            SerializedWiring.Set(view, "_onTextColor", UiTheme.Dark);
            SerializedWiring.Set(view, "_offTextColor", UiTheme.Text);
            return view;
        }

        // The whole height of the row reacts to a finger; the visible track is much thinner.
        private static VolumeSlider BuildSlider(Transform row, UiAssets assets)
        {
            Image area = NewTouchArea(row, "Slider");
            area.rectTransform.offsetMin = new Vector2(SliderLeft, 0f);
            area.rectTransform.offsetMax = new Vector2(-SliderRight, 0f);

            // Shorter than the touch area by half a knob on each side, so the knob stays inside it.
            RectTransform track = Centered(NewSliced(area.transform, "Track", assets.CellFill, UiTheme.StatCell).rectTransform,
                TrackHeight);
            RectTransform fill = NewSliced(track, "Fill", assets.CellFill, UiTheme.Cyan).rectTransform;
            RectTransform knobArea = Centered(NewRect(area.transform, "KnobArea"), KnobSize);
            Image knob = NewImage(knobArea, "Knob", assets.CircleFill, UiTheme.Text);
            knob.rectTransform.sizeDelta = new Vector2(KnobSize, 0f);
            Image center = NewImage(knob.transform, "Center", assets.CircleFill, UiTheme.Window);
            center.rectTransform.offsetMin = Vector2.one * KnobInset;
            center.rectTransform.offsetMax = Vector2.one * -KnobInset;

            var slider = area.gameObject.AddComponent<VolumeSlider>();
            slider.fillRect = fill;
            slider.handleRect = knob.rectTransform;
            slider.minValue = 0f;
            slider.maxValue = VolumeSteps;
            slider.wholeNumbers = true;
            slider.value = VolumeSteps;
            StyleStates(slider, knob);
            return slider;
        }

        private static RectTransform Centered(RectTransform rect, float height)
        {
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(1f, 0.5f);
            rect.offsetMin = new Vector2(KnobSize * 0.5f, -height * 0.5f);
            rect.offsetMax = new Vector2(-KnobSize * 0.5f, height * 0.5f);
            return rect;
        }

        private static void FromLeft(RectTransform rect, float left, float width)
        {
            rect.anchorMax = new Vector2(0f, 1f);
            rect.offsetMin = new Vector2(left, 0f);
            rect.offsetMax = new Vector2(left + width, 0f);
        }

        // Up and down stay inside the window: Unity's automatic navigation would also find the buttons behind it.
        // Left and right stay free, so they move the sliders.
        private static void LinkVertically(params Selectable[] items)
        {
            for (int i = 0; i < items.Length; i++)
            {
                items[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = items[(i + items.Length - 1) % items.Length],
                    selectOnDown = items[(i + 1) % items.Length],
                };
            }
        }
    }
}
