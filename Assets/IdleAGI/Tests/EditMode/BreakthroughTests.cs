using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class BreakthroughTests
    {
        private static readonly GeneratorDefinition Box =
            new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1);

        private static readonly EraDefinition[] TwoEras = { new EraDefinition(0, "Garage", 0), new EraDefinition(1, "Spark", 10) };

        private static UpgradeDefinition Bt(string id, int era, string requires, params UpgradeEffect[] effects)
        {
            return UpgradeDefinition.CreateBreakthrough(id, id, new BreakthroughCard(era, BreakthroughTag.Real, "1958", "text " + id), 10, requires, effects);
        }

        private static GameSimulation SmallSim(params UpgradeDefinition[] upgrades)
        {
            var content = new ContentCatalog(new[] { Box }, TwoEras, upgrades, Array.Empty<FeatureDefinition>());
            return new GameSimulation(content, BalanceConfig.CreateDefault(), new GameState(), new SystemRandomSource(1));
        }

        private static GameSimulation Prototype()
        {
            return new GameSimulation(PrototypeContent.Create(), BalanceConfig.CreateDefault(), new GameState(), new SystemRandomSource(1));
        }

        [Test]
        public void Prototype_HasTwelveBreakthroughs_ChainedWithinEachEra()
        {
            var content = PrototypeContent.Create();
            var lastOfEra = new Dictionary<int, string>();
            int count = 0;
            foreach (UpgradeDefinition upgrade in content.Upgrades)
            {
                if (!upgrade.IsBreakthrough)
                {
                    continue;
                }

                count++;
                int era = upgrade.Breakthrough.Era;
                lastOfEra.TryGetValue(era, out string previous);
                Assert.That(upgrade.Requires, Is.EqualTo(previous), upgrade.Id);
                Assert.That(upgrade.CostCurrency, Is.EqualTo(Currency.Research), upgrade.Id);
                Assert.That(upgrade.Breakthrough.Text, Is.Not.Empty, upgrade.Id);
                if (previous != null)
                {
                    Assert.That(upgrade.Cost, Is.GreaterThan(content.GetUpgrade(previous).Cost), upgrade.Id);
                }

                lastOfEra[era] = upgrade.Id;
            }

            Assert.That(count, Is.EqualTo(12));
        }

        [Test]
        public void Breakthrough_NeedsItsEraAndThePreviousOne()
        {
            var first = Bt("bt.one", 0, null, UpgradeEffect.Taps(2));
            var second = Bt("bt.two", 0, "bt.one", UpgradeEffect.Taps(2));
            var later = Bt("bt.later", 1, null, UpgradeEffect.Taps(2));
            var sim = SmallSim(first, second, later);
            sim.Grant(Currency.Research, 100);

            Assert.That(sim.IsUpgradeAvailable(first), Is.True);
            Assert.That(sim.IsUpgradeAvailable(second), Is.False);
            Assert.That(sim.IsUpgradeAvailable(later), Is.False);
            Assert.That(sim.TryBuyUpgrade(second), Is.False);

            Assert.That(sim.TryBuyUpgrade(first), Is.True);
            Assert.That(sim.IsUpgradeAvailable(second), Is.True);
            Assert.That(sim.GetBalance(Currency.Research), Is.EqualTo(90).Within(1e-9));
            Assert.That(sim.BreakthroughsOwned(), Is.EqualTo(1));
        }

        [Test]
        public void IntelligenceMultiplier_RaisesIntelligenceAndCanReachTheNextEra()
        {
            var smart = Bt("bt.smart", 0, null, UpgradeEffect.Intelligence(1.1));
            var sim = SmallSim(smart);
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(9.5));
            sim.Grant(Currency.Research, 10);
            Assert.That(sim.CurrentEra, Is.EqualTo(0));
            var eras = new List<int>();
            sim.EraReached += era => eras.Add(era);

            Assert.That(sim.TryBuyUpgrade(smart), Is.True);

            Assert.That(sim.Intelligence, Is.EqualTo(9.5 * 1.1).Within(1e-6));
            Assert.That(sim.CurrentEra, Is.EqualTo(1));
            Assert.That(eras, Is.EqualTo(new[] { 1 }));
            Assert.That(sim.LifetimeComputeForIntelligence(sim.Intelligence), Is.EqualTo(sim.State.LifetimeCompute).Within(sim.State.LifetimeCompute * 1e-9));
        }

        [Test]
        public void PaperFrequency_MakesPapersComeSooner()
        {
            var balance = BalanceConfig.CreateDefault();
            balance.PaperMinIntervalSeconds = 100;
            balance.PaperMaxIntervalSeconds = 100;
            var probe = Prototype();
            var state = new GameState { LifetimeCompute = probe.LifetimeComputeForIntelligence(12) };
            state.AddUpgrade("bt.superhuman_go");
            var sim = new GameSimulation(PrototypeContent.Create(), balance, state, new SystemRandomSource(1));
            Assert.That(sim.IsFeatureUnlocked(Feature.PaperDrops), Is.True);

            sim.Tick(49);
            Assert.That(sim.CurrentPaper, Is.Null);
            sim.Tick(2);
            Assert.That(sim.CurrentPaper, Is.Not.Null);
        }

        [Test]
        public void Archive_OpensWithTheFirstBreakthrough()
        {
            var sim = Prototype();
            Assert.That(sim.GetFeatureState(Feature.ArchiveTab), Is.Not.EqualTo(FeatureState.Unlocked));
            var unlocked = new List<Feature>();
            sim.FeatureUnlocked += feature => unlocked.Add(feature.Feature);

            sim.Grant(Currency.Research, 25);
            Assert.That(sim.TryBuyUpgrade(sim.Content.GetUpgrade("bt.perceptron")), Is.True);

            Assert.That(sim.IsFeatureUnlocked(Feature.ArchiveTab), Is.True);
            Assert.That(unlocked, Has.Member(Feature.ArchiveTab));
        }

        [Test]
        public void Tag_IsHonestAboutRealAndSpeculative()
        {
            Assert.That(BreakthroughText.Tag(new BreakthroughCard(0, BreakthroughTag.Real, "1958", "t")), Is.EqualTo("REAL · 1958"));
            Assert.That(BreakthroughText.Tag(new BreakthroughCard(0, BreakthroughTag.Real, null, "t")), Is.EqualTo("REAL"));
            Assert.That(BreakthroughText.Tag(new BreakthroughCard(0, BreakthroughTag.Speculative, "2031", "t")), Is.EqualTo("SPECULATIVE"));
        }

        [Test]
        public void Archive_ShowsDiscoveredCards_HidesFutureEras()
        {
            var sim = Prototype();
            Assert.That(BreakthroughText.Progress(sim), Is.EqualTo("0 of 12 breakthroughs discovered"));
            List<ArchiveEntryState> before = BreakthroughText.Entries(sim);
            Assert.That(before.Count, Is.EqualTo(4), "only Era 0 cards are listed");
            Assert.That(before.TrueForAll(e => !e.Discovered), Is.True);

            sim.Grant(Currency.Research, 25);
            sim.TryBuyUpgrade(sim.Content.GetUpgrade("bt.perceptron"));
            List<ArchiveEntryState> after = BreakthroughText.Entries(sim);

            Assert.That(BreakthroughText.Progress(sim), Is.EqualTo("1 of 12 breakthroughs discovered"));
            Assert.That(after[0].Discovered, Is.True);
            Assert.That(after[0].Tag, Is.EqualTo("REAL · 1958"));
            Assert.That(after[0].Effect, Contains.Substring("×2"));
            Assert.That(after[1].Discovered, Is.False);
            Assert.That(after[1].Title, Is.EqualTo(FeatureTeaser.Label));
        }

        [Test]
        public void Row_ShowsKickerAndDiscoverLabel()
        {
            var sim = Prototype();
            var row = UpgradeRowState.Create(sim, sim.Content.GetUpgrade("bt.perceptron"), false);
            Assert.That(row.Kicker, Is.EqualTo("BREAKTHROUGH · REAL · 1958"));
            Assert.That(row.BuyLabel, Does.StartWith("Discover\n"));

            UpgradeDefinition plain = null;
            foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
            {
                if (!upgrade.IsBreakthrough)
                {
                    plain = upgrade;
                    break;
                }
            }

            var plainRow = UpgradeRowState.Create(sim, plain, false);
            Assert.That(plainRow.Kicker, Is.Empty);
            Assert.That(plainRow.BuyLabel, Does.StartWith("Upgrade\n"));
        }

        [Test]
        public void Describe_NewEffectKinds()
        {
            var sim = SmallSim(Bt("bt.x", 0, null, UpgradeEffect.Intelligence(1.1), UpgradeEffect.PaperFrequency(2)));
            string text = UpgradeRowState.DescribeEffects(sim.Content, sim.Content.GetUpgrade("bt.x"));
            Assert.That(text, Contains.Substring("Intelligence ×1.1"));
            Assert.That(text, Contains.Substring("Papers ×2 as often"));
        }

        [Test]
        public void Catalog_RejectsBadBreakthroughs()
        {
            Assert.Throws<ArgumentException>(() => SmallSim(Bt("bt.two", 0, "bt.one", UpgradeEffect.Taps(2)), Bt("bt.one", 0, null, UpgradeEffect.Taps(2))));
            Assert.Throws<ArgumentException>(() => SmallSim(Bt("bt.far", 5, null, UpgradeEffect.Taps(2))));
        }
    }
}
