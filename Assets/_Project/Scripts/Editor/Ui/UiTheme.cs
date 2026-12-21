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
        public static readonly Color Panel = new Color32(0x0F, 0x12, 0x18, 0xF5); // 96%, looks like 86% in the mockup
        public static readonly Color MenuDim = new Color32(0x0F, 0x12, 0x18, 0xE0); // 88%, looks like about 72%: the arena stays visible
        public static readonly Color Dark = new Color32(0x0F, 0x12, 0x18, 0xFF);
        public static readonly Color Text = new Color32(0xF2, 0xF5, 0xF8, 0xFF);
        public static readonly Color Muted = new Color32(0x8B, 0x95, 0xA3, 0xFF);
        public static readonly Color MutedLight = new Color32(0xA9, 0xB2, 0xBE, 0xFF);
        public static readonly Color Cyan = new Color32(0x6B, 0xE3, 0xFF, 0xFF);
        public static readonly Color Orange = new Color32(0xFF, 0xB0, 0x40, 0xFF);
        public static readonly Color Red = new Color32(0xFF, 0x4D, 0x5E, 0xFF);
        public static readonly Color Green = new Color32(0x4B, 0xE3, 0x8A, 0xFF);
        public static readonly Color Chaser = new Color32(0xFF, 0x8A, 0x8A, 0xFF);
        public static readonly Color Gunner = new Color32(0x8A, 0xE8, 0xFF, 0xFF);
        public static readonly Color Charger = new Color32(0xC9, 0x9B, 0xFF, 0xFF);
        public static readonly Color SegmentBack = new Color32(0xF2, 0xF5, 0xF8, 0x0A); // 4%, looks like about 17%
        public static readonly Color StatCell = new Color32(0xF2, 0xF5, 0xF8, 0x04); // 1.5%, looks like about 9%

        // How strong the thin accent border of a panel is.
        public const float BorderAlpha = 0.6f;

        // At least 44 dp on phones; see the remarks for the conversion.
        public const float TouchTarget = 110f;

        public const float LabelSize = 28f;
        public const float BodySize = 34f;
        public const float NumberSize = 42f;
        public const float ButtonTextSize = 38f;
        public const float TitleSize = 84f;
    }
}
