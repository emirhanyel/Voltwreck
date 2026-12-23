using Game.Editor.Ui;
using Game.Gameplay.Effects;
using Game.Gameplay.Waves;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Balance
{
    /// <summary>
    /// Changes the numbers of task 16b in the data assets. Each group is changed only while it still has all its old
    /// values, so running it again never overwrites later tuning.
    /// </summary>
    internal static class BalanceMenu
    {
        private const string MenuPath = "Voltwreck/Balance/Apply 16b Tuning";
        private const string DataFolder = "Assets/_Project/Data/";

        [MenuItem(MenuPath)]
        private static void Apply()
        {
            Report("Wave 4 (10 Chasers, 6 Chargers)", TuneWaveFour(
                UiAssetLoader.Require<WaveDefinitionSO>(DataFolder + "Wave_04.asset"),
                UiAssetLoader.Require<Object>(DataFolder + "EnemyDefinition_Chaser.asset"),
                UiAssetLoader.Require<Object>(DataFolder + "EnemyDefinition_Charger.asset")));
            Report("Explosion (hold 0.08 s, fade 0.14 s)", TuneExplosion(
                UiAssetLoader.Require<SpriteEffectDefinitionSO>(DataFolder + "Effect_Explosion.asset")));
            Report("Shard size (2.4 to 1.12)", TuneShard(
                UiAssetLoader.Require<SpriteEffectDefinitionSO>(DataFolder + "Effect_Shard.asset")));
            Report("Shard distance (1.12 to 2.24)", TuneBurst(
                UiAssetLoader.Require<ShardBurstSO>(DataFolder + "ShardBurst.asset")));
            AssetDatabase.SaveAssets();
        }

        [MenuItem(MenuPath, true)]
        private static bool CanApply()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        /// <summary>Fewer Chasers and more Chargers, so standing still is punished. Returns false if already tuned.</summary>
        internal static bool TuneWaveFour(WaveDefinitionSO wave, Object chaser, Object charger)
        {
            using (var serialized = new SerializedObject(wave))
            {
                SerializedProperty chasers = FindCount(serialized, chaser);
                SerializedProperty chargers = FindCount(serialized, charger);
                if (chasers == null || chargers == null || chasers.intValue != 12 || chargers.intValue != 4)
                {
                    return false;
                }

                chasers.intValue = 10;
                chargers.intValue = 6;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorUtility.SetDirty(wave);
            return true;
        }

        /// <summary>Full opacity first, then a short fade: a long one showed as grey.</summary>
        internal static bool TuneExplosion(SpriteEffectDefinitionSO effect)
        {
            return Replace(effect, "_holdDuration", 0f, 0.08f, "_fadeDuration", 0.3f, 0.14f);
        }

        /// <summary>1.6 times larger pieces.</summary>
        internal static bool TuneShard(SpriteEffectDefinitionSO effect)
        {
            return Replace(effect, "_startScale", 1.5f, 2.4f, "_endScale", 0.7f, 1.12f);
        }

        /// <summary>Pieces that fly 1.4 times further.</summary>
        internal static bool TuneBurst(ShardBurstSO burst)
        {
            return Replace(burst, "_minTravel", 0.8f, 1.12f, "_maxTravel", 1.6f, 2.24f);
        }

        // Changes both fields, or neither if one of them doesn't have its old value.
        private static bool Replace(Object asset, string first, float firstOld, float firstNew,
            string second, float secondOld, float secondNew)
        {
            using (var serialized = new SerializedObject(asset))
            {
                if (!Mathf.Approximately(serialized.FindProperty(first).floatValue, firstOld)
                    || !Mathf.Approximately(serialized.FindProperty(second).floatValue, secondOld))
                {
                    return false;
                }
            }

            SerializedWiring.Set(asset, first, firstNew);
            SerializedWiring.Set(asset, second, secondNew);
            EditorUtility.SetDirty(asset);
            return true;
        }

        private static SerializedProperty FindCount(SerializedObject wave, Object enemy)
        {
            SerializedProperty entries = wave.FindProperty("_entries");
            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                if (entry.FindPropertyRelative("_enemy").objectReferenceValue == enemy)
                {
                    return entry.FindPropertyRelative("_count");
                }
            }

            return null;
        }

        private static void Report(string what, bool changed)
        {
            Debug.Log(changed ? $"{what}: changed." : $"{what}: skipped, it no longer has the old values.");
        }
    }
}
