using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace Game.Editor.Art
{
    /// <summary>Import settings and sprite atlas of the Volt Lab art. Reimports only files whose settings differ.</summary>
    internal static class VoltLabImporter
    {
        public const string Folder = "Assets/_Project/Art/VoltLab/";
        private const string AtlasPath = Folder + "VoltLab.spriteatlasv2";

        private const float WorldPixelsPerUnit = 128f;
        private const float ArenaPixelsPerUnit = 96f;
        private const float UiPixelsPerUnit = 100f;
        private const int MaxSize = 2048;
        private const int AtlasPadding = 4;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 MuzzleFlashPivot = new Vector2(0.047f, 0.5f); // the left tip

        /// <summary>Applies the settings to every picture. Returns how many had to be reimported.</summary>
        public static int ImportAll()
        {
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Folder.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is TextureImporter importer && Configure(importer, path))
                {
                    importer.SaveAndReimport();
                    changed++;
                }
            }

            return changed;
        }

        /// <summary>
        /// One atlas for characters and effects, so they batch. The arena stays out: it is one big picture. Rotation
        /// and tight packing are off, because UI Images (the menu's enemy list) can't show such sprites.
        /// </summary>
        public static void SetUpAtlas()
        {
            if (AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath) == null)
            {
                var atlas = new SpriteAtlasAsset();
                atlas.Add(new[]
                {
                    AssetDatabase.LoadAssetAtPath<Object>(Folder + "Characters"),
                    AssetDatabase.LoadAssetAtPath<Object>(Folder + "Effects"),
                });
                SpriteAtlasAsset.Save(atlas, AtlasPath);
                AssetDatabase.ImportAsset(AtlasPath);
            }

            var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(AtlasPath);
            SpriteAtlasPackingSettings packing = importer.packingSettings;
            SpriteAtlasTextureSettings texture = importer.textureSettings;
            if (importer.includeInBuild && !packing.enableRotation && !packing.enableTightPacking
                && packing.padding == AtlasPadding && !texture.generateMipMaps && texture.filterMode == FilterMode.Bilinear)
            {
                return;
            }

            packing.enableRotation = false;
            packing.enableTightPacking = false;
            packing.padding = AtlasPadding;
            texture.generateMipMaps = false;
            texture.filterMode = FilterMode.Bilinear;
            importer.packingSettings = packing;
            importer.textureSettings = texture;
            importer.includeInBuild = true;
            importer.SaveAndReimport();
        }

        private static bool Configure(TextureImporter importer, string path)
        {
            bool isArena = path.EndsWith("/arena_volt_lab.png");
            float pixelsPerUnit = isArena ? ArenaPixelsPerUnit
                : path.StartsWith(Folder + "UI/") ? UiPixelsPerUnit : WorldPixelsPerUnit;
            bool isMuzzleFlash = path.EndsWith("/fx_muzzle.png");
            Vector2 pivot = isMuzzleFlash ? MuzzleFlashPivot : Center;
            int alignment = (int)(isMuzzleFlash ? SpriteAlignment.Custom : SpriteAlignment.Center);

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (importer.textureType == TextureImporterType.Sprite
                && settings.spriteMode == (int)SpriteImportMode.Single
                && Mathf.Approximately(settings.spritePixelsPerUnit, pixelsPerUnit)
                && settings.spriteAlignment == alignment
                && (settings.spritePivot - pivot).sqrMagnitude < 1e-8f
                && settings.filterMode == FilterMode.Bilinear
                && !settings.mipmapEnabled
                && settings.alphaIsTransparency
                && importer.maxTextureSize == MaxSize)
            {
                return false;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)SpriteImportMode.Single;
            settings.spritePixelsPerUnit = pixelsPerUnit;
            settings.spriteAlignment = alignment;
            settings.spritePivot = pivot;
            settings.filterMode = FilterMode.Bilinear;
            settings.mipmapEnabled = false;
            settings.alphaIsTransparency = true;
            importer.SetTextureSettings(settings);
            importer.maxTextureSize = MaxSize;
            return true;
        }
    }
}
