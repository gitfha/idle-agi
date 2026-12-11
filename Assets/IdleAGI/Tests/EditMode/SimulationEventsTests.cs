using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class SimulationEventsTests
    {
        [Test]
        public void Purchased_FiresWithGeneratorAndAmount()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition calculator = sim.Content.GetGenerator("hw.pocket_calculator");
            sim.State.Funding = 1000;
            GeneratorDefinition bought = null;
            int amount = 0;
            sim.Purchased += (g, n) => { bought = g; amount = n; };

            sim.TryBuy(calculator, 3);

            Assert.That(bought, Is.SameAs(calculator));
            Assert.That(amount, Is.EqualTo(3));
        }

        [Test]
        public void Purchased_DoesNotFireOnFailedBuy()
        {
            var sim = TestFactory.CreateSimulation();
            int fired = 0;
            sim.State.Funding = 0;
            sim.Purchased += (g, n) => fired++;

            sim.TryBuy(sim.Content.GetGenerator("hw.pocket_calculator"), 1);

            Assert.That(fired, Is.EqualTo(0));
        }

        [Test]
        public void EraReached_FiresOncePerEraInOrder()
        {
            var sim = TestFactory.CreateSimulation();
            var eras = new List<int>();
            sim.EraReached += eras.Add;

            // Enough compute to jump straight past Era 1 into Era 2.
            sim.Grant(Currency.Compute, ComputeForIntelligence(sim, sim.Content.Eras[2].IntelligenceThreshold));
            sim.Grant(Currency.Compute, 1);

            Assert.That(eras, Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void EraReached_DoesNotFireForErasAlreadyReachedOnLoad()
        {
            var state = new GameState();
            var probe = TestFactory.CreateSimulation();
            state.LifetimeCompute = ComputeForIntelligence(probe, probe.Content.Eras[1].IntelligenceThreshold);
            var sim = TestFactory.CreateSimulation(state);
            var eras = new List<int>();
            sim.EraReached += eras.Add;

            sim.Grant(Currency.Compute, 1);

            Assert.That(eras, Is.Empty);
        }

        private static double ComputeForIntelligence(Simulation.GameSimulation sim, double intelligence)
        {
            return System.Math.Pow(10, intelligence / sim.Balance.IntelligenceScale) * 1.01;
        }
    }
}
