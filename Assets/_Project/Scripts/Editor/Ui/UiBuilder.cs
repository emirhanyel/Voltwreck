using Game.Core.Events;
using Game.UI.Common;
using Game.UI.Hud;
using Game.UI.Layout;
using Game.UI.Pause;
using Game.UI.Popups;
using Game.UI.Records;
using Game.UI.Results;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Game.Editor.Ui.UiElements;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Builds the UI hierarchy: HUD, upgrade screen, pause overlay, result panels, main menu and settings, with every reference set.
    /// Positions are canvas units of the 1920 x 1080 reference. A 20:9 phone shows about 2150 x 965 of them,
    /// so everything fits in 900 units of height.
    /// </summary>
    public static class UiBuilder
    {
        private const int SegmentCount = 10;
        private const int BossSegmentCount = 12;
        private const float SegmentGap = 6f;
        private const int ConfettiCount = 40;
        private const float Margin = 30f;
        private const int PopupSortingOrder = 20; // above the player, enemies and effects

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopRight = new Vector2(1f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 MiddleLeft = new Vector2(0f, 0.5f);
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);

        /// <summary>Replaces every child of the canvas except the touch controls, which only get their look.</summary>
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
            UiStickStyler.Apply(touchControls, assets);
            var elements = new UiElements(assets);
            BuildHud(canvas, elements, assets);
            UiUpgradeBuilder.Build(canvas, elements, assets);
            BuildWindows(canvas, elements, assets);
        }

        /// <summary>The screens that stop the game, in drawing order.</summary>
        internal static void BuildWindows(Transform canvas, UiElements elements, UiAssets assets)
        {
            BuildPauseOverlay(canvas, elements, assets);
            BuildResultPanel(canvas, elements, assets, isVictory: false);
            BuildResultPanel(canvas, elements, assets, isVictory: true);
            UiMenuBuilder.Build(canvas, elements, assets);
            UiSettingsBuilder.Build(canvas, elements, assets); // last, because it opens on top of the menu and the pause window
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
            AddFader(panel, assets);
        }

        // Between the HP and score panels, also on a 4:3 tablet, and above the wave banner.
        private static void BuildBossPanel(Transform hud, UiElements elements, UiAssets assets)
        {
            const float Padding = 24f;

            // Two objects, because each one's CanvasGroup has its own owner: whether there is a boss, and the fade.
            RectTransform root = NewRect(hud, "BossPanel", typeof(CanvasGroup), typeof(HealthBarVisibility));
            Pin(root, TopCenter, new Vector2(0f, -Margin), new Vector2(BarWidth(BossSegmentCount) + Padding * 2f, 92f));
            SerializedWiring.Set(root.GetComponent<HealthBarVisibility>(), "_healthChanged", assets.BossHealthChanged);
            RectTransform panel = elements.NewPanel(root, "Panel", UiTheme.Red);

            TMP_Text title = NewText(panel, "Title", "BOSS", assets.HeadingFont, UiTheme.LabelSize, UiTheme.Red,
                TextAlignmentOptions.Left);
            Row(title.rectTransform, 8f, 34f, Padding, Padding);
            TMP_Text value = NewText(panel, "Value", "4200 / 4200", assets.NumberFont, UiTheme.BodySize, UiTheme.Text,
                TextAlignmentOptions.Right);
            Row(value.rectTransform, 8f, 34f, Padding, Padding);

            // Turns red at half HP, where phase 2 starts.
            AddHealthBar(panel, assets, assets.BossHealthChanged, value, BossSegmentCount, Padding, 46f,
                UiTheme.Orange, UiTheme.Red, UiTheme.Red);

            AddFader(panel, assets);
        }

        // Fades the panel while the player or the boss is under it.
        private static void AddFader(RectTransform panel, UiAssets assets)
        {
            panel.gameObject.AddComponent<CanvasGroup>();
            var fader = panel.gameObject.AddComponent<HudPanelFader>();
            SerializedWiring.Set(fader, "_playerMoved", assets.PlayerMoved);
            SerializedWiring.Set(fader, "_bossMoved", assets.BossMoved);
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

            RectTransform pips = NewRect(panel, "WavePips", typeof(WavePipsView));
            Pin(pips, BottomRight, new Vector2(-Padding, 18f), new Vector2(180f, PipSize));
            AddRowLayout(pips, TextAnchor.MiddleRight, 6f);

            Image pip = NewImage(pips, "Pip", assets.PipPending, UiTheme.Muted);
            Pin(pip.rectTransform, Center, Vector2.zero, new Vector2(PipSize, PipSize));
            var view = pips.GetComponent<WavePipsView>();
            SerializedWiring.Set(view, "_waveChanged", assets.WaveChanged);
            SerializedWiring.Set(view, "_template", pip);
            SerializedWiring.Set(view, "_reachedSprite", assets.PipReached);
            SerializedWiring.Set(view, "_pendingSprite", assets.PipPending);
            SerializedWiring.Set(view, "_reachedColor", UiTheme.Cyan);
            SerializedWiring.Set(view, "_pendingColor", UiTheme.Muted);
            AddFader(panel, assets);
        }

        private static void BuildPauseButton(Transform hud, UiElements elements, UiAssets assets)
        {
            const float VisibleInset = 17f;
            Button button = elements.NewOutlinedButton(hud, "PauseButton", UiTheme.Cyan, assets.PauseRequested,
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
            Pin(banner, TopCenter, new Vector2(0f, -125f), new Vector2(760f, 160f)); // below the boss bar

            // Behind the text, which would be hard to read over the boss.
            NewSliced(banner, "Strip", assets.PlateFill, UiTheme.BannerStrip);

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

        // ---- Pause ----

        private static void BuildPauseOverlay(Transform canvas, UiElements elements, UiAssets assets)
        {
            const float Padding = 50f;
            const float TitleHeight = 100f;
            const float TitleGap = 30f;
            const float ButtonHeight = 120f;
            const float ButtonGap = 20f;
            const float Width = 640f;

            RectTransform overlay = NewRect(canvas, "PauseOverlay", typeof(CanvasGroup));
            BuildResumeBackdrop(overlay, assets);

            RectTransform safeArea = NewRect(overlay, "SafeArea", typeof(SafeAreaFitter));
            RectTransform window = elements.NewPlate(safeArea, "Window", UiTheme.Window, UiTheme.Cyan);
            window.GetComponent<Image>().raycastTarget = true; // a tap between the buttons must not reach the backdrop

            TMP_Text title = NewText(window, "Title", "PAUSED", assets.TitleFont, UiTheme.TitleSize, UiTheme.Text,
                TextAlignmentOptions.Center);
            Row(title.rectTransform, Padding, TitleHeight, Padding, Padding);

            float top = Padding + TitleHeight + TitleGap;
            Button resume = elements.NewButton(window, "ResumeButton", "RESUME", UiTheme.Orange, UiTheme.Dark,
                assets.ResumeRequested);
            Row((RectTransform)resume.transform, top, ButtonHeight, Padding, Padding);
            top += ButtonHeight + ButtonGap;
            Button restart = elements.NewButton(window, "RestartButton", "RESTART", UiTheme.SecondaryButton, UiTheme.Text,
                assets.RestartRequested);
            Row((RectTransform)restart.transform, top, ButtonHeight, Padding, Padding);
            top += ButtonHeight + ButtonGap;
            Button settings = elements.NewButton(window, "SettingsButton", "SETTINGS", UiTheme.SecondaryButton, UiTheme.Text,
                assets.SettingsOpenRequested);
            Row((RectTransform)settings.transform, top, ButtonHeight, Padding, Padding);
            top += ButtonHeight + ButtonGap;
            Button menu = elements.NewButton(window, "MenuButton", "MENU", UiTheme.SecondaryButton, UiTheme.Text,
                assets.MenuRequested);
            Row((RectTransform)menu.transform, top, ButtonHeight, Padding, Padding);

            Pin(window, Center, Vector2.zero, new Vector2(Width, top + ButtonHeight + Padding));

            var view = overlay.gameObject.AddComponent<PauseOverlayView>();
            SerializedWiring.Set(view, "_pauseChanged", assets.PauseChanged);
            SerializedWiring.Set(view, "_resumeButton", resume);
        }

        // A tap outside the window resumes. The backdrop is a sibling of the window, not its parent: uGUI passes a
        // click that nothing handled up to the parents, so a parent would also get the taps on the window itself.
        private static void BuildResumeBackdrop(Transform overlay, UiAssets assets)
        {
            RectTransform backdrop = NewRect(overlay, "Backdrop");
            Image image = AddBackdrop(backdrop, UiTheme.ResultDim);
            var button = backdrop.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None; // the whole screen must not flash on a press
            button.navigation = new Navigation { mode = Navigation.Mode.None }; // arrow keys stay on the window's buttons
            SerializedWiring.Set(backdrop.gameObject.AddComponent<ButtonChannelRaiser>(), "_channel", assets.ResumeRequested);
        }

        // ---- Results ----

        private static void BuildResultPanel(Transform canvas, UiElements elements, UiAssets assets, bool isVictory)
        {
            const float Padding = 50f;
            const float RecordRowHeight = 204f;
            const float PlainRowHeight = 160f; // lower, so the window stays above the home bar of an iPhone
            const float UpgradesHeight = 40f;
            const float ButtonHeight = 120f;
            const float Gap = 20f;
            const float Width = 900f;
            const float MainButtonShare = 0.62f;

            Color accent = isVictory ? UiTheme.Cyan : UiTheme.Orange;
            RectTransform root = NewRect(canvas, isVictory ? "VictoryPanel" : "GameOverPanel", typeof(CanvasGroup));
            AddBackdrop(root, UiTheme.ResultDim);
            if (isVictory)
            {
                BuildConfetti(root, assets); // before the window, so it never covers the numbers
            }

            RectTransform window = elements.NewPlate(root, "Window", UiTheme.Window, isVictory ? UiTheme.Cyan : UiTheme.Red);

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
            float lowerRowHeight = isVictory ? RecordRowHeight : PlainRowHeight;
            float gridHeight = RecordRowHeight + lowerRowHeight;
            float split = lowerRowHeight / gridHeight;
            RectTransform grid = Row(NewRect(window, "Stats"), top, gridHeight, Padding, Padding);
            TMP_Text score = BuildStat(grid, assets, "Score", "SCORE", 0, split, 1f, hasRecordLine: true);
            AddRecord(score.transform.parent, assets, RecordKind.Score);
            score.color = UiTheme.Orange;
            TMP_Text kills = BuildStat(grid, assets, "Kills", "KILLS", 1, split, 1f, hasRecordLine: true);
            TMP_Text time = BuildStat(grid, assets, "Time", "TIME", 0, 0f, split, hasRecordLine: isVictory);
            if (isVictory)
            {
                AddRecord(time.transform.parent, assets, RecordKind.Time); // only a win can set it
            }

            TMP_Text fourth = isVictory
                ? BuildStat(grid, assets, "HealthLeft", "HP LEFT", 1, 0f, split, hasRecordLine: true)
                : BuildStat(grid, assets, "Wave", "WAVE", 1, 0f, split, hasRecordLine: false);
            top += gridHeight + Gap * 0.5f;

            TMP_Text upgrades = NewText(window, "Upgrades", string.Empty, assets.BodyFont, UiTheme.BodySize,
                UiTheme.MutedLight, TextAlignmentOptions.Center);
            Row(upgrades.rectTransform, top, UpgradesHeight, Padding, Padding);
            top += UpgradesHeight + Gap * 0.5f;

            RectTransform buttons = Row(NewRect(window, "Buttons"), top, ButtonHeight, Padding, Padding);
            Button main = elements.NewButton(buttons, isVictory ? "PlayAgainButton" : "RetryButton",
                isVictory ? "PLAY AGAIN" : "RETRY", accent, UiTheme.Dark, assets.RestartRequested);
            Cell((RectTransform)main.transform, 0f, MainButtonShare, 0f, 1f, 10f);
            Button menu = elements.NewButton(buttons, "MenuButton", "MENU", UiTheme.SecondaryButton, UiTheme.Text,
                assets.MenuRequested);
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

        private static void BuildConfetti(Transform root, UiAssets assets)
        {
            RectTransform confetti = NewRect(root, "Confetti", typeof(ConfettiPool), typeof(ConfettiBurst));
            Image piece = NewImage(confetti, "Piece", assets.Shard, Color.white);
            Pin(piece.rectTransform, Center, Vector2.zero, new Vector2(40f, 40f));
            var template = piece.gameObject.AddComponent<ConfettiPiece>();
            piece.gameObject.SetActive(false); // only copied, never shown

            var pool = confetti.GetComponent<ConfettiPool>();
            SerializedWiring.Set(pool, "_template", template);
            SerializedWiring.Set(pool, "_defaultCapacity", ConfettiCount);
            SerializedWiring.Set(pool, "_prewarmCount", ConfettiCount);

            var burst = confetti.GetComponent<ConfettiBurst>();
            SerializedWiring.Set(burst, "_runEnded", assets.RunEnded);
            SerializedWiring.Set(burst, "_pool", pool);
            SerializedWiring.Set(burst, "_count", ConfettiCount);
            SerializedWiring.Set(burst, "_colors",
                new[] { UiTheme.Cyan, UiTheme.Orange, UiTheme.Red, UiTheme.Green, UiTheme.Charger });
        }

        // One cell of the 2 x 2 grid. yMin and yMax are its row as fractions of the grid, counted from the bottom.
        // A row with a record under one of its values keeps that line free in both cells, so the values stay level.
        private static TMP_Text BuildStat(Transform grid, UiAssets assets, string name, string label, int column,
            float yMin, float yMax, bool hasRecordLine)
        {
            float top = hasRecordLine ? 8f : 14f;
            Image cell = NewSliced(grid, name, assets.CellFill, UiTheme.StatCell);
            Cell(cell.rectTransform, column * 0.5f, (column + 1) * 0.5f, yMin, yMax, 10f);

            TMP_Text caption = NewText(cell.transform, "Label", label, assets.HeadingFont, UiTheme.LabelSize, UiTheme.Muted,
                TextAlignmentOptions.Center);
            Row(caption.rectTransform, top, 34f);
            TMP_Text value = NewText(cell.transform, "Value", "0", assets.NumberFont, 72f, UiTheme.Text,
                TextAlignmentOptions.Center);
            Row(value.rectTransform, top + 34f, 78f);
            return value;
        }

        // The line under a stat: the best value so far, or that this one is new. The number font needs a row of
        // about 1.3 times the text size; in a lower one the text silently shrinks.
        private static void AddRecord(Transform cell, UiAssets assets, RecordKind kind)
        {
            TMP_Text text = NewText(cell, "Record", string.Empty, assets.NumberFont, UiTheme.RecordSize,
                UiTheme.MutedLight, TextAlignmentOptions.Center);
            Row(text.rectTransform, 120f, 58f);
            AddRecordLabel(text, assets, kind, "BEST ");
        }

        /// <summary>Makes a text show one of the player's records.</summary>
        internal static void AddRecordLabel(TMP_Text text, UiAssets assets, RecordKind kind, string prefix)
        {
            var label = text.gameObject.AddComponent<RecordLabel>();
            SerializedWiring.Set(label, "_recordsChanged", assets.RecordsChanged);
            SerializedWiring.Set(label, "_label", text);
            SerializedWiring.Set(label, "_kind", (int)kind);
            SerializedWiring.Set(label, "_prefix", prefix);
            SerializedWiring.Set(label, "_color", text.color);
            SerializedWiring.Set(label, "_newBestColor", UiTheme.Orange);
        }
    }
}
