using System;
using System.Collections.Generic;
using System.Text;
using Game.Services.Audio;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Audio
{
    /// <summary>
    /// Adds missing entries with starting values to a sound library and assigns the clips by file name. Keeps
    /// existing numbers and clips added by hand.
    /// </summary>
    internal static class SoundLibraryFiller
    {
        private const float MusicVolume = 0.6f;
        private const string Extension = ".wav";

        /// <summary>The starting values. Together at most 30 voices: Unity mixes 32, and music needs 2.</summary>
        public static SoundEntry[] CreateDefaults()
        {
            return new[]
            {
                //                                    volume, pitch from-to, interval, voices
                new SoundEntry(SoundId.PlayerShot, 0.45f, 0.95f, 1.05f, 0.05f, 5),
                new SoundEntry(SoundId.EnemyShot, 0.5f, 0.95f, 1.05f, 0.08f, 3),
                new SoundEntry(SoundId.Hit, 0.4f, 0.9f, 1.1f, 0.05f, 3),
                new SoundEntry(SoundId.Explosion, 0.7f, 0.92f, 1.08f, 0.06f, 3),
                new SoundEntry(SoundId.BossExplosion, 1f, 1f, 1f, 0.5f, 1),
                new SoundEntry(SoundId.PlayerHurt, 0.8f, 0.97f, 1.03f, 0.15f, 1),
                new SoundEntry(SoundId.DashWindup, 0.6f, 0.97f, 1.03f, 0.1f, 2),
                new SoundEntry(SoundId.BossTelegraph, 0.7f, 1f, 1f, 0.2f, 1),
                new SoundEntry(SoundId.BossPhase2, 0.9f, 1f, 1f, 0.5f, 1),
                new SoundEntry(SoundId.WaveStart, 0.8f, 1f, 1f, 0.5f, 1),
                new SoundEntry(SoundId.UpgradeOpen, 0.7f, 1f, 1f, 0.3f, 1),
                new SoundEntry(SoundId.UpgradePick, 0.8f, 1f, 1f, 0.2f, 1),
                new SoundEntry(SoundId.UiClick, 0.6f, 1f, 1f, 0.05f, 2),
                new SoundEntry(SoundId.Victory, 0.9f, 1f, 1f, 1f, 1),
                new SoundEntry(SoundId.GameOver, 0.9f, 1f, 1f, 1f, 1),
            };
        }

        /// <summary>The file name of a sound without extension, e.g. BossPhase2 -> boss_phase2.</summary>
        public static string FileName(SoundId id)
        {
            string name = id.ToString();
            var result = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i]))
                {
                    result.Append('_');
                }

                result.Append(char.ToLowerInvariant(name[i]));
            }

            return result.ToString();
        }

        /// <summary>The file name of a track without extension.</summary>
        public static string FileName(MusicTrack track)
        {
            return "music_" + track.ToString().ToLowerInvariant();
        }

        /// <summary>Fills the library.</summary>
        /// <param name="library">The library to change.</param>
        /// <param name="findClip">Returns the clip at an asset path, or null.</param>
        /// <returns>The paths of the clips that don't exist.</returns>
        public static List<string> Fill(SoundLibrarySO library, Func<string, AudioClip> findClip)
        {
            var missing = new List<string>();
            using (var serialized = new SerializedObject(library))
            {
                SerializedProperty sounds = serialized.FindProperty("_sounds");
                foreach (SoundEntry defaults in CreateDefaults())
                {
                    SerializedProperty entry = FindEntry(sounds, "_id", (int)defaults.Id);
                    if (entry == null)
                    {
                        entry = AddEntry(sounds, "_id", (int)defaults.Id);
                        entry.FindPropertyRelative("_clips").arraySize = 0; // a new element copies the previous one
                        entry.FindPropertyRelative("_volume").floatValue = defaults.Volume;
                        entry.FindPropertyRelative("_pitchMin").floatValue = defaults.PitchMin;
                        entry.FindPropertyRelative("_pitchMax").floatValue = defaults.PitchMax;
                        entry.FindPropertyRelative("_minInterval").floatValue = defaults.MinInterval;
                        entry.FindPropertyRelative("_maxVoices").intValue = defaults.MaxVoices;
                    }

                    string path = $"{AudioImportSettings.SfxFolder}/{FileName(defaults.Id)}{Extension}";
                    AudioClip clip = Find(path, findClip, missing);
                    if (clip != null)
                    {
                        AddClip(entry.FindPropertyRelative("_clips"), clip);
                    }
                }

                SerializedProperty music = serialized.FindProperty("_music");
                foreach (MusicTrack track in new[] { MusicTrack.Menu, MusicTrack.Battle, MusicTrack.Boss })
                {
                    SerializedProperty entry = FindEntry(music, "_track", (int)track);
                    if (entry == null)
                    {
                        entry = AddEntry(music, "_track", (int)track);
                        entry.FindPropertyRelative("_clip").objectReferenceValue = null;
                        entry.FindPropertyRelative("_volume").floatValue = MusicVolume;
                    }

                    string path = $"{AudioImportSettings.MusicFolder}/{FileName(track)}{Extension}";
                    AudioClip clip = Find(path, findClip, missing);
                    if (clip != null)
                    {
                        entry.FindPropertyRelative("_clip").objectReferenceValue = clip;
                    }
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorUtility.SetDirty(library);
            return missing;
        }

        private static AudioClip Find(string path, Func<string, AudioClip> findClip, List<string> missing)
        {
            AudioClip clip = findClip(path);
            if (clip == null)
            {
                missing.Add(path);
            }

            return clip;
        }

        private static SerializedProperty FindEntry(SerializedProperty list, string idField, int id)
        {
            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative(idField).intValue == id)
                {
                    return entry;
                }
            }

            return null;
        }

        private static SerializedProperty AddEntry(SerializedProperty list, string idField, int id)
        {
            list.arraySize++;
            SerializedProperty entry = list.GetArrayElementAtIndex(list.arraySize - 1);
            entry.FindPropertyRelative(idField).intValue = id;
            return entry;
        }

        // Uses the first empty slot, which a deleted clip leaves behind.
        private static void AddClip(SerializedProperty clips, AudioClip clip)
        {
            int free = clips.arraySize;
            for (int i = clips.arraySize - 1; i >= 0; i--)
            {
                UnityEngine.Object existing = clips.GetArrayElementAtIndex(i).objectReferenceValue;
                if (existing == clip)
                {
                    return;
                }

                if (existing == null)
                {
                    free = i;
                }
            }

            if (free == clips.arraySize)
            {
                clips.arraySize++;
            }

            clips.GetArrayElementAtIndex(free).objectReferenceValue = clip;
        }
    }
}
