using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class FundingTests
    {
        [Test]
        public void NewLab_StartsWithSeedFunding()
        {
            var sim = TestFactory.CreateSimulation();

            Assert.That(sim.State.Funding, Is.EqualTo(sim.Balance.StartingFunding));
            Assert.That(sim.CanBuy(sim.Content.GetGenerator("hw.pocket_calculator"), 1), Is.True, "the first hardware is affordable right away");
        }

        [Test]
        public void LoadedState_IsNotGivenSeedFundingAgain()
        {
            var sim = TestFactory.CreateSimulation(new GameState { Funding = 3 });

            Assert.That(sim.State.Funding, Is.EqualTo(3d));
        }

        [Test]
        public void InvestorIncome_GrowsExponentiallyWithIntelligence()
        {
            var balance = new BalanceConfig { InvestorBasePerSecond = 2, InvestorGrowthPerIntelligence = 1.5, IntelligenceScale = 1 };
            var sim = new GameSimulation(PrototypeContent.Create(), balance);

            Assert.That(sim.FundingPerSecond, Is.EqualTo(2d).Within(1e-9), "Intelligence 0");

            sim.State.LifetimeCompute = 99; // Intelligence = log10(100) = 2
            Assert.That(sim.FundingPerSecond, Is.EqualTo(2d * 1.5 * 1.5).Within(1e-9));
        }

        [Test]
        public void Tick_EarnsFunding()
        {
            var sim = TestFactory.CreateSimulation();
            double start = sim.State.Funding;
            double rate = sim.FundingPerSecond;

            sim.Tick(10);

            Assert.That(sim.State.Funding, Is.EqualTo(start + rate * 10).Within(1e-9));
        }

        [Test]
        public void OfflineProgress_IncludesFunding()
        {
            var sim = TestFactory.CreateSimulation();
            double rate = sim.FundingPerSecond;

            OfflineReport report = sim.ApplyOfflineProgress(600);

            Assert.That(report.FundingGained, Is.EqualTo(rate * 600).Within(1e-9));
            Assert.That(report.HasGains, Is.True);
        }

        [Test]
        public void HardwareAndResearchers_CostFunding_TierUpgradesCostCompute()
        {
            ContentCatalog content = PrototypeContent.Create();

            foreach (GeneratorDefinition generator in content.Generators)
            {
                Assert.That(generator.CostCurrency, Is.EqualTo(Currency.Funding), generator.Id);
            }

            Assert.That(content.GetUpgrade("up.overclocking").CostCurrency, Is.EqualTo(Currency.Compute));
        }

        [Test]
        public void Formatter_ShowsDollars()
        {
            Assert.That(CurrencyFormatter.Format(Currency.Funding, 1500), Is.EqualTo("$1.50K"));
            Assert.That(CurrencyFormatter.FormatRate(Currency.Funding, 3), Is.EqualTo("$3/s"));
        }

        [Test]
        public void Save_RoundTripsFunding()
        {
            var state = new GameState { Funding = 1234.5 };

            SaveData data = SaveMapper.ToSaveData(state, DateTime.UtcNow);
            GameState loaded = SaveMapper.FromSaveData(data, PrototypeContent.Create());

            Assert.That(loaded.Funding, Is.EqualTo(1234.5));
        }

        [Test]
        public void Save_Version2LoadsWithZeroFunding()
        {
            var data = new SaveData { Version = 2, Compute = 50 };

            GameState loaded = SaveMapper.FromSaveData(data, PrototypeContent.Create());

            Assert.That(loaded.Funding, Is.EqualTo(0d));
            Assert.That(loaded.Compute, Is.EqualTo(50d));
        }

        [Test]
        public void Save_CorruptFundingIsClamped()
        {
            var data = new SaveData { Funding = double.NaN };

            Assert.That(SaveMapper.FromSaveData(data, PrototypeContent.Create()).Funding, Is.EqualTo(0d));
        }
    }
}
