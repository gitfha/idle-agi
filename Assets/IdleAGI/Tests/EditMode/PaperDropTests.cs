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
    public class PaperDropTests
    {
        /// <summary>Returns the given numbers in order, then repeats the last one.</summary>
        private sealed class FixedRandom : IRandomSource
        {
            private readonly Queue<double> _values;
            private double _last;

            public FixedRandom(params double[] values)
            {
                _values = new Queue<double>(values);
            }

            public double NextDouble()
            {
                if (_values.Count > 0)
                {
                    _last = _values.Dequeue();
                }

                return _last;
            }
        }

        private static readonly BuffDefinition Triple = new BuffDefinition("b.triple", "Triple", BuffTarget.ComputeOutput, 3, 30);
        private static readonly BuffDefinition Taps = new BuffDefinition("b.taps", "Taps", BuffTarget.Taps, 7, 15);

        private static GameSimulation Sim(IRandomSource random, params PaperOutcomeDefinition[] outcomes)
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var eras = new[] { new EraDefinition(0, "E", 0) };
            var content = new ContentCatalog(generators, eras, Array.Empty<UpgradeDefinition>(), Array.Empty<FeatureDefinition>(), null, outcomes);
            var balance = new BalanceConfig { PaperMinIntervalSeconds = 100, PaperMaxIntervalSeconds = 200, PaperWindowSeconds = 8 };
            var sim = new GameSimulation(content, balance, new GameState(), random);
            sim.State.SetOwned("a", 10);
            return sim;
        }

        [Test]
        public void Buffs_StackAcrossKindsAndRefreshThemselves()
        {
            var buffs = new Buffs();
            buffs.Add(Triple);
            buffs.Add(new BuffDefinition("b.double", "Double", BuffTarget.ComputeOutput, 2, 10));
            buffs.Add(Taps);

            Assert.That(buffs.Multiplier(BuffTarget.ComputeOutput), Is.EqualTo(6d));
            Assert.That(buffs.Multiplier(BuffTarget.Taps), Is.EqualTo(7d));
            Assert.That(buffs.Multiplier(BuffTarget.Funding), Is.EqualTo(1d));

            buffs.Advance(20);
            buffs.Add(Triple);
            Assert.That(buffs.Active.Count, Is.EqualTo(1), "the 10 s and 15 s buffs ran out; Triple was refreshed, not added twice");
            Assert.That(buffs.Active[0].RemainingSeconds, Is.EqualTo(30d));
            Assert.That(buffs.Multiplier(BuffTarget.ComputeOutput), Is.EqualTo(3d));
        }

        [Test]
        public void Paper_SpawnsAfterTheIntervalAndExpiresAfterTheWindow()
        {
            var sim = Sim(new FixedRandom(0.5), new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.Buff, 1, Triple));
            int spawned = 0;
            int expired = 0;
            sim.PaperSpawned += () => spawned++;
            sim.PaperExpired += () => expired++;

            sim.Tick(149);
            Assert.That(sim.CurrentPaper, Is.Null, "interval is 100 + 0.5 x 100 = 150 s");

            sim.Tick(1);
            Assert.That(sim.CurrentPaper, Is.Not.Null);
            Assert.That(spawned, Is.EqualTo(1));

            sim.Tick(4);
            Assert.That(sim.CurrentPaper.Progress, Is.EqualTo(0.5d).Within(1e-9));

            sim.Tick(4);
            Assert.That(sim.CurrentPaper, Is.Null);
            Assert.That(expired, Is.EqualTo(1));
        }

        [Test]
        public void CollectingABuffPaper_MultipliesOutput()
        {
            var sim = Sim(new FixedRandom(0, 0.1), new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.Buff, 1, Triple));
            PaperResult? result = null;
            sim.PaperCollected += r => result = r;
            sim.Tick(100);

            Assert.That(sim.TryCollectPaper(), Is.True);

            Assert.That(result.HasValue, Is.True);
            Assert.That(result.Value.Outcome.Id, Is.EqualTo("p"));
            Assert.That(sim.ComputePerSecond, Is.EqualTo(30d), "10/s x 3");
            Assert.That(sim.TryCollectPaper(), Is.False, "a paper can only be collected once");
        }

        [Test]
        public void TapBuff_MultipliesTaps()
        {
            var sim = Sim(new FixedRandom(0, 0.1), new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.Buff, 1, Taps));
            sim.Tick(100);
            sim.TryCollectPaper();

            Assert.That(sim.ComputePerTap, Is.EqualTo(7d));

            sim.Tick(15);
            Assert.That(sim.ComputePerTap, Is.EqualTo(1d), "buff ran out");
        }

        [Test]
        public void Roll_FollowsWeightsAndSkipsWorthlessOutcomes()
        {
            var research = new PaperOutcomeDefinition("p.research", "R", PaperOutcomeKind.ResearchLump, 100, seconds: 60);
            var funding = new PaperOutcomeDefinition("p.funding", "F", PaperOutcomeKind.FundingLump, 1, seconds: 60);
            // No researchers: the Research lump would be worth 0, so even a heavily weighted roll gives Funding.
            var sim = Sim(new FixedRandom(0, 0.0), research, funding);
            PaperResult? result = null;
            sim.PaperCollected += r => result = r;
            sim.Tick(100);
            double rate = sim.FundingPerSecond;

            sim.TryCollectPaper();

            Assert.That(result.Value.Outcome.Id, Is.EqualTo("p.funding"));
            Assert.That(result.Value.Amount, Is.EqualTo(rate * 60).Within(1e-6));
        }

        [Test]
        public void ComputeLump_IsAShareOfTheBankCappedByProduction()
        {
            var lucky = new PaperOutcomeDefinition("p", "Lucky", PaperOutcomeKind.ComputeLump, 1, seconds: 60, bankShare: 0.15);
            var sim = Sim(new FixedRandom(0), lucky);

            sim.State.Compute = 1000;
            Assert.That(sim.PaperOutcomeValue(lucky), Is.EqualTo(150d).Within(1e-9), "15% of the bank");

            sim.State.Compute = 1e9;
            Assert.That(sim.PaperOutcomeValue(lucky), Is.EqualTo(600d).Within(1e-9), "capped at 60 s of 10/s");
        }

        [Test]
        public void Offline_ClearsBuffsAndPapers()
        {
            var sim = Sim(new FixedRandom(0, 0.1), new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.Buff, 1, Triple));
            sim.Tick(100);
            sim.TryCollectPaper();

            OfflineReport report = sim.ApplyOfflineProgress(600);

            Assert.That(sim.Buffs.Active, Is.Empty);
            Assert.That(report.ComputeGained, Is.EqualTo(10d * 600).Within(1e-6), "no buff while away");
        }

        [Test]
        public void SpawnPaperNow_ShowsOnePaperImmediately()
        {
            var sim = TestFactory.CreateSimulation();
            int spawned = 0;
            sim.PaperSpawned += () => spawned++;

            sim.SpawnPaperNow();
            sim.SpawnPaperNow();

            Assert.That(sim.CurrentPaper, Is.Not.Null);
            Assert.That(spawned, Is.EqualTo(1), "never two papers at once");
            Assert.That(sim.TryCollectPaper(), Is.True);
        }

        [Test]
        public void Papers_WaitForTheirFeature()
        {
            var sim = TestFactory.CreateSimulation();

            sim.Tick(10_000);

            Assert.That(sim.IsFeatureUnlocked(Feature.PaperDrops), Is.False);
            Assert.That(sim.CurrentPaper, Is.Null);
        }

        [Test]
        public void Catalog_RejectsBadOutcomes()
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var eras = new[] { new EraDefinition(0, "E", 0) };

            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, Array.Empty<UpgradeDefinition>(), Array.Empty<FeatureDefinition>(), null,
                new[] { new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.Buff, 1) }), "buff outcome without a buff");
            Assert.Throws<ArgumentException>(() => new ContentCatalog(generators, eras, Array.Empty<UpgradeDefinition>(), Array.Empty<FeatureDefinition>(), null,
                new[] { new PaperOutcomeDefinition("p", "P", PaperOutcomeKind.FundingLump, 0, seconds: 1) }), "zero weight");
        }

        [Test]
        public void Text_DescribesOutcomesAndBuffs()
        {
            var sim = Sim(new FixedRandom(0));

            Assert.That(PaperText.Describe(new PaperResult(new PaperOutcomeDefinition("p", "Scaling Insight", PaperOutcomeKind.Buff, 1, Triple), 0), false),
                Is.EqualTo("Scaling Insight! Compute ×3 for 30s"));
            Assert.That(PaperText.Describe(new PaperResult(new PaperOutcomeDefinition("p", "Viral Demo", PaperOutcomeKind.FundingLump, 1, seconds: 60), 1500), false),
                Is.EqualTo("Viral Demo! +$1.50K"));
            Assert.That(PaperText.Describe(new PaperResult(new PaperOutcomeDefinition("p", "AI Winter", PaperOutcomeKind.Buff, 1,
                new BuffDefinition("b", "AI Winter", BuffTarget.Funding, 0.5, 30)), 0), false), Is.EqualTo("AI Winter! Funding ×0.5 for 30s"));

            sim.Buffs.Add(Triple);
            sim.Buffs.Advance(5.5);
            Assert.That(PaperText.Chip(sim.Buffs.Active[0]), Is.EqualTo("Compute ×3 · 25s"), "24.5 s left counts down as 25");
        }
    }
}
