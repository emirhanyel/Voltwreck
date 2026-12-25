using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>Colors and text sizes of the UI, used by <see cref="UiBuilder"/>. Change them here, then rebuild.</summary>
    /// <remarks>
    /// Sizes are canvas units of the 1920 x 1080 reference. On a phone, 1 unit is about 0.43 dp.
    /// The project blends in linear color space, where dark layers look more transparent and light ones
    /// stronger than in a design tool. The alphas below are adjusted to match the mockup's look.
    /// </remarks>
    internal static class UiTheme
    {
        public static readonly Color Panel = new Color32(0x14, 0x15, 0x2E, 0xEB); // 92%, over the running game
        public static readonly Color Window = new Color32(0x1A, 0x1C, 0x40, 0xFF);
        public static readonly Color Card = new Color32(0x20, 0x22, 0x4A, 0xFF);
        public static readonly Color StatCell = new Color32(0x2A, 0x2D, 0x60, 0xFF);

        // The same navy at three strengths: the arena stays visible behind the menu, less behind the others.
        public static readonly Color MenuDim = new Color32(0x11, 0x12, 0x2C, 0xD1); // 82%
        public static readonly Color ResultDim = new Color32(0x11, 0x12, 0x2C, 0xE6); // 90%
        public static readonly Color ScreenDim = new Color32(0x11, 0x12, 0x2C, 0xED); // 93%
        public static readonly Color BannerStrip = new Color32(0x11, 0x12, 0x2C, 0xD9); // 85%

        public static readonly Color Dark = new Color32(0x14, 0x15, 0x2E, 0xFF); // text on bright buttons
        public static readonly Color Text = new Color32(0xF2, 0xF5, 0xF8, 0xFF);
        public static readonly Color Muted = new Color32(0x9A, 0x9E, 0xD6, 0xFF);
        public static readonly Color MutedLight = new Color32(0xC6, 0xC9, 0xEE, 0xFF);
        public static readonly Color SecondaryButton = new Color32(0x6A, 0x6F, 0xC0, 0xFF);
        public static readonly Color PipAvailable = new Color32(0x3C, 0x40, 0x80, 0xFF);
        public static readonly Color ButtonLight = new Color(1f, 1f, 1f, 0.5f); // the thin line on top
        public static readonly Color Cyan = new Color32(0x6B, 0xE3, 0xFF, 0xFF);
        public static readonly Color Orange = new Color32(0xFF, 0xB0, 0x40, 0xFF);
        public static readonly Color Red = new Color32(0xFF, 0x4D, 0x5E, 0xFF);
        public static readonly Color Green = new Color32(0x4B, 0xE3, 0x8A, 0xFF);
        public static readonly Color Chaser = new Color32(0xFF, 0x8A, 0x8A, 0xFF);
        public static readonly Color Gunner = new Color32(0x8A, 0xE8, 0xFF, 0xFF);
        public static readonly Color Charger = new Color32(0xC9, 0x9B, 0xFF, 0xFF);
        public static readonly Color SegmentBack = new Color32(0xF2, 0xF5, 0xF8, 0x0A); // 4%, looks like about 17%

        // The joystick. Over the arena floor (about #505491) these look like 45%, 70% and 85% in a design tool.
        public static readonly Color StickBase = new Color32(0x14, 0x15, 0x2E, 0x99); // 60%
        public static readonly Color StickRing = new Color32(0x6B, 0xE3, 0xFF, 0x91); // 57%, on top of the base
        public static readonly Color StickKnob = new Color32(0x6B, 0xE3, 0xFF, 0xC4); // 77%
        public static readonly Color StickKnobRing = new Color32(0x4F, 0xB4, 0xD4, 0xC4);

        // How strong the thin accent border of a panel is.
        public const float BorderAlpha = 0.6f;

        /// <summary>Height of the dark edge under a button, and how far a press pushes it down.</summary>
        public const float LipHeight = 10f;

        // At least 44 dp on phones; see the remarks for the conversion.
        public const float TouchTarget = 110f;

        public const float LabelSize = 28f;
        public const float BodySize = 34f;
        public const float NumberSize = 42f;
        public const float RecordSize = 44f; // on the result screens; about 19 dp
        public const float ButtonTextSize = 38f;
        public const float TitleSize = 84f;
    }
}
