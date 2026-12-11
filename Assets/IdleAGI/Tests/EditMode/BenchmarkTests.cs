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
    public class BenchmarkTests
    {
        private const double Era1 = 10;
        private const double Era2 = 25;

        private static GameSimulation SimAtIntelligence(double intelligence)
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = sim.LifetimeComputeForIntelligence(intelligence) * 1.0000001;
            return sim;
        }

        private static DomainDefinition Domain(GameSimulation sim, string id)
        {
            foreach (DomainDefinition domain in sim.Content.Domains)
            {
                if (domain.Id == id)
                {
                    return domain;
                }
            }

            throw new KeyNotFoundException(id);
        }

        [Test]
        public void Domains_AreClosedBeforeTheirEra()
        {
            var sim = SimAtIntelligence(Era1 + 5);

            Assert.That(sim.GetDomainProgress(Domain(sim, "dom.vision_art")).IsOpen, Is.True);
            DomainProgress writing = sim.GetDomainProgress(Domain(sim, "dom.writing"));
            Assert.That(writing.IsOpen, Is.False);
            Assert.That(writing.Capability, Is.EqualTo(0d));
            Assert.That(writing.EffectBonus, Is.EqualTo(0d));
        }

        [Test]
        public void Capability_IsIntelligenceAboveTheEraTimesAptitude()
        {
            var sim = SimAtIntelligence(Era2 + 10);

            Assert.That(sim.GetDomainProgress(Domain(sim, "dom.vision_art")).Capability, Is.EqualTo(25d).Within(1e-3), "(35 - 10) x 1.0");
            Assert.That(sim.GetDomainProgress(Domain(sim, "dom.writing")).Capability, Is.EqualTo(12d).Within(1e-3), "(35 - 25) x 1.2");
            Assert.That(sim.GetDomainProgress(Domain(sim, "dom.coding")).Capability, Is.EqualTo(9d).Within(1e-3), "(35 - 25) x 0.9: jagged");
        }

        [Test]
        public void Ladder_SaturatesInOrderWithPartialScore()
        {
            var domain = new DomainDefinition("d", "D", "D", 0, 1, DomainEffectKind.FundingBoost, 0.1, "P",
                new BenchmarkDefinition("A", 4), new BenchmarkDefinition("B", 10));

            DomainProgress mid = DomainProgress.Create(domain, 7, 0, true);
            Assert.That(mid.Saturated, Is.EqualTo(1));
            Assert.That(mid.CurrentBenchmark.DisplayName, Is.EqualTo("B"));
            Assert.That(mid.CurrentScore, Is.EqualTo(0.5d).Within(1e-9), "7 is halfway from 4 to 10");
            Assert.That(mid.Level, Is.EqualTo(1.5d).Within(1e-9));
            Assert.That(mid.LadderShare, Is.EqualTo(0.75d).Within(1e-9));
            Assert.That(mid.EffectBonus, Is.EqualTo(0.15d).Within(1e-9));

            DomainProgress done = DomainProgress.Create(domain, 50, 0, true);
            Assert.That(done.IsComplete, Is.True);
            Assert.That(done.Level, Is.EqualTo(2d));
            Assert.That(done.CurrentBenchmark.DisplayName, Is.EqualTo("B"));
        }

        [Test]
        public void ProductRevenue_AddsToInvestorIncome()
        {
            var sim = SimAtIntelligence(Era1 + 7); // Vision & Art capability 7: level 1.5, +30%

            double investors = sim.InvestorFundingPerSecond;
            Assert.That(sim.ProductFundingPerSecond, Is.EqualTo(investors * 0.3).Within(investors * 1e-5));
            Assert.That(sim.FundingPerSecond, Is.EqualTo(investors * 1.3).Within(investors * 1e-5));
        }

        [Test]
        public void CodingAssistant_BoostsResearch()
        {
            var sim = SimAtIntelligence(Era2 + 10); // Coding capability 9: level 1 + 5/6
            sim.State.SetOwned("rs.grad_student", 10); // 2 RP/s before the boost

            double codingBonus = (1d + 5d / 6d) * 0.25;
            Assert.That(sim.ResearchMultiplier, Is.EqualTo(1d + codingBonus).Within(1e-4));
            Assert.That(sim.ResearchPerSecond, Is.EqualTo(2d * (1d + codingBonus)).Within(1e-3));
        }

        [Test]
        public void Saturating_RaisesOneEventPerBenchmarkInOrder()
        {
            var sim = SimAtIntelligence(Era1);
            var names = new List<string>();
            sim.BenchmarkSaturated += (d, b) => names.Add(b.DisplayName);

            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(Era1 + 11));

            Assert.That(names, Is.EqualTo(new[] { "Digit Recognition", "Object Recognition" }));
        }

        [Test]
        public void LoadedSave_DoesNotAnnounceOldBenchmarks()
        {
            var state = new GameState();
            var sim0 = TestFactory.CreateSimulation();
            state.LifetimeCompute = sim0.LifetimeComputeForIntelligence(Era2 + 10);
            var sim = TestFactory.CreateSimulation(state);
            int events = 0;
            sim.BenchmarkSaturated += (d, b) => events++;

            sim.TryTap();

            Assert.That(events, Is.EqualTo(0));
        }

        [Test]
        public void Catalog_RejectsBadDomains()
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var eras = new[] { new EraDefinition(0, "E", 0) };
            var none = Array.Empty<UpgradeDefinition>();
            var noFeatures = Array.Empty<FeatureDefinition>();
            var b = new BenchmarkDefinition("B", 5);

            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, noFeatures, new[]
            {
                new DomainDefinition("d", "D", "D", 3, 1, DomainEffectKind.FundingBoost, 0.1, "P", b),
            }), "unknown era");
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, noFeatures, new[]
            {
                new DomainDefinition("d", "D", "D", 0, 1, DomainEffectKind.FundingBoost, 0.1, "P", new BenchmarkDefinition("A", 5), new BenchmarkDefinition("B", 5)),
            }), "ladder not ascending");
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, noFeatures, new[]
            {
                new DomainDefinition("d", "D", "D", 0, 1, DomainEffectKind.FundingBoost, 0.1, "P"),
            }), "no benchmarks");
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, none, noFeatures, new[]
            {
                new DomainDefinition("a", "D", "D", 0, 1, DomainEffectKind.FundingBoost, 0.1, "P", b),
            }), "id clashes with a generator");
        }

        [Test]
        public void Row_ShowsBenchmarkScoreAndEffect()
        {
            var sim = SimAtIntelligence(Era1 + 7);

            var art = DomainRowState.Create(sim, Domain(sim, "dom.vision_art"));
            Assert.That(art.Title, Is.EqualTo("Vision & Art"));
            Assert.That(art.Benchmark, Is.EqualTo("Object Recognition 50%"), "7 is halfway from 4 to 10");
            Assert.That(art.Effect, Is.EqualTo("Image product: +30% Funding"));
            Assert.That(art.RadarValue, Is.EqualTo(0.3d).Within(1e-3), "1.5 of 5 rungs: the radar and the segmented bar agree");
            Assert.That(art.Score, Is.EqualTo(0.5d).Within(1e-3));
            Assert.That(art.Rungs, Is.EqualTo(5));

            var writing = DomainRowState.Create(sim, Domain(sim, "dom.writing"));
            Assert.That(writing.IsOpen, Is.False);
            Assert.That(writing.Title, Is.EqualTo("???"));
            Assert.That(writing.Benchmark, Is.EqualTo("Opens in Transformer Era"));
        }

        [Test]
        public void Row_ShowsCompletedLadder()
        {
            var sim = SimAtIntelligence(Era1 + 60);

            var art = DomainRowState.Create(sim, Domain(sim, "dom.vision_art"));

            Assert.That(art.Benchmark, Is.EqualTo("All benchmarks saturated"));
            Assert.That(art.RadarValue, Is.EqualTo(1d));
        }
    }
}
