using IdleAGI.Core.Presentation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class IntelligenceProgressTests
    {
        [Test]
        public void LifetimeComputeForIntelligence_InvertsIntelligence()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = 123_456;

            Assert.That(sim.LifetimeComputeForIntelligence(sim.Intelligence), Is.EqualTo(123_456).Within(1e-3));
            Assert.That(sim.LifetimeComputeForIntelligence(0), Is.EqualTo(0));
        }

        [Test]
        public void EachPointCostsTheSameFactorMore()
        {
            var sim = TestFactory.CreateSimulation();
            double ratio = (sim.LifetimeComputeForIntelligence(21) + 1) / (sim.LifetimeComputeForIntelligence(20) + 1);

            Assert.That(ratio, Is.EqualTo(System.Math.Pow(10, 1 / sim.Balance.IntelligenceScale)).Within(1e-9));
        }

        [Test]
        public void NewGame_ShowsZeroAndFirstEraTarget()
        {
            var sim = TestFactory.CreateSimulation();

            var progress = IntelligenceProgress.Create(sim, false);

            Assert.That(progress.Value, Is.EqualTo("0.0"));
            Assert.That(progress.EraProgress, Is.EqualTo(0f));
            Assert.That(progress.NextEraLabel, Is.EqualTo("Next: Deep Learning Spark at 10"));
        }

        [Test]
        public void EraProgress_IsFractionBetweenThresholds()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = sim.LifetimeComputeForIntelligence(17.5); // Era 1 (10) -> Era 2 (25)

            var progress = IntelligenceProgress.Create(sim, false);

            Assert.That(progress.Value, Is.EqualTo("17.5"));
            Assert.That(progress.EraProgress, Is.EqualTo(0.5f).Within(1e-4));
            Assert.That(progress.NextEraLabel, Is.EqualTo("Next: Transformer Era at 25"));
        }

        [Test]
        public void NextPoint_ShowsRemainingTrainingCompute()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = sim.LifetimeComputeForIntelligence(4); // exactly 4.0, next point is 5

            var progress = IntelligenceProgress.Create(sim, false);
            double expected = sim.LifetimeComputeForIntelligence(5) - sim.State.LifetimeCompute;

            Assert.That(progress.NextPointLabel, Is.EqualTo(
                "Next point: " + Numbers.NumberFormatter.FormatFlop(expected) + " more training"));
        }

        [Test]
        public void Explainer_StatesTheScalingFactor()
        {
            // Pin k so the test does not change with balancing: 10^(1/2.5) = 2.51.
            var balance = Content.BalanceConfig.CreateDefault();
            balance.IntelligenceScale = 2.5;
            var sim = new Simulation.GameSimulation(Content.PrototypeContent.Create(), balance);

            var progress = IntelligenceProgress.Create(sim, false);

            Assert.That(progress.Explainer, Is.EqualTo(
                "Every point of Intelligence needs about 2.5x more total training compute than the last."));
        }

        [Test]
        public void FinalEra_ShowsFullBar()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = sim.LifetimeComputeForIntelligence(160);

            var progress = IntelligenceProgress.Create(sim, false);

            Assert.That(progress.EraProgress, Is.EqualTo(1f));
            Assert.That(progress.NextEraLabel, Is.EqualTo("Final era reached"));
        }
    }
}
