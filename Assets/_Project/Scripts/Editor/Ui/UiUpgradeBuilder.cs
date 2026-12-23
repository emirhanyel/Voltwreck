using Game.UI.Upgrades;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Game.Editor.Ui.UiElements;

namespace Game.Editor.Ui
{
    /// <summary>Builds the upgrade screen: title, the player's HP and three cards.</summary>
    internal static class UiUpgradeBuilder
    {
        private const int CardCount = 3;
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);

        public static void Build(Transform canvas, UiElements elements, UiAssets assets)
        {
            const float TitleHeight = 100f;
            const float HealthTop = 100f;
            const float HealthHeight = 52f;
            const float CardsTop = 176f;
            const float Gap = 36f;
            var cardSize = new Vector2(460f, 600f);
            float width = cardSize.x * CardCount + Gap * (CardCount - 1);

            RectTransform root = NewRect(canvas, "UpgradeSelect", typeof(CanvasGroup));
            AddBackdrop(root, UiTheme.ScreenDim);
            RectTransform window = Pin(NewRect(root, "Window"), Center, Vector2.zero,
                new Vector2(width, CardsTop + cardSize.y));

            TMP_Text title = NewText(window, "Title", "CHOOSE AN UPGRADE", assets.TitleFont, UiTheme.TitleSize,
                UiTheme.Orange, TextAlignmentOptions.Center);
            title.fontSharedMaterial = assets.TitleOutline;
            Row(title.rectTransform, 0f, TitleHeight);
            TMP_Text health = NewText(window, "Health", "HP 100 / 100", assets.NumberFont, UiTheme.NumberSize,
                UiTheme.Text, TextAlignmentOptions.Center);
            Row(health.rectTransform, HealthTop, HealthHeight);

            // A layout group, so fewer than three cards stay centered.
            RectTransform row = Row(NewRect(window, "Cards"), CardsTop, cardSize.y);
            AddRowLayout(row, TextAnchor.MiddleCenter, Gap);

            var cards = new Object[CardCount];
            for (int i = 0; i < CardCount; i++)
            {
                cards[i] = BuildCard(row, elements, assets, $"Card_{i + 1}", cardSize);
            }

            var view = root.gameObject.AddComponent<UpgradeSelectView>();
            SerializedWiring.Set(view, "_upgradeOffered", assets.UpgradeOffered);
            SerializedWiring.Set(view, "_phaseChanged", assets.PhaseChanged);
            SerializedWiring.Set(view, "_upgradeChosen", assets.UpgradeChosen);
            SerializedWiring.Set(view, "_window", window);
            SerializedWiring.Set(view, "_healthLabel", health);
            SerializedWiring.Set(view, "_cards", cards);
        }

        private static UpgradeCardView BuildCard(Transform row, UiElements elements, UiAssets assets, string name,
            Vector2 size)
        {
            const float Padding = 32f;
            const float BadgeSize = 144f;
            const float IconSize = 104f;
            const float PipSize = 36f;

            RectTransform card = elements.NewPlate(row, name, UiTheme.Card, UiTheme.Cyan);
            Pin(card, Center, Vector2.zero, size);
            card.GetComponent<Image>().raycastTarget = true; // the whole card is the button
            Image thickBorder = NewSliced(card, "ThickBorder", assets.PlateBorderThick, UiTheme.Cyan);
            thickBorder.enabled = false;

            Image badge = NewImage(card, "Badge", assets.CircleFill, UiTheme.Cyan);
            Pin(badge.rectTransform, TopCenter, new Vector2(0f, -48f), Vector2.one * BadgeSize);
            Image ring = NewImage(badge.transform, "Ring", assets.CircleRing, UiTheme.Cyan);
            Image icon = NewImage(badge.transform, "Icon", null, UiTheme.Cyan);
            Pin(icon.rectTransform, Center, Vector2.zero, Vector2.one * IconSize);

            TMP_Text title = NewText(card, "Name", "UPGRADE", assets.HeadingFont, UiTheme.ButtonTextSize, UiTheme.Text,
                TextAlignmentOptions.Center);
            Row(title.rectTransform, 214f, 50f, Padding, Padding);
            TMP_Text description = NewText(card, "Description", "Effect", assets.BodyFont, UiTheme.NumberSize,
                UiTheme.MutedLight, TextAlignmentOptions.Center);
            description.textWrappingMode = TextWrappingModes.Normal;
            Row(description.rectTransform, 270f, 100f, Padding, Padding);

            RectTransform pips = Row(NewRect(card, "Pips"), 392f, PipSize, Padding, Padding);
            AddRowLayout(pips, TextAnchor.MiddleCenter, 16f);
            Image pip = NewImage(pips, "Pip", assets.PipReached, UiTheme.PipAvailable);
            Pin(pip.rectTransform, Center, Vector2.zero, Vector2.one * PipSize);

            // Only a picture: the card gets the clicks.
            RectTransform pick = Row(NewRect(card, "Pick"), 466f, 86f, 72f, 72f);
            Image pickFace = elements.AddLippedFace(pick, UiTheme.Cyan, out Image pickLip);
            NewText(pickFace.transform, "Label", "PICK", assets.HeadingFont, UiTheme.ButtonTextSize, UiTheme.Dark,
                TextAlignmentOptions.Center);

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
            colors.pressedColor = Color.white;
            button.colors = colors;
            SerializedWiring.Set(card.gameObject.AddComponent<CardHighlight>(), "_thickBorder", thickBorder);

            var view = card.gameObject.AddComponent<UpgradeCardView>();
            SerializedWiring.Set(view, "_button", button);
            SerializedWiring.Set(view, "_icon", icon);
            SerializedWiring.Set(view, "_tinted", new Object[] { border, thickBorder, ring, pickFace });
            SerializedWiring.Set(view, "_badge", badge);
            SerializedWiring.Set(view, "_pickLip", pickLip);
            SerializedWiring.Set(view, "_nameLabel", title);
            SerializedWiring.Set(view, "_descriptionLabel", description);
            SerializedWiring.Set(view, "_pipTemplate", pip);
            SerializedWiring.Set(view, "_availableColor", UiTheme.PipAvailable);
            return view;
        }
    }
}
