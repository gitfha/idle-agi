using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class PresentationTests
    {
        [Test]
        public void CurrencyFormatter_UsesUnitPerCurrency()
        {
            Assert.That(CurrencyFormatter.Format(Currency.Compute, 1500), Is.EqualTo("1.50 kFLOP"));
            Assert.That(CurrencyFormatter.Format(Currency.Research, 1500), Is.EqualTo("1.50K RP"));
            Assert.That(CurrencyFormatter.FormatRate(Currency.Research, 2), Is.EqualTo("2 RP/s"));
        }

        [Test]
        public void Row_ForLockedGenerator_HidesDetails()
        {
            var sim = TestFactory.CreateSimulation();

            var row = GeneratorRowState.Create(sim, sim.Content.GetGenerator("hw.gaming_gpu"), BuyMode.One, false);

            Assert.That(row.IsLocked, Is.True);
            Assert.That(row.Title, Is.EqualTo("???"));
            Assert.That(row.Detail, Is.EqualTo("Unlocks in Deep Learning Spark"));
            Assert.That(row.CanBuy, Is.False);
        }

        [Test]
        public void Row_ShowsOutputEachBeforeFirstPurchase()
        {
            var sim = TestFactory.CreateSimulation();

            var row = GeneratorRowState.Create(sim, sim.Content.GetGenerator("hw.beige_desktop"), BuyMode.One, false);

            Assert.That(row.IsLocked, Is.False);
            Assert.That(row.Title, Is.EqualTo("Beige Desktop"));
            Assert.That(row.Detail, Is.EqualTo("1 FLOP/s each"));
            Assert.That(row.BuyLabel, Is.EqualTo("Buy 1"));
            Assert.That(row.CostLabel, Is.EqualTo("100 FLOP"));
            Assert.That(row.CanBuy, Is.False);
        }

        [Test]
        public void Row_ShowsOwnedTotalsAndAffordability()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition desktop = sim.Content.GetGenerator("hw.beige_desktop");
            sim.State.SetOwned(desktop.Id, 3);
            sim.State.Compute = 1e6;

            var row = GeneratorRowState.Create(sim, desktop, BuyMode.Ten, false);

            Assert.That(row.Detail, Is.EqualTo("Owned 3 · 3 FLOP/s"));
            Assert.That(row.BuyLabel, Is.EqualTo("Buy 10"));
            Assert.That(row.BuyAmount, Is.EqualTo(10));
            Assert.That(row.CanBuy, Is.True);
        }

        [Test]
        public void Grant_AddsCurrencyAndCountsTowardLifetime()
        {
            var sim = TestFactory.CreateSimulation();

            sim.Grant(Currency.Compute, 500);
            sim.Grant(Currency.Research, 20);

            Assert.That(sim.State.Compute, Is.EqualTo(500));
            Assert.That(sim.State.LifetimeCompute, Is.EqualTo(500));
            Assert.That(sim.State.Research, Is.EqualTo(20));
        }
    }
}
