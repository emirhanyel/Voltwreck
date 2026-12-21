using System.IO;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Draws the UI shapes (cut-corner panel, slanted segment, diamonds) as white PNG sprites with smooth
    /// edges. White, so every Image can tint them. Panels are 9-sliced: the corners keep their size while
    /// the middle stretches.
    /// </summary>
    internal static class UiSpriteFactory
    {
        private const string Folder = "Assets/_Project/Art/UI";

        // 2 pixels per canvas unit (the canvas uses 100 pixels per unit), so shapes stay sharp on phones.
        private const int Scale = 2;
        private const float PixelsPerUnit = 100f * Scale;

        private const int PanelSize = 56 * Scale;
        private const int PanelCut = 24 * Scale;
        private const int PanelSlice = 26 * Scale; // slightly more than the cut
        private const float PanelStroke = 2f * Scale; // about 1 dp on a phone

        private const int SegmentSlant = 12 * Scale;
        private const int PipSize = 28 * Scale;
        private const float PipStroke = 3f * Scale;

        /// <summary>Size of a segment in canvas units. Its edges lean right by <see cref="SegmentLean"/>.</summary>
        public static readonly Vector2 SegmentSize = new Vector2(46f, 32f);
        public const float SegmentLean = SegmentSlant / (float)Scale;

        /// <summary>Writes and imports the sprites and puts them into <paramref name="assets"/>.</summary>
        public static void CreateAll(UiAssets assets)
        {
            Directory.CreateDirectory(Folder);

            // Corners counter-clockwise, as Distance needs.
            var panel = new[]
            {
                new Vector2(0f, 0f), new Vector2(PanelSize, 0f), new Vector2(PanelSize, PanelSize - PanelCut),
                new Vector2(PanelSize - PanelCut, PanelSize), new Vector2(0f, PanelSize),
            };
            assets.PanelFill = Create("ui_panel_fill", PanelSize, PanelSize, panel, 0f, PanelSlice);
            assets.PanelBorder = Create("ui_panel_border", PanelSize, PanelSize, panel, PanelStroke, PanelSlice);

            int width = (int)SegmentSize.x * Scale;
            int height = (int)SegmentSize.y * Scale;
            var segment = new[]
            {
                new Vector2(1f, 0f), new Vector2(width - SegmentSlant - 1f, 0f),
                new Vector2(width - 1f, height), new Vector2(SegmentSlant + 1f, height),
            };
            assets.Segment = Create("ui_segment", width, height, segment, 0f, 0);

            float half = PipSize * 0.5f;
            var diamond = new[]
            {
                new Vector2(half, 1f), new Vector2(PipSize - 1f, half),
                new Vector2(half, PipSize - 1f), new Vector2(1f, half),
            };
            assets.PipReached = Create("ui_pip_filled", PipSize, PipSize, diamond, 0f, 0);
            assets.PipPending = Create("ui_pip_outline", PipSize, PipSize, diamond, PipStroke, 0);
        }

        private static Sprite Create(string name, int width, int height, Vector2[] corners, float stroke, int slice)
        {
            string path = $"{Folder}/{name}.png";
            File.WriteAllBytes(path, Draw(width, height, corners, stroke));
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.spriteBorder = Vector4.one * slice;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed; // tiny, and compression blurs edges

            // 9-slicing needs a plain rectangle mesh instead of one that hugs the shape.
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // Stroke 0 = filled; otherwise only a line of that width along the inside of the edge.
        private static byte[] Draw(int width, int height, Vector2[] corners, float stroke)
        {
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float distance = Distance(new Vector2(x + 0.5f, y + 0.5f), corners);

                    // Within half a pixel of the edge the pixel is partly covered: that is the anti-aliasing.
                    float alpha = Mathf.Clamp01(distance + 0.5f);
                    if (stroke > 0f)
                    {
                        alpha -= Mathf.Clamp01(distance - stroke + 0.5f);
                    }

                    pixels[y * width + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels(pixels);
            byte[] png = texture.EncodeToPNG();
            Object.DestroyImmediate(texture);
            return png;
        }

        // Distance from a point to the nearest edge of a convex, counter-clockwise shape. Positive inside.
        private static float Distance(Vector2 point, Vector2[] corners)
        {
            float nearest = float.MaxValue;
            for (int i = 0; i < corners.Length; i++)
            {
                Vector2 edge = (corners[(i + 1) % corners.Length] - corners[i]).normalized;
                Vector2 toPoint = point - corners[i];
                nearest = Mathf.Min(nearest, edge.x * toPoint.y - edge.y * toPoint.x);
            }

            return nearest;
        }
    }
}
