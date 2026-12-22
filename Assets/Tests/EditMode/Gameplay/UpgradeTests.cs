using System.Collections.Generic;
using System.Linq;
using Game.Core.Events;
using Game.Core.Stats;
using Game.Editor.Ui;
using Game.Editor.Upgrades;
using Game.Gameplay.Combat;
using Game.Gameplay.Player;
using Game.Gameplay.Upgrades;
using Game.Gameplay.Weapons;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode.Gameplay
{
    /// <summary>Offers, stacks and effects, tested with the 8 default upgrades.</summary>
    public class UpgradeTests
    {
        private const float Tolerance = 1e-3f;
        private const int OfferSize = 3;
        private const int Seeds = 200; // enough for every upgrade to show up in some offer

        private static readonly HealthInfo Hurt = new HealthInfo(70f, 100f);
        private static readonly HealthInfo Full = new HealthInfo(100f, 100f);

        private UpgradeDefinitionSO[] _all;
        private PlayerStats _stats;
        private HealthModel _health;
        private UpgradeApplier _applier;

        [SetUp]
        public void SetUp()
        {
            _all = UpgradeAssetFactory.CreateDefinitions();
            _stats = new PlayerStats(100f, 6f, new WeaponStats(6f, 18f, 1.5f, 10f));
            _health = new HealthModel(_stats.MaxHealth);
            _applier = new UpgradeApplier(_stats, _health);
        }

        [TearDown]
        public void TearDown()
        {
            _health.Dispose();
            foreach (UpgradeDefinitionSO upgrade in _all)
            {
                Object.DestroyImmediate(upgrade);
            }
        }

        private UpgradeDefinitionSO Get(string id)
        {
            return _all.Single(upgrade => upgrade.Id == id);
        }

        private void Apply(string id, int times = 1)
        {
            for (int i = 0; i < times; i++)
            {
                _applier.Apply(Get(id));
            }
        }

        private List<string> Pick(int seed, HealthInfo health, int[] stacks = null, int count = OfferSize)
        {
            var indices = new List<int>();
            new UpgradeOfferPicker(seed).Pick(_all, stacks ?? new int[_all.Length], health, count, indices);
            return indices.Select(index => _all[index].Id).ToList();
        }

        // ---- Default definitions ----

        [TestCase("RapidFire", "Rapid Fire", 3, UpgradeStat.FireRate, StatModifierType.PercentAdd, 0.2f)]
        [TestCase("HeavyRounds", "Heavy Rounds", 2, UpgradeStat.Damage, StatModifierType.PercentAdd, 0.5f)]
        [TestCase("ArmorPlating", "Armor Plating", 3, UpgradeStat.MaxHealth, StatModifierType.Flat, 25f)]
        [TestCase("QuickBoots", "Quick Boots", 3, UpgradeStat.MoveSpeed, StatModifierType.PercentAdd, 0.12f)]
        [TestCase("Multishot", "Multishot", 2, UpgradeStat.ProjectileCount, StatModifierType.Flat, 1f)]
        [TestCase("PiercingRounds", "Piercing Rounds", 2, UpgradeStat.Pierce, StatModifierType.Flat, 1f)]
        [TestCase("Scavenger", "Scavenger", 2, UpgradeStat.HealthPerKill, StatModifierType.Flat, 2f)]
        public void Default_StatUpgrade_HasItsValues(string id, string name, int maxStacks, UpgradeStat stat,
            StatModifierType type, float amount)
        {
            UpgradeDefinitionSO upgrade = Get(id);

            Assert.AreEqual(name, upgrade.DisplayName);
            Assert.AreEqual(maxStacks, upgrade.MaxStacks);
            Assert.AreEqual(UpgradeEffectKind.StatModifier, upgrade.Effect.Kind);
            Assert.AreEqual(stat, upgrade.Effect.Stat);
            Assert.AreEqual(type, upgrade.Effect.ModifierType);
            Assert.AreEqual(amount, upgrade.Effect.Amount, Tolerance);
        }

        [Test]
        public void Default_RepairKit_Heals40_WithoutLimit()
        {
            UpgradeDefinitionSO upgrade = Get("RepairKit");

            Assert.AreEqual(0, upgrade.MaxStacks);
            Assert.AreEqual(UpgradeEffectKind.Heal, upgrade.Effect.Kind);
            Assert.AreEqual(40f, upgrade.Effect.Amount, Tolerance);
        }

        [Test]
        public void Defaults_AreEight_WithUniqueIds_AndTexts()
        {
            Assert.AreEqual(8, _all.Length);
            Assert.AreEqual(8, _all.Select(upgrade => upgrade.Id).Distinct().Count());
            Assert.IsTrue(_all.All(upgrade => !string.IsNullOrEmpty(upgrade.Description)));
        }

        [Test]
        public void Defaults_MarkTheDamageUpgrades()
        {
            CollectionAssert.AreEquivalent(new[] { "RapidFire", "HeavyRounds", "Multishot" },
                _all.Where(upgrade => upgrade.IsDamageUpgrade).Select(upgrade => upgrade.Id));
        }

        [Test]
        public void MarkDamageUpgrades_ChangesOnlyTheMark()
        {
            UpgradeDefinitionSO[] assets = UpgradeAssetFactory.CreateDefinitions();
            try
            {
                foreach (UpgradeDefinitionSO asset in assets)
                {
                    SerializedWiring.Set(asset, "_isDamageUpgrade", false); // as made before the field existed
                    SerializedWiring.Set(asset, "_maxStacks", 9);
                    SerializedWiring.Set(asset, "_description", "balanced");
                    SerializedWiring.Set(asset, "_effect._amount", 0.77f);
                }

                string[] before = assets.Select(JsonUtility.ToJson).ToArray();

                Assert.AreEqual(3, UpgradeAssetFactory.MarkDamageUpgrades(_all, assets));
                Assert.AreEqual(0, UpgradeAssetFactory.MarkDamageUpgrades(_all, assets), "second run");

                for (int i = 0; i < assets.Length; i++)
                {
                    Assert.AreEqual(_all[i].IsDamageUpgrade, assets[i].IsDamageUpgrade, assets[i].Id);
                    SerializedWiring.Set(assets[i], "_isDamageUpgrade", false);
                    Assert.AreEqual(before[i], JsonUtility.ToJson(assets[i]), "another value changed");
                }
            }
            finally
            {
                foreach (UpgradeDefinitionSO asset in assets)
                {
                    Object.DestroyImmediate(asset);
                }
            }
        }

        // ---- Offer selection ----

        [TestCase(true)]
        [TestCase(false)]
        public void Pick_AlwaysHasADamageUpgrade(bool hurt)
        {
            for (int seed = 0; seed < Seeds; seed++)
            {
                List<string> offer = Pick(seed, hurt ? Hurt : Full);

                Assert.IsTrue(offer.Any(id => Get(id).IsDamageUpgrade), $"seed {seed}");
                Assert.AreEqual(OfferSize, offer.Distinct().Count(), $"seed {seed}");
            }
        }

        [Test]
        public void Pick_WithOneDamageUpgradeLeft_AlwaysOffersIt_OnAnyCard()
        {
            int[] stacks = _all.Select(upgrade =>
                upgrade.IsDamageUpgrade && upgrade.Id != "HeavyRounds" ? upgrade.MaxStacks : 0).ToArray();

            var places = new HashSet<int>();
            for (int seed = 0; seed < Seeds; seed++)
            {
                List<string> offer = Pick(seed, Hurt, stacks);

                CollectionAssert.Contains(offer, "HeavyRounds", $"seed {seed}");
                Assert.AreEqual(OfferSize, offer.Distinct().Count(), $"seed {seed}");
                places.Add(offer.IndexOf("HeavyRounds"));
            }

            Assert.AreEqual(OfferSize, places.Count);
        }

        [Test]
        public void Pick_WithNoDamageUpgradeLeft_StillGivesThree()
        {
            int[] stacks = _all.Select(upgrade => upgrade.IsDamageUpgrade ? upgrade.MaxStacks : 0).ToArray();
            for (int seed = 0; seed < Seeds; seed++)
            {
                List<string> offer = Pick(seed, Hurt, stacks);

                Assert.AreEqual(OfferSize, offer.Distinct().Count());
                Assert.IsFalse(offer.Any(id => Get(id).IsDamageUpgrade));
            }
        }

        [Test]
        public void Pick_GivesThreeDifferentUpgrades()
        {
            for (int seed = 0; seed < Seeds; seed++)
            {
                List<string> offer = Pick(seed, Hurt);

                Assert.AreEqual(OfferSize, offer.Count);
                CollectionAssert.AllItemsAreUnique(offer);
            }
        }

        [Test]
        public void Pick_CanOfferEveryUpgrade()
        {
            var seen = new HashSet<string>();
            for (int seed = 0; seed < Seeds; seed++)
            {
                seen.UnionWith(Pick(seed, Hurt));
            }

            Assert.AreEqual(_all.Length, seen.Count);
        }

        [Test]
        public void Pick_NeverOffersMaxedUpgrades()
        {
            int[] stacks = _all.Select(upgrade => upgrade.Id == "Multishot" ? 2 : upgrade.MaxStacks - 1).ToArray();
            stacks[System.Array.IndexOf(_all, Get("RepairKit"))] = 50; // no limit

            var seen = new HashSet<string>();
            for (int seed = 0; seed < Seeds; seed++)
            {
                seen.UnionWith(Pick(seed, Hurt, stacks));
            }

            Assert.IsFalse(seen.Contains("Multishot"));
            Assert.AreEqual(_all.Length - 1, seen.Count);
        }

        [Test]
        public void Pick_AtFullHealth_NeverOffersRepairKit()
        {
            for (int seed = 0; seed < Seeds; seed++)
            {
                List<string> offer = Pick(seed, Full);

                Assert.AreEqual(OfferSize, offer.Count);
                CollectionAssert.DoesNotContain(offer, "RepairKit");
            }
        }

        [TestCase(100f, false)]
        [TestCase(99.999f, false)] // float error, not a wound
        [TestCase(99f, true)]
        [TestCase(1f, true)]
        public void RepairKit_IsEligible_OnlyWhenHurt(float current, bool expected)
        {
            Assert.AreEqual(expected,
                UpgradeOfferPicker.IsEligible(Get("RepairKit"), 0, new HealthInfo(current, 100f)));
        }

        [Test]
        public void ArmorPlating_IsEligible_AtFullHealth()
        {
            Assert.IsTrue(UpgradeOfferPicker.IsEligible(Get("ArmorPlating"), 0, Full));
        }

        [Test]
        public void Pick_WithFewerEligible_GivesFewer()
        {
            int[] stacks = _all.Select(upgrade => upgrade.MaxStacks).ToArray();

            CollectionAssert.AreEqual(new[] { "RepairKit" }, Pick(1, Hurt, stacks));
            CollectionAssert.IsEmpty(Pick(1, Full, stacks));
        }

        [Test]
        public void Pick_SameSeed_GivesTheSameOffer()
        {
            CollectionAssert.AreEqual(Pick(7, Hurt), Pick(7, Hurt));
        }

        // ---- Loadout ----

        [Test]
        public void Offer_CarriesHealthAndOwnedStacks()
        {
            var loadout = new UpgradeLoadout(new[] { Get("RapidFire") }, OfferSize, 1);

            UpgradeOffer first = loadout.CreateOffer(Hurt);
            loadout.TryPick(0, out _, out UpgradeInfo picked);
            UpgradeOffer second = loadout.CreateOffer(Full);

            Assert.AreEqual(70f, first.Health.Current);
            Assert.AreEqual(100f, first.Health.Max);
            Assert.AreEqual(0, first.Cards[0].Stacks);
            Assert.AreEqual(3, first.Cards[0].MaxStacks);
            Assert.AreEqual(1, picked.Stacks);
            Assert.AreEqual(1, second.Cards[0].Stacks);
        }

        [Test]
        public void TryPick_ReturnsTheUpgradeOfThatCard()
        {
            var loadout = new UpgradeLoadout(_all, OfferSize, 3);
            UpgradeOffer offer = loadout.CreateOffer(Hurt);

            Assert.IsTrue(loadout.TryPick(2, out UpgradeDefinitionSO upgrade, out UpgradeInfo info));

            Assert.AreEqual(offer.Cards[2].Id, upgrade.Id);
            Assert.AreEqual(upgrade.Id, info.Id);
        }

        [Test]
        public void TryPick_Twice_CountsOnce()
        {
            var loadout = new UpgradeLoadout(_all, OfferSize, 3);
            loadout.CreateOffer(Hurt);

            Assert.IsTrue(loadout.TryPick(0, out _, out _));
            Assert.IsFalse(loadout.HasOpenOffer);
            Assert.IsFalse(loadout.TryPick(0, out UpgradeDefinitionSO upgrade, out _));
            Assert.IsNull(upgrade);
        }

        [TestCase(-1)]
        [TestCase(3)]
        public void TryPick_OutsideTheOffer_Fails_AndKeepsItOpen(int index)
        {
            var loadout = new UpgradeLoadout(_all, OfferSize, 3);
            loadout.CreateOffer(Hurt);

            Assert.IsFalse(loadout.TryPick(index, out _, out _));
            Assert.IsTrue(loadout.HasOpenOffer);
        }

        [Test]
        public void TryPick_WithoutOffer_Fails()
        {
            Assert.IsFalse(new UpgradeLoadout(_all, OfferSize, 3).TryPick(0, out _, out _));
        }

        [Test]
        public void Loadout_StopsOfferingAtTheStackLimit()
        {
            var loadout = new UpgradeLoadout(new[] { Get("HeavyRounds") }, OfferSize, 1);
            for (int i = 0; i < 2; i++)
            {
                loadout.CreateOffer(Hurt);
                Assert.IsTrue(loadout.TryPick(0, out _, out _));
            }

            Assert.AreEqual(0, loadout.CreateOffer(Hurt).Cards.Count);
            Assert.IsFalse(loadout.HasOpenOffer);
        }

        [Test]
        public void Loadout_OffersRepairKitAgainAndAgain()
        {
            var loadout = new UpgradeLoadout(new[] { Get("RepairKit") }, OfferSize, 1);
            for (int i = 0; i < 10; i++)
            {
                Assert.AreEqual(1, loadout.CreateOffer(Hurt).Cards.Count);
                Assert.IsTrue(loadout.TryPick(0, out _, out _));
            }
        }

        // ---- Effects ----

        [Test]
        public void PercentStacks_AddUp_InsteadOfCompounding()
        {
            Apply("RapidFire", 3);
            Apply("QuickBoots", 2);

            Assert.AreEqual(6f * 1.6f, _stats.Weapon.FireRate.Value, Tolerance);
            Assert.AreEqual(6f * 1.24f, _stats.MoveSpeed.Value, Tolerance);
        }

        [TestCase(1, 15f)]
        [TestCase(2, 20f)]
        public void HeavyRounds_KillsAChaserInTwoHits(int stacks, float damage)
        {
            const float ChaserHealth = 30f;
            Apply("HeavyRounds", stacks);

            Assert.AreEqual(damage, _stats.Weapon.Damage.Value, Tolerance);
            Assert.GreaterOrEqual(_stats.Weapon.Damage.Value * 2f, ChaserHealth);
        }

        [Test]
        public void FlatStacks_AddUp()
        {
            Apply("Multishot", 2);
            Apply("PiercingRounds", 2);
            Apply("Scavenger", 2);

            Assert.AreEqual(3f, _stats.Weapon.ProjectileCount.Value, Tolerance);
            Assert.AreEqual(2f, _stats.Weapon.Pierce.Value, Tolerance);
            Assert.AreEqual(4f, _stats.HealthPerKill.Value, Tolerance);
        }

        [Test]
        public void WithoutUpgrades_OneProjectile_NoPierce_NoHealPerKill()
        {
            Assert.AreEqual(1f, _stats.Weapon.ProjectileCount.Value);
            Assert.AreEqual(0f, _stats.Weapon.Pierce.Value);
            Assert.AreEqual(0f, _stats.HealthPerKill.Value);
        }

        [Test]
        public void ArmorPlating_RaisesMax_AndHealsExactly25()
        {
            _health.TakeDamage(60f);

            Apply("ArmorPlating");

            Assert.AreEqual(125f, _health.Max, Tolerance);
            Assert.AreEqual(65f, _health.Current, Tolerance);
        }

        [TestCase(60f, 80f)]
        [TestCase(40f, 100f)]
        [TestCase(10f, 100f)] // clamped
        public void RepairKit_Heals40_ButNotAboveMax(float damage, float expected)
        {
            _health.TakeDamage(damage);

            Apply("RepairKit");

            Assert.AreEqual(expected, _health.Current, Tolerance);
            Assert.AreEqual(100f, _health.Max, Tolerance);
        }

        [Test]
        public void RepairKit_DoesNotRevive()
        {
            _health.TakeDamage(1000f);

            Apply("RepairKit");

            Assert.IsTrue(_health.IsDead);
        }
    }
}
