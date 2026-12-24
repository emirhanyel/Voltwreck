using UnityEditor;
using UnityEngine;

namespace Game.Editor.Audio
{
    /// <summary>Folders and import settings of the audio files. Reimports only files whose settings differ.</summary>
    internal static class AudioImportSettings
    {
        public const string AudioFolder = "Assets/_Project/Audio";
        public const string SfxFolder = AudioFolder + "/SFX";
        public const string MusicFolder = AudioFolder + "/Music";

        private const string Android = "Android";
        private const float MusicQuality = 0.6f;

        /// <summary>Creates the folders for the clips if they don't exist yet.</summary>
        public static void CreateFolders()
        {
            CreateFolder("Assets/_Project", "Audio");
            CreateFolder(AudioFolder, "SFX");
            CreateFolder(AudioFolder, "Music");
        }

        /// <summary>Applies the settings to every audio file. Returns how many had to be reimported.</summary>
        public static int ImportAll()
        {
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { SfxFolder, MusicFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetImporter.GetAtPath(path) is AudioImporter importer
                    && Configure(importer, path.StartsWith(MusicFolder + "/")))
                {
                    importer.SaveAndReimport();
                    changed++;
                }
            }

            return changed;
        }

        /// <summary>Sets the settings of one file. Returns false if it had them already.</summary>
        /// <remarks>
        /// Sounds are short and must start at once, so they are kept uncompressed in memory. Music is long: it stays
        /// compressed in memory, and Android streams it from the disk instead.
        /// Unity accepts no override for WebGL, so the default settings must suit it: it can't stream, and it
        /// always converts to AAC, whatever the format says.
        /// </remarks>
        internal static bool Configure(AudioImporter importer, bool isMusic)
        {
            AudioImporterSampleSettings normal = importer.defaultSampleSettings;
            normal.loadType = isMusic ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            normal.compressionFormat = isMusic ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.ADPCM;
            normal.quality = isMusic ? MusicQuality : 1f;
            normal.preloadAudioData = true;

            AudioImporterSampleSettings android = normal;
            android.loadType = isMusic ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;

            if (importer.forceToMono == !isMusic && importer.loadInBackground == isMusic
                && IsSame(importer.defaultSampleSettings, normal)
                && importer.ContainsSampleSettingsOverride(Android)
                && IsSame(importer.GetOverrideSampleSettings(Android), android))
            {
                return false;
            }

            importer.forceToMono = !isMusic;
            importer.loadInBackground = isMusic;
            importer.defaultSampleSettings = normal;
            if (!importer.SetOverrideSampleSettings(Android, android))
            {
                Debug.LogWarning($"Unity refused the Android audio settings of '{importer.assetPath}'.");
            }

            return true;
        }

        private static bool IsSame(AudioImporterSampleSettings a, AudioImporterSampleSettings b)
        {
            return a.loadType == b.loadType && a.compressionFormat == b.compressionFormat
                && Mathf.Approximately(a.quality, b.quality) && a.preloadAudioData == b.preloadAudioData;
        }

        private static void CreateFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }
}
