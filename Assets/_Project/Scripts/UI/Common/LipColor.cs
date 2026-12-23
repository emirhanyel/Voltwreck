using UnityEngine;

namespace Game.UI.Common
{
    /// <summary>The darker bottom edge that makes a flat button look thick.</summary>
    public static class LipColor
    {
        private const float Darkness = 0.6f;
        private static readonly Color Shade = new Color32(0x14, 0x15, 0x2E, 0xFF);

        /// <summary>The color of the lip under a face of this color.</summary>
        public static Color Of(Color face)
        {
            Color lip = Color.Lerp(face, Shade, Darkness);
            lip.a = face.a;
            return lip;
        }
    }
}
