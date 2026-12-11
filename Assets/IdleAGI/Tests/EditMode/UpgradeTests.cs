using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class UpgradeTests
    {
        private static GeneratorDefinition Hw(string id, double output = 1)
        {
            return new GeneratorDefinition(id, id, "", GeneratorTrack.Hardware, 0, Currency.Compute, 10, Currency.Compute, output);
        }

        private static GameSimulation SimWith(params UpgradeDefinition[] upgrades)
        {
            var generators = new[]
            {
                Hw("a"),
                Hw("b"),
                new GeneratorDefinition("r", "r", "", GeneratorTrack.Researcher, 0, Currency.Compute, 10, Currency.Research, 1),
            };
            var eras = new[] { new EraDefinition(0, "E0", 0), new EraDefinition(1, "E1", 10) };
            return new GameSimulation(new ContentCatalog(generators, eras, upgrades), BalanceConfig.CreateDefault());
        }

        private static UpgradeDefinition Up(string id, double cost, UnlockCondition unlock, params UpgradeEffect[] effects)
        {
            return new UpgradeDefinition(id, id, "concept", Currency.Compute, cost, unlock, effects);
        }

        [Test]
        public void Modifiers_StackMultiplicatively()
        {
            var mods = new Modifiers(new[]
            {
                UpgradeEffect.Generator("a", 2),
                UpgradeEffect.Generator("a", 3),
                UpgradeEffect.AllOf(GeneratorTrack.Hardware, 1.5),
                UpgradeEffect.Taps(2),
                UpgradeEffect.TapShare(0.01),
                UpgradeEffect.TapShare(0.02),
            });

            Assert.That(mods.ForGenerator(Hw("a")), Is.EqualTo(9d).Within(1e-9));
            Assert.That(mods.ForGenerator(Hw("b")), Is.EqualTo(1.5d).Within(1e-9));
            Assert.That(mods.TapMultiplier, Is.EqualTo(2d));
            Assert.That(mods.TapShareOfComputePerSecond, Is.EqualTo(0.03d).Within(1e-12));
        }

        [Test]
        public void Unlock_OwnedThreshold()
        {
            var up = Up("u", 5, UnlockCondition.Owned("a", 2), UpgradeEffect.Generator("a", 2));
            var sim = SimWith(up);

            sim.State.SetOwned("a", 1);
            Assert.That(sim.IsUpgradeAvailable(up), Is.False);

            sim.State.SetOwned("a", 2);
            Assert.That(sim.IsUpgradeAvailable(up), Is.True);
        }

        [Test]
        public void Unlock_EraThreshold()
        {
            var up = Up("u", 5, UnlockCondition.Era(1), UpgradeEffect.Taps(2));
            var sim = SimWith(up);
            Assert.That(sim.IsUpgradeUnlocked(up), Is.False);

            sim.Grant(Currency.Compute, 1e10);

            Assert.That(sim.IsUpgradeUnlocked(up), Is.True);
        }

        [Test]
        public void Buying_SpendsOnceAndAppliesMultiplier()
        {
            var up = Up("u", 50, UnlockCondition.Always, UpgradeEffect.Generator("a", 2));
            var sim = SimWith(up);
            sim.State.SetOwned("a", 3);
            sim.State.Compute = 120;
            UpgradeDefinition raised = null;
            sim.UpgradePurchased += u => raised = u;

            Assert.That(sim.ComputePerSecond, Is.EqualTo(3d));
            Assert.That(sim.ComputePerSecondWith(up), Is.EqualTo(6d));
            Assert.That(sim.TryBuyUpgrade(up), Is.True);

            Assert.That(sim.State.Compute, Is.EqualTo(70d));
            Assert.That(sim.ComputePerSecond, Is.EqualTo(6d));
            Assert.That(raised, Is.SameAs(up));
            Assert.That(sim.IsUpgradeAvailable(up), Is.False);
            Assert.That(sim.TryBuyUpgrade(up), Is.False, "upgrades are bought once");
            Assert.That(sim.State.Compute, Is.EqualTo(70d));
        }

        [Test]
        public void Buying_FailsWhenTooPoorOrLocked()
        {
            var up = Up("u", 50, UnlockCondition.Owned("a", 1), UpgradeEffect.Generator("a", 2));
            var sim = SimWith(up);
            sim.State.Compute = 1000;
            Assert.That(sim.TryBuyUpgrade(up), Is.False, "locked");

            sim.State.SetOwned("a", 1);
            sim.State.Compute = 49;
            Assert.That(sim.TryBuyUpgrade(up), Is.False, "too poor");
        }

        [Test]
        public void TrackMultiplier_OnlyAffectsThatTrack()
        {
            var up = Up("u", 1, UnlockCondition.Always, UpgradeEffect.AllOf(GeneratorTrack.Researcher, 2));
            var sim = SimWith(up);
            sim.State.SetOwned("a", 1);
            sim.State.SetOwned("r", 1);
            sim.State.Compute = 1;
            sim.TryBuyUpgrade(up);

            Assert.That(sim.ComputePerSecond, Is.EqualTo(1d));
            Assert.That(sim.ResearchPerSecond, Is.EqualTo(2d));
        }

        [Test]
        public void TapUpgrades_ChangeComputePerTap()
        {
            var taps = Up("t", 1, UnlockCondition.Always, UpgradeEffect.Taps(3));
            var share = Up("s", 1, UnlockCondition.Always, UpgradeEffect.TapShare(0.1));
            var sim = SimWith(taps, share);
            sim.State.SetOwned("a", 20);
            sim.State.Compute = 2;

            sim.TryBuyUpgrade(taps);
            sim.TryBuyUpgrade(share);

            // 1 base * 3 + 10% of 20/s
            Assert.That(sim.ComputePerTap, Is.EqualTo(5d).Within(1e-9));
        }

        [Test]
        public void Catalog_RejectsBadUpgrades()
        {
            var generators = new[] { Hw("a") };
            var eras = new[] { new EraDefinition(0, "E0", 0) };

            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("u", 1, UnlockCondition.Always, UpgradeEffect.Generator("missing", 2)) }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("u", 0, UnlockCondition.Always, UpgradeEffect.Taps(2)) }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("u", 1, UnlockCondition.Always) }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("u", 1, UnlockCondition.Owned("missing", 1), UpgradeEffect.Taps(2)) }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("u", 1, UnlockCondition.Era(5), UpgradeEffect.Taps(2)) }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[] { Up("a", 1, UnlockCondition.Always, UpgradeEffect.Taps(2)) }), "id clashes with a generator");
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, new[]
            {
                Up("u", 1, UnlockCondition.Always, UpgradeEffect.Taps(2)),
                Up("u", 1, UnlockCondition.Always, UpgradeEffect.Taps(2)),
            }));
        }

        [Test]
        public void PrototypeContent_HasUpgradesForEveryHardwareTier()
        {
            ContentCatalog content = PrototypeContent.Create();
            var tiers = new HashSet<string>();
            foreach (UpgradeDefinition upgrade in content.Upgrades)
            {
                Assert.That(upgrade.Concept, Is.Not.Empty, upgrade.Id);
                if (upgrade.Unlock.Kind == UnlockKind.OwnedAtLeast && upgrade.CostCurrency == Currency.Compute)
                {
                    tiers.Add(upgrade.Unlock.GeneratorId);
                }
            }

            foreach (GeneratorDefinition generator in content.Generators)
            {
                if (generator.Track == GeneratorTrack.Hardware)
                {
                    Assert.That(tiers, Has.Member(generator.Id));
                }
            }
        }

        [Test]
        public void Save_RoundTripsUpgradesAndDropsUnknownIds()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.AddUpgrade("up.overclocking");

            SaveData data = SaveMapper.ToSaveData(sim.State, DateTime.UtcNow);
            Assert.That(data.Version, Is.EqualTo(SaveData.CurrentVersion));
            data.Upgrades = new[] { "up.overclocking", "up.removed", null };

            GameState loaded = SaveMapper.FromSaveData(data, sim.Content);

            Assert.That(loaded.PurchasedUpgrades, Is.EquivalentTo(new[] { "up.overclocking" }));
        }

        [Test]
        public void Save_Version1LoadsWithNoUpgrades()
        {
            var data = new SaveData { Version = 1, Compute = 5, Upgrades = null };

            GameState loaded = SaveMapper.FromSaveData(data, PrototypeContent.Create());

            Assert.That(loaded.PurchasedUpgrades, Is.Empty);
            Assert.That(loaded.Compute, Is.EqualTo(5d));
        }

        [Test]
        public void ModifierCache_RefreshesAfterLoadStyleChange()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.beige_desktop", 1);
            Assert.That(sim.ComputePerSecond, Is.EqualTo(1d));

            sim.State.AddUpgrade("up.overclocking");

            Assert.That(sim.ComputePerSecond, Is.EqualTo(2d));
        }

        [Test]
        public void Describe_MergesSameFactorGenerators()
        {
            ContentCatalog content = PrototypeContent.Create();

            Assert.That(UpgradeRowState.DescribeEffects(content, content.GetUpgrade("up.gpu_programming")), Is.EqualTo("Gaming GPU and GPU Rig ×2"));
            Assert.That(UpgradeRowState.DescribeEffects(content, content.GetUpgrade("up.mixed_precision")), Is.EqualTo("All hardware ×1.5"));
            Assert.That(UpgradeRowState.DescribeEffects(content, content.GetUpgrade("up.data_pipeline")), Is.EqualTo("Taps also give 2% of Compute/s"));
            Assert.That(UpgradeRowState.DescribeEffects(content, content.GetUpgrade("up.backpropagation")), Is.EqualTo("Taps ×2"));
        }

        [Test]
        public void Row_ShowsCostAndAffordability()
        {
            var sim = TestFactory.CreateSimulation();
            UpgradeDefinition up = sim.Content.GetUpgrade("up.overclocking");
            sim.State.SetOwned("hw.beige_desktop", 1);
            sim.State.Compute = 999;

            var row = UpgradeRowState.Create(sim, up, false);

            Assert.That(row.Title, Is.EqualTo("Overclocking"));
            Assert.That(row.Effect, Is.EqualTo("Beige Desktop ×2"));
            Assert.That(row.CostLabel, Is.EqualTo("1.00 kFLOP"));
            Assert.That(row.CanBuy, Is.False);
            Assert.That(UpgradeRowState.Available(sim, Currency.Compute), Has.Member(up));
            Assert.That(UpgradeRowState.Available(sim, Currency.Research), Has.No.Member(up));
        }
    }
}
