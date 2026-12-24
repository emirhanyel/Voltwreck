using Game.UI.Layout;
using Game.UI.Menu;
using Game.UI.Records;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Game.Editor.Ui.UiElements;

namespace Game.Editor.Ui
{
    /// <summary>Builds the main menu: title, PLAY, SETTINGS, hints and records on the left, the hero picture on the right.</summary>
    internal static class UiMenuBuilder
    {
        private const float ColumnHeight = 780f;
        private const float HeroHeight = 960f; // the picture's edge is only glow, so it may touch the screen's edge
        private const float LogoSize = 176f;

        public static void Build(Transform canvas, UiElements elements, UiAssets assets)
        {
            RectTransform menu = NewRect(canvas, "MainMenu", typeof(CanvasGroup));
            AddBackdrop(menu, UiTheme.MenuDim);
            RectTransform safeArea = NewRect(menu, "SafeArea", typeof(SafeAreaFitter));

            // Columns in fractions of the width, so they also fit a 4:3 tablet. The hero is behind the title.
            Image hero = NewImage(safeArea, "Hero", assets.MenuHero, Color.white);
            hero.preserveAspect = true;
            Column(hero.rectTransform, 0.5f, 0.99f, HeroHeight);
            RectTransform left = Column(NewRect(safeArea, "Left"), 0.05f, 0.53f, ColumnHeight);

            RectTransform title = Row(NewRect(left, "Title"), 0f, 386f);
            BuildLogoLine(title, assets, "Volt", "VOLT", UiTheme.Cyan, 0f);
            BuildLogoLine(title, assets, "Wreck", "WRECK", UiTheme.Orange, 152f);
            TMP_Text tagline = NewText(title, "Tagline", "SURVIVE THE ROBOT WAVES", assets.NumberFont, UiTheme.NumberSize,
                UiTheme.MutedLight, TextAlignmentOptions.Left);
            Row(tagline.rectTransform, 336f, 50f);

            Button play = elements.NewButton(left, "PlayButton", "PLAY", UiTheme.Orange, UiTheme.Dark, assets.PlayRequested);
            Pin((RectTransform)play.transform, new Vector2(0f, 1f), new Vector2(0f, -420f), new Vector2(520f, 160f));
            var playLabel = play.GetComponentInChildren<TMP_Text>();
            playLabel.font = assets.TitleFont;
            playLabel.fontSizeMax = 72f;

            // Right of PLAY. Both fit the column of a 4:3 tablet, which is 798 wide.
            Button settings = elements.NewButton(left, "SettingsButton", "SETTINGS", UiTheme.SecondaryButton, UiTheme.Text,
                assets.SettingsOpenRequested);
            Pin((RectTransform)settings.transform, new Vector2(0f, 1f), new Vector2(540f, -420f), new Vector2(250f, 160f));

            GameObject touchHints = BuildHints(left, assets, "TouchHints",
                "Drag left side to move", "Hold anywhere else to aim and fire");
            GameObject desktopHints = BuildHints(left, assets, "DesktopHints",
                "WASD to move", "Mouse to aim, hold left click to fire");

            // At the bottom, so there is no gap while they are empty.
            BuildRecord(left, assets, "BestScore", RecordKind.Score, "BEST ", 0f, 0.42f);
            BuildRecord(left, assets, "BestTime", RecordKind.Time, "BEST TIME ", 0.42f, 1f);

            TMP_Text version = NewText(safeArea, "Version", "v0.0.0", assets.BodyFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.BottomRight);
            Pin(version.rectTransform, new Vector2(1f, 0f), new Vector2(-30f, 16f), new Vector2(300f, 40f));

            var view = menu.gameObject.AddComponent<MainMenuView>();
            SerializedWiring.Set(view, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(view, "_playButton", play);
            SerializedWiring.Set(view, "_touchHints", touchHints);
            SerializedWiring.Set(view, "_desktopHints", desktopHints);
            SerializedWiring.Set(view, "_versionLabel", version);

            // Only the pictures of the buttons fade in. Their touch areas are the parents, so they work at once.
            var playVisual = play.transform.Find(VisualName).gameObject.AddComponent<CanvasGroup>();
            var settingsVisual = settings.transform.Find(VisualName).gameObject.AddComponent<CanvasGroup>();
            var opening = menu.gameObject.AddComponent<MenuOpening>();
            SerializedWiring.Set(opening, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(opening, "_title", title);
            SerializedWiring.Set(opening, "_hero", hero.rectTransform);
            SerializedWiring.Set(opening, "_playVisual", playVisual);
            SerializedWiring.Set(opening, "_settingsVisual", settingsVisual);
        }

        private static void BuildLogoLine(Transform title, UiAssets assets, string name, string text, Color color, float top)
        {
            TMP_Text line = NewText(title, name, text, assets.TitleFont, LogoSize, color, TextAlignmentOptions.Left);
            line.fontSharedMaterial = assets.TitleOutline;
            Row(line.rectTransform, top, 170f);
        }

        private static void BuildRecord(RectTransform column, UiAssets assets, string name, RecordKind kind, string prefix,
            float xMin, float xMax)
        {
            TMP_Text text = NewText(column, name, string.Empty, assets.NumberFont, UiTheme.NumberSize, UiTheme.Orange,
                TextAlignmentOptions.Left);
            RectTransform rect = Row(text.rectTransform, 724f, 50f);
            rect.anchorMin = new Vector2(xMin, 1f);
            rect.anchorMax = new Vector2(xMax, 1f);
            UiBuilder.AddRecordLabel(text, assets, kind, prefix);
        }

        private static GameObject BuildHints(Transform column, UiAssets assets, string name, string move, string aim)
        {
            const float LineHeight = 46f;
            RectTransform hints = Row(NewRect(column, name), 616f, LineHeight * 2f);
            string[] lines = { move, aim };
            for (int i = 0; i < lines.Length; i++)
            {
                TMP_Text text = NewText(hints, $"Hint_{i + 1}", lines[i], assets.BodyFont, 38f, UiTheme.MutedLight,
                    TextAlignmentOptions.Left);
                Row(text.rectTransform, i * LineHeight, LineHeight);
            }

            return hints.gameObject;
        }
    }
}
