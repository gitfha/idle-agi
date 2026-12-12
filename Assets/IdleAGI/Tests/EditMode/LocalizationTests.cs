using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Presentation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class LocalizationTests
    {
        [TestCase("auto", "de-CH", true)]
        [TestCase("auto", "DE", true)]
        [TestCase("auto", "fr", false)]
        [TestCase("auto", null, false)]
        [TestCase("de", "en", true)]
        [TestCase("en", "de", false)]
        [TestCase("unknown", "de", false)]
        public void LanguageHonorsExplicitChoiceAndFallsBackToEnglish(string preference, string device, bool german)
        {
            Assert.That(GameText.Resolve(preference, device).IsGerman, Is.EqualTo(german));
            Assert.That(GameText.German.Get("unknown", "Original"), Is.EqualTo("Original"));
        }

        [Test]
        public void GermanCatalogCoversShopArchiveAndEras()
        {
            var content = PrototypeContent.Create();
            void Covered(string key)
            {
                Assert.That(GameText.German.Get(key, null), Is.Not.Null.And.Not.Empty, key);
                Assert.That(GameText.English.Get(key, "Original"), Is.EqualTo("Original"));
            }

            foreach (var era in content.Eras) Covered("era." + era.Index);
            foreach (var generator in content.Generators)
            {
                Covered(generator.Id);
                Covered(generator.Id + ".flavor");
            }
            foreach (var upgrade in content.Upgrades)
            {
                Covered(upgrade.Id);
                Covered(upgrade.Id + ".text");
            }
            foreach (var item in ComputeMilestones.All)
            {
                Covered(item.Id);
                Covered(item.Id + ".text");
            }
            Assert.That(LabGlossary.GermanEntries.Count, Is.EqualTo(LabGlossary.Entries.Count));
        }

        [Test]
        public void SwitchingLanguagesKeepsLockedNamesHiddenAndDoesNotMutatePrices()
        {
            var sim = TestFactory.CreateSimulation();
            var first = sim.Content.GetGenerator("hw.pocket_calculator");
            var later = sim.Content.GetGenerator("hw.gaming_gpu");
            var german = GeneratorRowState.Create(sim, first, BuyMode.One, false, GameText.German);
            var english = GeneratorRowState.Create(sim, first, BuyMode.One, false);
            Assert.That(german.Title, Is.EqualTo("Taschenrechner"));
            Assert.That(english.Title, Is.EqualTo("Pocket Calculator"));
            Assert.That(german.CostLabel, Is.EqualTo(english.CostLabel));
            Assert.That(german.CanBuy, Is.EqualTo(english.CanBuy));
            Assert.That(GeneratorRowState.Create(sim, later, BuyMode.One, false, GameText.German).Title, Is.EqualTo("???"));
            Assert.That(BreakthroughText.Entries(sim, GameText.German)[0].Title, Is.EqualTo("???"));
        }

        [Test]
        public void LocalizedDiscoveriesRoundTripById()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.AddUpgrade("bt.perceptron");
            var card = BreakthroughText.Entries(sim, GameText.German)[0];
            Assert.That(card.Title, Is.EqualTo("Perzeptron"));
            Assert.That(card.Text, Contains.Substring("Neuron"));
            var data = SaveMapper.ToSaveData(sim.State, DateTime.UtcNow);
            var loaded = TestFactory.CreateSimulation(SaveMapper.FromSaveData(data, sim.Content));
            var original = BreakthroughText.Entries(loaded)[0];
            Assert.That(original.Title, Is.EqualTo("Perceptron"));
            Assert.That(original.IconId, Is.EqualTo(card.IconId));
        }

        [Test]
        public void GermanOfflineSummaryUsesSameThresholds()
        {
            Assert.That(ComputeMilestones.Summary(0, 2047, false, GameText.German), Is.Empty);
            Assert.That(ComputeMilestones.Summary(0, 2048, false, GameText.German), Contains.Substring("Ein winziges Neuron"));
            Assert.That(ComputeMilestones.Summary(0, 73728, false, GameText.German), Contains.Substring("2 Meilensteine"));
        }
    }
}
