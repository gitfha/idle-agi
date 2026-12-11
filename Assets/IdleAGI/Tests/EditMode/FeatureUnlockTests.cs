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
    public class FeatureUnlockTests
    {
        [Test]
        public void NewGame_OnlyTeasesTheFirstFeature()
        {
            var sim = TestFactory.CreateSimulation();

            Assert.That(sim.GetFeatureState(Feature.UpgradesTab), Is.EqualTo(FeatureState.Teased));
            Assert.That(sim.GetFeatureState(Feature.ResearchSection), Is.EqualTo(FeatureState.Hidden));
            Assert.That(sim.GetFeatureState(Feature.TrainingTab), Is.EqualTo(FeatureState.Hidden));
        }

        [Test]
        public void Tapping_OpensUpgradesOnceAndTeasesTheNext()
        {
            var sim = TestFactory.CreateSimulation();
            var opened = new List<Feature>();
            sim.FeatureUnlocked += f => opened.Add(f.Feature);

            for (int i = 0; i < 5; i++)
            {
                sim.TryTap();
            }

            sim.TryTap();

            Assert.That(opened, Is.EqualTo(new[] { Feature.UpgradesTab }));
            Assert.That(sim.IsFeatureUnlocked(Feature.UpgradesTab), Is.True);
            Assert.That(sim.GetFeatureState(Feature.ResearchSection), Is.EqualTo(FeatureState.Teased));
        }

        [Test]
        public void CrossingSeveralThresholds_OpensFeaturesInScheduleOrder()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.TotalTaps = 5;
            var opened = new List<Feature>();
            sim.FeatureUnlocked += f => opened.Add(f.Feature);

            sim.Grant(Currency.Compute, 1e10); // far past Era 2

            Assert.That(opened, Is.EqualTo(new[]
            {
                Feature.UpgradesTab, Feature.ResearchSection, Feature.BenchmarksTab, Feature.PaperDrops, Feature.TrainingTab,
            }));
            Assert.That(sim.GetFeatureState(Feature.ArchiveTab), Is.EqualTo(FeatureState.Teased), "still needs a breakthrough");
            Assert.That(sim.GetFeatureState(Feature.BulkBuy), Is.EqualTo(FeatureState.Hidden), "still needs 10 hardware");
        }

        [Test]
        public void BulkBuy_OpensAfterTenHardware()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Funding = 1e6;
            Feature? opened = null;
            sim.FeatureUnlocked += f => opened = f.Feature;

            sim.TryBuy(sim.Content.GetGenerator("hw.pocket_calculator"), 9);
            Assert.That(sim.IsFeatureUnlocked(Feature.BulkBuy), Is.False);

            sim.TryBuy(sim.Content.GetGenerator("hw.pocket_calculator"), 1);
            Assert.That(sim.IsFeatureUnlocked(Feature.BulkBuy), Is.True);
            Assert.That(opened, Is.EqualTo(Feature.BulkBuy));
        }

        [Test]
        public void LoadedSave_DoesNotAnnounceOpenFeaturesAgain()
        {
            var state = new GameState { TotalTaps = 100, LifetimeCompute = 1e10 };
            var sim = TestFactory.CreateSimulation(state);
            int events = 0;
            sim.FeatureUnlocked += f => events++;

            sim.TryTap();

            Assert.That(events, Is.EqualTo(0));
            Assert.That(sim.IsFeatureUnlocked(Feature.TrainingTab), Is.True);
        }

        [Test]
        public void FeaturesOutsideTheSchedule_AreOpen()
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var sim = new GameSimulation(new ContentCatalog(generators, new[] { new EraDefinition(0, "E", 0) }), BalanceConfig.CreateDefault());

            Assert.That(sim.GetFeatureState(Feature.TrainingTab), Is.EqualTo(FeatureState.Unlocked));
            Assert.That(sim.NextLockedFeature(), Is.Null);
        }

        [Test]
        public void Catalog_RejectsDuplicateOrBadFeatures()
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var eras = new[] { new EraDefinition(0, "E", 0) };
            var none = Array.Empty<UpgradeDefinition>();

            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, new[]
            {
                new FeatureDefinition(Feature.TrainingTab, FeatureUnlockKind.TotalTaps, 1, ""),
                new FeatureDefinition(Feature.TrainingTab, FeatureUnlockKind.TotalTaps, 2, ""),
            }));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, new[]
            {
                new FeatureDefinition(Feature.TrainingTab, FeatureUnlockKind.Era, 3, ""),
            }));
        }

        [Test]
        public void Teaser_HintsWhenTheFeatureOpens()
        {
            var sim = TestFactory.CreateSimulation();

            Assert.That(FeatureTeaser.Hint(sim, sim.GetFeatureDefinition(Feature.UpgradesTab)), Is.EqualTo("Tap the model to get started."));
            Assert.That(FeatureTeaser.Hint(sim, sim.GetFeatureDefinition(Feature.ResearchSection)), Is.EqualTo("Opens at Intelligence 8."));
            Assert.That(FeatureTeaser.Hint(sim, sim.GetFeatureDefinition(Feature.TrainingTab)), Is.EqualTo("Opens in Transformer Era."));
            Assert.That(FeatureTeaser.Hint(sim, sim.GetFeatureDefinition(Feature.BulkBuy)), Is.EqualTo("Opens when you own 10 hardware."));
        }
    }
}
