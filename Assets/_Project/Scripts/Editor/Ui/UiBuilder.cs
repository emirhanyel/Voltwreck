using Game.Core.Events;
using Game.UI.Hud;
using Game.UI.Layout;
using Game.UI.Menu;
using Game.UI.Pause;
using Game.UI.Popups;
using Game.UI.Results;
using Game.UI.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Game.Editor.Ui.UiElements;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Builds the UI hierarchy: HUD, upgrade screen, pause overlay, result panels and main menu, with every reference set.
    /// Positions are canvas units of the 1920 x 1080 reference. A 20:9 phone shows about 2150 x 965 of them,
    /// so everything fits in 900 units of height.
    /// </summary>
    public static class UiBuilder
    {
        private const int SegmentCount = 10;
        private const int BossSegmentCount = 12;
        private const float SegmentGap = 6f;
        private const int UpgradeCardCount = 3;
        private const float Margin = 30f;
        private const int PopupSortingOrder = 20; // above the player, enemies and effects

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        /// <summary>Replaces every child of the canvas except the touch controls.</summary>
        /// <param name="canvas">The root canvas.</param>
        /// <param name="touchControls">Kept, and moved behind everything else. Must be a child of the canvas.</param>
        /// <param name="assets">Everything the UI refers to.</param>
        public static void Build(Transform canvas, Transform touchControls, UiAssets assets)
        {
            for (int i = canvas.childCount - 1; i >= 0; i--)
            {
                Transform child = canvas.GetChild(i);
                if (child != touchControls)
                {
                    Object.DestroyImmediate(child.gameObject);
                }
            }

            // Later siblings are drawn on top, so this order matters.
            touchControls.SetAsFirstSibling();
            var elements = new UiElements(assets);
            BuildHud(canvas, elements, assets);
            BuildUpgradeSelect(canvas, elements, assets);
            BuildPauseOverlay(canvas, elements, assets);
            BuildResultPanel(canvas, elements, assets, isVictory: false);
            BuildResultPanel(canvas, elements, assets, isVictory: true);
            BuildMainMenu(canvas, elements, assets);
        }

        /// <summary>Creates the score popup in the open scene, to be saved as a prefab.</summary>
        public static GameObject CreateScorePopup(TMP_FontAsset font)
        {
            var popup = new GameObject("ScorePopup", typeof(TextMeshPro), typeof(ScorePopup));
            var text = popup.GetComponent<TextMeshPro>();
            text.font = font;
            text.text = "+10";
            text.fontSize = 7f; // in the world, 10 is about one unit high
            text.color = UiTheme.Orange;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.sortingOrder = PopupSortingOrder;
            text.rectTransform.sizeDelta = new Vector2(4f, 1f);
            return popup;
        }

        // ---- HUD ----

        private static void BuildHud(Transform canvas, UiElements elements, UiAssets assets)
        {
            RectTransform hud = NewRect(canvas, "Hud", typeof(SafeAreaFitter), typeof(CanvasGroup), typeof(HudVisibility));
            SerializedWiring.Set(hud.GetComponent<HudVisibility>(), "_phaseChanged", assets.PhaseChanged);

            BuildHealthPanel(hud, elements, assets);
            BuildScorePanel(hud, elements, assets);
            BuildPauseButton(hud, elements, assets);
            BuildBossPanel(hud, elements, assets);
            BuildWaveBanner(hud, assets);
        }

        private static void BuildHealthPanel(Transform hud, UiElements elements, UiAssets assets)
        {
            const float Padding = 24f;
            RectTransform panel = elements.NewPanel(hud, "HealthPanel", UiTheme.Cyan);
            Pin(panel, TopLeft, new Vector2(Margin, -Margin), new Vector2(BarWidth(SegmentCount) + Padding * 2f, 124f));

            TMP_Text title = NewText(panel, "Title", "HP", assets.HeadingFont, UiTheme.LabelSize, UiTheme.Cyan,
                TextAlignmentOptions.Left);
            Row(title.rectTransform, 14f, 46f, Padding, Padding);
            TMP_Text value = NewText(panel, "Value", "100 / 100", assets.NumberFont, UiTheme.NumberSize, UiTheme.Text,
                TextAlignmentOptions.Right);
            Row(value.rectTransform, 14f, 46f, Padding, Padding);

            AddHealthBar(panel, assets, assets.PlayerHealthChanged, value, SegmentCount, Padding, 70f,
                UiTheme.Green, UiTheme.Orange, UiTheme.Red);
        }

        // Between the HP and score panels, also on a 4:3 tablet, and above the wave banner.
        private static void BuildBossPanel(Transform hud, UiElements elements, UiAssets assets)
        {
            const float Padding = 24f;

            RectTransform panel = elements.NewPanel(hud, "BossPanel", UiTheme.Red);
            Pin(panel, TopCenter, new Vector2(0f, -Margin), new Vector2(BarWidth(BossSegmentCount) + Padding * 2f, 92f));

            TMP_Text title = NewText(panel, "Title", "BOSS", assets.HeadingFont, UiTheme.LabelSize, UiTheme.Red,
                TextAlignmentOptions.Left);
            Row(title.rectTransform, 8f, 34f, Padding, Padding);
            TMP_Text value = NewText(panel, "Value", "4200 / 4200", assets.NumberFont, UiTheme.BodySize, UiTheme.Text,
                TextAlignmentOptions.Right);
            Row(value.rectTransform, 8f, 34f, Padding, Padding);

            // Turns red at half HP, where phase 2 starts.
            AddHealthBar(panel, assets, assets.BossHealthChanged, value, BossSegmentCount, Padding, 46f,
                UiTheme.Orange, UiTheme.Red, UiTheme.Red);

            panel.gameObject.AddComponent<CanvasGroup>();
            SerializedWiring.Set(panel.gameObject.AddComponent<HealthBarVisibility>(), "_healthChanged", assets.BossHealthChanged);
        }

        private static float SegmentPitch => UiSpriteFactory.SegmentSize.x - UiSpriteFactory.SegmentLean + SegmentGap;

        private static float BarWidth(int segments)
        {
            return SegmentPitch * (segments - 1) + UiSpriteFactory.SegmentSize.x;
        }

        private static void AddHealthBar(RectTransform panel, UiAssets assets, HealthChangedEventChannelSO channel,
            TMP_Text label, int segments, float left, float top, Color healthy, Color warning, Color critical)
        {
            var lit = new Object[segments];
            for (int i = 0; i < segments; i++)
            {
                Image back = NewImage(panel, $"Segment_{i + 1}", assets.Segment, UiTheme.SegmentBack);
                Pin(back.rectTransform, TopLeft, new Vector2(left + SegmentPitch * i, -top), UiSpriteFactory.SegmentSize);
                lit[i] = NewImage(back.transform, "Lit", assets.Segment, healthy);
            }

            var view = panel.gameObject.AddComponent<SegmentedHealthView>();
            SerializedWiring.Set(view, "_healthChanged", channel);
            SerializedWiring.Set(view, "_segments", lit);
            SerializedWiring.Set(view, "_label", label);
            SerializedWiring.Set(view, "_healthyColor", healthy);
            SerializedWiring.Set(view, "_warningColor", warning);
            SerializedWiring.Set(view, "_criticalColor", critical);
            SerializedWiring.Set(view, "_trailColor", Color.white);
        }

        private static void BuildScorePanel(Transform hud, UiElements elements, UiAssets assets)
        {
            const float Padding = 24f;
            const float PipSize = 28f;

            // Left of the pause button.
            RectTransform panel = elements.NewPanel(hud, "ScorePanel", UiTheme.Cyan);
            Pin(panel, TopRight, new Vector2(-Margin - UiTheme.TouchTarget, -Margin), new Vector2(380f, 172f));

            TMP_Text title = NewText(panel, "Title", "SCORE", assets.HeadingFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.Left);
            Row(title.rectTransform, 14f, 36f, Padding, Padding);

            TMP_Text score = NewText(panel, "Score", "0", assets.NumberFont, 76f, UiTheme.Text, TextAlignmentOptions.Left);
            Pin(score.rectTransform, MiddleLeft, new Vector2(Padding, -2f), new Vector2(300f, 80f));
            var scoreView = score.gameObject.AddComponent<ScoreView>();
            SerializedWiring.Set(scoreView, "_scoreChanged", assets.ScoreChanged);
            SerializedWiring.Set(scoreView, "_label", score);

            TMP_Text kills = NewText(panel, "Kills", "KILLS 0", assets.NumberFont, UiTheme.BodySize, UiTheme.MutedLight,
                TextAlignmentOptions.Left);
            Pin(kills.rectTransform, Vector2.zero, new Vector2(Padding, 12f), new Vector2(150f, 40f));
            var killsView = kills.gameObject.AddComponent<IntLabelView>();
            SerializedWiring.Set(killsView, "_channel", assets.KillsChanged);
            SerializedWiring.Set(killsView, "_label", kills);
            SerializedWiring.Set(killsView, "_format", "KILLS {0}");

            RectTransform pips = NewRect(panel, "WavePips", typeof(HorizontalLayoutGroup), typeof(WavePipsView));
            Pin(pips, BottomRight, new Vector2(-Padding, 18f), new Vector2(180f, PipSize));
            var layout = pips.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleRight;
            layout.spacing = 6f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            Image pip = NewImage(pips, "Pip", assets.PipPending, UiTheme.Muted);
            Pin(pip.rectTransform, Center, Vector2.zero, new Vector2(PipSize, PipSize));
            var view = pips.GetComponent<WavePipsView>();
            SerializedWiring.Set(view, "_waveChanged", assets.WaveChanged);
            SerializedWiring.Set(view, "_template", pip);
            SerializedWiring.Set(view, "_reachedSprite", assets.PipReached);
            SerializedWiring.Set(view, "_pendingSprite", assets.PipPending);
            SerializedWiring.Set(view, "_reachedColor", UiTheme.Cyan);
            SerializedWiring.Set(view, "_pendingColor", UiTheme.Muted);
        }

        private static void BuildPauseButton(Transform hud, UiElements elements, UiAssets assets)
        {
            const float VisibleInset = 17f;
            Button button = elements.NewButton(hud, "PauseButton", null, UiTheme.Cyan, false, assets.PauseRequested,
                Vector2.one * VisibleInset);

            // The touch area reaches closer to the corner than the visible button.
            Pin((RectTransform)button.transform, TopRight, Vector2.one * (VisibleInset - Margin),
                Vector2.one * UiTheme.TouchTarget);

            // No navigation means no selection, so Space or Enter can't press it again during the run.
            button.navigation = new Navigation { mode = Navigation.Mode.None };

            Transform shape = button.targetGraphic.transform;
            var bar = new Vector2(9f, 32f);
            Pin(NewImage(shape, "BarLeft", null, UiTheme.Cyan).rectTransform, Center, new Vector2(-10f, 0f), bar);
            Pin(NewImage(shape, "BarRight", null, UiTheme.Cyan).rectTransform, Center, new Vector2(10f, 0f), bar);
        }

        private static void BuildWaveBanner(Transform hud, UiAssets assets)
        {
            RectTransform banner = NewRect(hud, "WaveBanner", typeof(CanvasGroup), typeof(WaveBannerView));
            // Below the arena's top wall, which is too light behind the text.
            Pin(banner, TopCenter, new Vector2(0f, -125f), new Vector2(560f, 150f));

            TMP_Text wave = NewText(banner, "Wave", "WAVE 1", assets.TitleFont, UiTheme.TitleSize, UiTheme.Orange,
                TextAlignmentOptions.Center);
            Row(wave.rectTransform, 0f, 96f);
            TMP_Text incoming = NewText(banner, "Incoming", "INCOMING", assets.HeadingFont, 36f, UiTheme.Text,
                TextAlignmentOptions.Center);
            incoming.characterSpacing = 20f;
            Row(incoming.rectTransform, 98f, 48f);

            var view = banner.GetComponent<WaveBannerView>();
            SerializedWiring.Set(view, "_waveChanged", assets.WaveChanged);
            SerializedWiring.Set(view, "_waveLabel", wave);
            SerializedWiring.Set(view, "_subtitleLabel", incoming);
        }

        // ---- Upgrades ----

        private static void BuildUpgradeSelect(Transform canvas, UiElements elements, UiAssets assets)
        {
            const float TitleHeight = 100f;
            const float HealthTop = 112f;
            const float HealthHeight = 52f;
            const float CardsTop = 200f;
            const float Gap = 36f;
            var cardSize = new Vector2(480f, 440f);
            float width = cardSize.x * UpgradeCardCount + Gap * (UpgradeCardCount - 1);

            RectTransform root = NewRect(canvas, "UpgradeSelect", typeof(CanvasGroup));
            AddBackdrop(root, UiTheme.MenuDim);
            RectTransform window = Pin(NewRect(root, "Window"), Center, Vector2.zero,
                new Vector2(width, CardsTop + cardSize.y));

            TMP_Text title = NewText(window, "Title", "CHOOSE AN UPGRADE", assets.TitleFont, UiTheme.TitleSize,
                UiTheme.Orange, TextAlignmentOptions.Center);
            Row(title.rectTransform, 0f, TitleHeight);
            TMP_Text health = NewText(window, "Health", "HP 100 / 100", assets.NumberFont, UiTheme.NumberSize,
                UiTheme.Text, TextAlignmentOptions.Center);
            Row(health.rectTransform, HealthTop, HealthHeight);

            // A layout group, so fewer than three cards stay centered.
            RectTransform row = Row(NewRect(window, "Cards", typeof(HorizontalLayoutGroup)), CardsTop, cardSize.y);
            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = Gap;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            var cards = new Object[UpgradeCardCount];
            for (int i = 0; i < UpgradeCardCount; i++)
            {
                cards[i] = BuildUpgradeCard(row, elements, assets, $"Card_{i + 1}", cardSize);
            }

            var view = root.gameObject.AddComponent<UpgradeSelectView>();
            SerializedWiring.Set(view, "_upgradeOffered", assets.UpgradeOffered);
            SerializedWiring.Set(view, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(view, "_upgradeChosen", assets.UpgradeChosen);
            SerializedWiring.Set(view, "_window", window);
            SerializedWiring.Set(view, "_healthLabel", health);
            SerializedWiring.Set(view, "_cards", cards);
        }

        private static UpgradeCardView BuildUpgradeCard(Transform row, UiElements elements, UiAssets assets,
            string name, Vector2 size)
        {
            const float Padding = 32f;
            const float IconSize = 88f;

            RectTransform card = elements.NewPanel(row, name, UiTheme.Cyan);
            Pin(card, Center, Vector2.zero, size);
            card.GetComponent<Image>().raycastTarget = true; // the whole card is the button

            Image icon = NewImage(card, "Icon", assets.PipReached, UiTheme.Cyan);
            Pin(icon.rectTransform, TopCenter, new Vector2(0f, -44f), Vector2.one * IconSize);
            TMP_Text title = NewText(card, "Name", "UPGRADE", assets.HeadingFont, UiTheme.ButtonTextSize, UiTheme.Text,
                TextAlignmentOptions.Center);
            title.fontStyle = FontStyles.UpperCase;
            Row(title.rectTransform, 158f, 50f, Padding, Padding);
            TMP_Text description = NewText(card, "Description", "Effect", assets.BodyFont, UiTheme.NumberSize,
                UiTheme.MutedLight, TextAlignmentOptions.Center);
            description.textWrappingMode = TextWrappingModes.Normal;
            Row(description.rectTransform, 222f, 110f, Padding, Padding);
            TMP_Text stacks = NewText(card, "Stacks", "OWNED 0 / 3", assets.HeadingFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.Center);
            Row(stacks.rectTransform, 366f, 40f, Padding, Padding);

            // The border shows the state, because tinting the dark panel would hardly be visible. Its own color is
            // the upgrade's, and the button multiplies it.
            var border = card.Find("Border").GetComponent<Image>();
            var button = card.gameObject.AddComponent<Button>();
            button.targetGraphic = border;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(1f, 1f, 1f, UiTheme.BorderAlpha);
            colors.disabledColor = colors.normalColor; // disabled only while the screen slides in
            colors.highlightedColor = Color.white;
            colors.selectedColor = Color.white;
            colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
            button.colors = colors;

            var view = card.gameObject.AddComponent<UpgradeCardView>();
            SerializedWiring.Set(view, "_button", button);
            SerializedWiring.Set(view, "_icon", icon);
            SerializedWiring.Set(view, "_border", border);
            SerializedWiring.Set(view, "_nameLabel", title);
            SerializedWiring.Set(view, "_descriptionLabel", description);
            SerializedWiring.Set(view, "_stacksLabel", stacks);
            return view;
        }

        // ---- Pause ----

        private static void BuildPauseOverlay(Transform canvas, UiElements elements, UiAssets assets)
        {
            RectTransform overlay = NewRect(canvas, "PauseOverlay", typeof(CanvasGroup));
            Image backdrop = AddBackdrop(overlay, UiTheme.MenuDim);
            var resume = overlay.gameObject.AddComponent<Button>();
            resume.targetGraphic = backdrop;
            resume.transition = Selectable.Transition.None; // the whole screen must not flash on a press

            TMP_Text title = NewText(overlay, "Title", "PAUSED", assets.TitleFont, 110f, UiTheme.Cyan,
                TextAlignmentOptions.Center);
            Pin(title.rectTransform, Center, new Vector2(0f, 70f), new Vector2(1200f, 130f));
            TMP_Text message = NewText(overlay, "Message", "TAP TO RESUME", assets.HeadingFont, 42f, UiTheme.Text,
                TextAlignmentOptions.Center);
            Pin(message.rectTransform, Center, new Vector2(0f, -40f), new Vector2(1200f, 60f));

            // Small and far below the text, so it isn't hit by accident. As a child of the overlay it gets its
            // clicks first, and the overlay never sees them.
            Button menu = elements.NewButton(overlay, "MenuButton", "MENU", UiTheme.MutedLight, false,
                assets.MenuRequested, new Vector2(15f, 18f));
            Pin((RectTransform)menu.transform, BottomCenter, new Vector2(0f, 60f),
                new Vector2(260f, UiTheme.TouchTarget));

            var view = overlay.gameObject.AddComponent<PauseOverlayView>();
            SerializedWiring.Set(view, "_pauseChanged", assets.PauseChanged);
            SerializedWiring.Set(view, "_resumeRequested", assets.ResumeRequested);
            SerializedWiring.Set(view, "_resumeButton", resume);
            SerializedWiring.Set(view, "_messageLabel", message);
        }

        // ---- Results ----

        private static void BuildResultPanel(Transform canvas, UiElements elements, UiAssets assets, bool isVictory)
        {
            const float Padding = 50f;
            const float GridHeight = 280f;
            const float UpgradesHeight = 40f;
            const float ButtonHeight = 120f;
            const float Gap = 20f;
            const float Width = 900f;
            const float MainButtonShare = 0.62f;

            Color accent = isVictory ? UiTheme.Cyan : UiTheme.Orange;
            RectTransform root = NewRect(canvas, isVictory ? "VictoryPanel" : "GameOverPanel", typeof(CanvasGroup));
            AddBackdrop(root, UiTheme.MenuDim);
            RectTransform window = elements.NewPanel(root, "Window", isVictory ? UiTheme.Cyan : UiTheme.Red);

            TMP_Text label = NewText(window, "Label", isVictory ? "VICTORY" : "RUN OVER", assets.HeadingFont, 32f,
                isVictory ? UiTheme.Cyan : UiTheme.Red, TextAlignmentOptions.Center);
            label.characterSpacing = 20f;
            Row(label.rectTransform, 40f, 42f, Padding, Padding);
            TMP_Text title = NewText(window, "Title", isVictory ? "ARENA CLEARED" : "GAME OVER", assets.TitleFont,
                UiTheme.TitleSize, UiTheme.Text, TextAlignmentOptions.Center);
            Row(title.rectTransform, 84f, 100f, Padding, Padding);

            float top = 190f;
            TMP_Text subtitle = null;
            if (!isVictory)
            {
                subtitle = NewText(window, "Subtitle", "You reached wave 1 of 5", assets.BodyFont, 38f,
                    UiTheme.MutedLight, TextAlignmentOptions.Center);
                Row(subtitle.rectTransform, top, 50f, Padding, Padding);
                top += 50f;
            }

            top += Gap;
            RectTransform grid = Row(NewRect(window, "Stats"), top, GridHeight, Padding, Padding);
            TMP_Text score = BuildStat(grid, assets, "Score", "SCORE", 0, 1);
            TMP_Text kills = BuildStat(grid, assets, "Kills", "KILLS", 1, 1);
            TMP_Text time = BuildStat(grid, assets, "Time", "TIME", 0, 0);
            TMP_Text fourth = isVictory
                ? BuildStat(grid, assets, "HealthLeft", "HP LEFT", 1, 0)
                : BuildStat(grid, assets, "Wave", "WAVE", 1, 0);
            top += GridHeight + Gap * 0.5f;

            TMP_Text upgrades = NewText(window, "Upgrades", string.Empty, assets.BodyFont, UiTheme.BodySize,
                UiTheme.MutedLight, TextAlignmentOptions.Center);
            Row(upgrades.rectTransform, top, UpgradesHeight, Padding, Padding);
            top += UpgradesHeight + Gap * 0.5f;

            RectTransform buttons = Row(NewRect(window, "Buttons"), top, ButtonHeight, Padding, Padding);
            Button main = elements.NewButton(buttons, isVictory ? "PlayAgainButton" : "RetryButton",
                isVictory ? "PLAY AGAIN" : "RETRY", accent, true, assets.RestartRequested);
            Cell((RectTransform)main.transform, 0f, MainButtonShare, 0f, 1f, 10f);
            Button menu = elements.NewButton(buttons, "MenuButton", "MENU", UiTheme.MutedLight, false, assets.MenuRequested);
            Cell((RectTransform)menu.transform, MainButtonShare, 1f, 0f, 1f, 10f);

            Pin(window, Center, Vector2.zero, new Vector2(Width, top + ButtonHeight + Padding));

            var view = root.gameObject.AddComponent<RunResultPanelView>();
            SerializedWiring.Set(view, "_runEnded", assets.RunEnded);
            SerializedWiring.Set(view, "_isVictory", isVictory);
            SerializedWiring.Set(view, "_window", window);
            SerializedWiring.Set(view, "_scoreLabel", score);
            SerializedWiring.Set(view, "_killsLabel", kills);
            SerializedWiring.Set(view, "_timeLabel", time);
            SerializedWiring.Set(view, "_fourthStatLabel", fourth);
            SerializedWiring.Set(view, "_upgradesLabel", upgrades);
            SerializedWiring.Set(view, "_mainButton", main);
            if (subtitle != null)
            {
                SerializedWiring.Set(view, "_subtitleLabel", subtitle);
            }
        }

        // One cell of the 2 x 2 grid. Row 1 is the upper one, because anchors count from the bottom.
        private static TMP_Text BuildStat(Transform grid, UiAssets assets, string name, string label, int column, int row)
        {
            Image cell = NewImage(grid, name, null, UiTheme.StatCell);
            Cell(cell.rectTransform, column * 0.5f, (column + 1) * 0.5f, row * 0.5f, (row + 1) * 0.5f, 10f);

            TMP_Text caption = NewText(cell.transform, "Label", label, assets.HeadingFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.Center);
            Row(caption.rectTransform, 12f, 34f);
            TMP_Text value = NewText(cell.transform, "Value", "0", assets.NumberFont, 60f, UiTheme.Text,
                TextAlignmentOptions.Center);
            Row(value.rectTransform, 46f, 64f);
            return value;
        }

        // ---- Main menu ----

        private static void BuildMainMenu(Transform canvas, UiElements elements, UiAssets assets)
        {
            RectTransform menu = NewRect(canvas, "MainMenu", typeof(CanvasGroup));
            AddBackdrop(menu, UiTheme.MenuDim);
            RectTransform safeArea = NewRect(menu, "SafeArea", typeof(SafeAreaFitter));

            // Columns in fractions of the width, so they also fit a 4:3 tablet.
            RectTransform left = Column(NewRect(safeArea, "Left"), 0.05f, 0.53f, 640f);
            string cyan = ColorUtility.ToHtmlStringRGB(UiTheme.Cyan);
            string orange = ColorUtility.ToHtmlStringRGB(UiTheme.Orange);
            TMP_Text logo = NewText(left, "Logo", $"<color=#{cyan}>VOLT</color><color=#{orange}>WRECK</color>",
                assets.TitleFont, 150f, Color.white, TextAlignmentOptions.Left);
            Row(logo.rectTransform, 0f, 170f);
            TMP_Text tagline = NewText(left, "Tagline", "SURVIVE THE ROBOT WAVES", assets.HeadingFont, 36f,
                UiTheme.MutedLight, TextAlignmentOptions.Left);
            tagline.characterSpacing = 8f;
            Row(tagline.rectTransform, 174f, 50f);

            Button play = elements.NewButton(left, "PlayButton", "PLAY", UiTheme.Orange, true, assets.PlayRequested);
            Pin((RectTransform)play.transform, TopLeft, new Vector2(0f, -290f), new Vector2(520f, 160f));
            var playLabel = play.GetComponentInChildren<TMP_Text>();
            playLabel.font = assets.TitleFont;
            playLabel.fontSizeMax = 72f;

            GameObject touchHints = BuildHints(left, assets, "TouchHints",
                "Drag left side to move", "Hold anywhere else to aim & fire");
            GameObject desktopHints = BuildHints(left, assets, "DesktopHints",
                "WASD to move", "Mouse to aim, hold left click to fire");

            BuildEnemyList(safeArea, elements, assets);

            TMP_Text version = NewText(safeArea, "Version", "v0.0.0", assets.BodyFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.BottomRight);
            Pin(version.rectTransform, BottomRight, new Vector2(-Margin, 16f), new Vector2(300f, 40f));

            var view = menu.gameObject.AddComponent<MainMenuView>();
            SerializedWiring.Set(view, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(view, "_playButton", play);
            SerializedWiring.Set(view, "_touchHints", touchHints);
            SerializedWiring.Set(view, "_desktopHints", desktopHints);
            SerializedWiring.Set(view, "_versionLabel", version);
        }

        private static GameObject BuildHints(Transform column, UiAssets assets, string name, string move, string aim)
        {
            RectTransform hints = Row(NewRect(column, name), 500f, 110f);
            string[] lines = { move, aim };
            for (int i = 0; i < lines.Length; i++)
            {
                RectTransform row = Row(NewRect(hints, $"Hint_{i + 1}"), i * 56f, 50f);
                Image bullet = NewImage(row, "Bullet", assets.PipReached, UiTheme.Cyan);
                Pin(bullet.rectTransform, MiddleLeft, new Vector2(4f, 0f), new Vector2(20f, 20f));
                TMP_Text text = NewText(row, "Text", lines[i], assets.BodyFont, 40f, UiTheme.Text, TextAlignmentOptions.Left);
                text.rectTransform.offsetMin = new Vector2(42f, 0f);
            }

            return hints.gameObject;
        }

        private static void BuildEnemyList(Transform safeArea, UiElements elements, UiAssets assets)
        {
            RectTransform panel = Column(elements.NewPanel(safeArea, "EnemyPanel", UiTheme.Cyan), 0.57f, 0.95f, 600f);
            TMP_Text title = NewText(panel, "Title", "KNOW YOUR ENEMY", assets.HeadingFont, 36f, UiTheme.Cyan,
                TextAlignmentOptions.Left);
            Row(title.rectTransform, 34f, 48f, 36f, 36f);

            BuildEnemy(panel, assets, 0, assets.Chaser, UiTheme.Chaser, "CHASER", "Runs straight at you.");
            BuildEnemy(panel, assets, 1, assets.Gunner, UiTheme.Gunner, "GUNNER", "Keeps its distance and shoots.");
            BuildEnemy(panel, assets, 2, assets.Charger, UiTheme.Charger, "CHARGER", "Winds up, then dashes. Sidestep!");
        }

        private static void BuildEnemy(Transform panel, UiAssets assets, int index, Sprite sprite, Color tint,
            string name, string text)
        {
            RectTransform row = Row(NewRect(panel, name), 106f + index * 156f, 140f, 36f, 36f);
            Image icon = NewImage(row, "Icon", sprite, tint);
            icon.preserveAspect = true;
            Pin(icon.rectTransform, MiddleLeft, Vector2.zero, new Vector2(130f, 90f));

            // Preserve Aspect aligns the sprite to the pivot; centered, the narrow and wide robots line up.
            icon.rectTransform.pivot = Center;
            icon.rectTransform.anchoredPosition = new Vector2(65f, 0f);

            TMP_Text title = NewText(row, "Name", name, assets.HeadingFont, 34f, tint, TextAlignmentOptions.Left);
            Row(title.rectTransform, 24f, 44f, 160f);
            TMP_Text description = NewText(row, "Description", text, assets.BodyFont, UiTheme.BodySize, UiTheme.MutedLight,
                TextAlignmentOptions.Left);
            Row(description.rectTransform, 70f, 44f, 160f);
        }
    }
}
