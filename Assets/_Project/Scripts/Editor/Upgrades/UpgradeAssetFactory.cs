using System.Collections.Generic;
using System.Text.RegularExpressions;
using Game.Core.Stats;
using Game.Editor.Art;
using Game.Editor.Ui;
using Game.Gameplay.Upgrades;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.Upgrades
{
    /// <summary>
    /// Creates the upgrade assets with their starting values. Assets that already exist keep their values, so
    /// balancing them in the Inspector is safe; only an empty icon is filled in. Mark Damage Upgrades adds only the damage mark to them.
    /// </summary>
    internal static class UpgradeAssetFactory
    {
        private const string DataFolder = "Assets/_Project/Data";
        private const string FolderName = "Upgrades";
        private const string Folder = DataFolder + "/" + FolderName;
        private const string SetPath = DataFolder + "/UpgradeSet_Main.asset";
        private const int Unlimited = 0;
        private const string MarkMenuPath = "Voltwreck/Upgrades/Mark Damage Upgrades";

        private const string DamageField = "_isDamageUpgrade";

        /// <summary>For assets made before the damage mark existed.</summary>
        [MenuItem(MarkMenuPath)]
        private static void MarkExistingAssets()
        {
            var assets = new List<UpgradeDefinitionSO>();
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(UpgradeDefinitionSO), new[] { Folder }))
            {
                assets.Add(AssetDatabase.LoadAssetAtPath<UpgradeDefinitionSO>(AssetDatabase.GUIDToAssetPath(guid)));
            }

            UpgradeDefinitionSO[] defaults = CreateDefinitions();
            int marked = MarkDamageUpgrades(defaults, assets);
            foreach (UpgradeDefinitionSO upgrade in defaults)
            {
                Object.DestroyImmediate(upgrade);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"{marked} upgrades newly marked as damage upgrades. No other value was changed.");
        }

        /// <summary>
        /// Marks every asset whose default is a damage upgrade. Writes only that field, and never removes a mark.
        /// </summary>
        /// <returns>How many were newly marked.</returns>
        internal static int MarkDamageUpgrades(IReadOnlyList<UpgradeDefinitionSO> defaults,
            IReadOnlyList<UpgradeDefinitionSO> assets)
        {
            int marked = 0;
            foreach (UpgradeDefinitionSO source in defaults)
            {
                foreach (UpgradeDefinitionSO asset in assets)
                {
                    if (source.IsDamageUpgrade && asset.Id == source.Id && !asset.IsDamageUpgrade)
                    {
                        SerializedWiring.Set(asset, DamageField, true);
                        EditorUtility.SetDirty(asset);
                        marked++;
                    }
                }
            }

            return marked;
        }

        /// <summary>
        /// Gives every upgrade without an icon the picture that belongs to its id. Writes only that field, and never
        /// replaces an icon.
        /// </summary>
        /// <param name="upgrades">The upgrades to check.</param>
        /// <param name="load">Finds the picture of an id, or null if there is none.</param>
        /// <returns>How many got an icon.</returns>
        internal static int AssignMissingIcons(IReadOnlyList<UpgradeDefinitionSO> upgrades, System.Func<string, Sprite> load)
        {
            int assigned = 0;
            foreach (UpgradeDefinitionSO upgrade in upgrades)
            {
                Sprite icon = upgrade.Icon == null ? load(upgrade.Id) : null;
                if (icon != null)
                {
                    SerializedWiring.Set(upgrade, "_icon", icon);
                    EditorUtility.SetDirty(upgrade);
                    assigned++;
                }
            }

            return assigned;
        }

        /// <summary>The picture of an upgrade id, e.g. icon_rapid_fire for RapidFire. Null if there is none.</summary>
        internal static Sprite LoadIcon(string id)
        {
            string name = Regex.Replace(id, "(?<=[a-z])(?=[A-Z])", "_").ToLowerInvariant();
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{VoltLabImporter.Folder}UI/icon_{name}.png");
        }

        /// <summary>Loads the upgrade set. If there is none, creates it together with its missing upgrades.</summary>
        public static UpgradeSetSO GetOrCreateSet()
        {
            var set = AssetDatabase.LoadAssetAtPath<UpgradeSetSO>(SetPath);
            if (set != null)
            {
                return set;
            }

            if (!AssetDatabase.IsValidFolder(Folder))
            {
                AssetDatabase.CreateFolder(DataFolder, FolderName);
            }

            UpgradeDefinitionSO[] upgrades = CreateDefinitions();
            for (int i = 0; i < upgrades.Length; i++)
            {
                upgrades[i] = KeepExistingOrSave(upgrades[i]);
            }

            set = ScriptableObject.CreateInstance<UpgradeSetSO>();
            SerializedWiring.Set(set, "_upgrades", upgrades);
            AssetDatabase.CreateAsset(set, SetPath);
            return set;
        }

        /// <summary>The 8 upgrades with their starting values, in memory only.</summary>
        public static UpgradeDefinitionSO[] CreateDefinitions()
        {
            return new[]
            {
                CreateModifier("RapidFire", "Rapid Fire", "+20% fire rate", UiTheme.Orange, 3,
                    UpgradeStat.FireRate, StatModifierType.PercentAdd, 0.2f, isDamage: true),
                CreateModifier("HeavyRounds", "Heavy Rounds", "+50% damage", UiTheme.Red, 2,
                    UpgradeStat.Damage, StatModifierType.PercentAdd, 0.5f, isDamage: true),

                // The heal comes with the maximum: HealthModel adds an increase to the current HP too.
                CreateModifier("ArmorPlating", "Armor Plating", "+25 max HP and heal 25", UiTheme.Cyan, 3,
                    UpgradeStat.MaxHealth, StatModifierType.Flat, 25f),
                CreateModifier("QuickBoots", "Quick Boots", "+12% move speed", UiTheme.Gunner, 3,
                    UpgradeStat.MoveSpeed, StatModifierType.PercentAdd, 0.12f),
                CreateModifier("Multishot", "Multishot", "+1 projectile per shot", UiTheme.Charger, 2,
                    UpgradeStat.ProjectileCount, StatModifierType.Flat, 1f, isDamage: true),
                CreateModifier("PiercingRounds", "Piercing Rounds", "Bullets pierce 1 more enemy", UiTheme.Text, 2,
                    UpgradeStat.Pierce, StatModifierType.Flat, 1f),
                CreateHeal("RepairKit", "Repair Kit", "Heal 40 HP", UiTheme.Green, Unlimited, 40f),
                CreateModifier("Scavenger", "Scavenger", "+2 HP per kill", UiTheme.Chaser, 2,
                    UpgradeStat.HealthPerKill, StatModifierType.Flat, 2f),
            };
        }

        private static UpgradeDefinitionSO CreateModifier(string id, string name, string description, Color tint,
            int maxStacks, UpgradeStat stat, StatModifierType type, float amount, bool isDamage = false)
        {
            UpgradeDefinitionSO upgrade = Create(id, name, description, tint, maxStacks, UpgradeEffectKind.StatModifier, amount);
            SerializedWiring.Set(upgrade, "_effect._stat", (int)stat);
            SerializedWiring.Set(upgrade, "_effect._modifierType", (int)type);
            SerializedWiring.Set(upgrade, DamageField, isDamage);
            return upgrade;
        }

        private static UpgradeDefinitionSO CreateHeal(string id, string name, string description, Color tint,
            int maxStacks, float amount)
        {
            return Create(id, name, description, tint, maxStacks, UpgradeEffectKind.Heal, amount);
        }

        private static UpgradeDefinitionSO Create(string id, string name, string description, Color tint,
            int maxStacks, UpgradeEffectKind kind, float amount)
        {
            var upgrade = ScriptableObject.CreateInstance<UpgradeDefinitionSO>();
            upgrade.name = "Upgrade_" + id;
            SerializedWiring.Set(upgrade, "_id", id);
            SerializedWiring.Set(upgrade, "_displayName", name);
            SerializedWiring.Set(upgrade, "_description", description);
            SerializedWiring.Set(upgrade, "_iconTint", tint);
            SerializedWiring.Set(upgrade, "_maxStacks", maxStacks);
            SerializedWiring.Set(upgrade, "_effect._kind", (int)kind);
            SerializedWiring.Set(upgrade, "_effect._amount", amount);
            return upgrade;
        }

        private static UpgradeDefinitionSO KeepExistingOrSave(UpgradeDefinitionSO upgrade)
        {
            string path = $"{Folder}/{upgrade.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<UpgradeDefinitionSO>(path);
            if (existing != null)
            {
                Object.DestroyImmediate(upgrade);
                return existing;
            }

            AssetDatabase.CreateAsset(upgrade, path);
            return upgrade;
        }
    }
}
