using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.Persistence;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class GameSimulationTests
    {
        [Test]
        public void FirstMinute_CanFundPerceptronWithTwoTapsPerSecond()
        {
            var sim = TestFactory.CreateSimulation();
            var calculator = sim.Content.GetGenerator("hw.pocket_calculator");
            var student = sim.Content.GetGenerator("rs.grad_student");
            for (int second = 0; second < 60 && !sim.State.HasPerceptron; second++)
            {
                sim.TryTap();
                sim.TryTap();
                if (sim.GetOwned(calculator) == 0)
                {
                    sim.TryBuy(calculator, 1);
                }
                else if (sim.GetOwned(student) == 0)
                {
                    sim.TryBuy(student, 1);
                }

                sim.Tick(1);
                sim.TryResearchPerceptron();
            }

            Assert.That(sim.ComputePerSecond, Is.EqualTo(0.4));
            Assert.That(sim.ComputePerTap, Is.EqualTo(2));
            Assert.That(sim.State.Research, Is.EqualTo(0).Within(1e-8));
        }

        [Test]
        public void Perceptron_ChargesOnceAndSurvivesReload()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Research = 3;
            Assert.That(sim.TryResearchPerceptron(), Is.False);
            Assert.That(sim.State.Research, Is.EqualTo(3));
            sim.State.Research = 10;
            Assert.That(sim.TryResearchPerceptron(), Is.True);
            var data = SaveMapper.ToSaveData(sim.State, System.DateTime.UtcNow);
            var loaded = TestFactory.CreateSimulation(SaveMapper.FromSaveData(data, sim.Content));
            Assert.That(loaded.TryResearchPerceptron(), Is.False);
            Assert.That(loaded.State.Research, Is.EqualTo(6));
            loaded.TryTap();
            Assert.That(loaded.State.Compute, Is.EqualTo(2));

            data.Version = 1;
            var legacy = TestFactory.CreateSimulation(SaveMapper.FromSaveData(data, sim.Content));
            Assert.That(legacy.ComputePerTap, Is.EqualTo(1));
            Assert.That(legacy.State.Research, Is.EqualTo(6));
        }

        [Test]
        public void NewGame_StartsEmptyInFirstEra()
        {
            var sim = TestFactory.CreateSimulation();

            Assert.That(sim.State.Compute, Is.EqualTo(0));
            Assert.That(sim.ComputePerSecond, Is.EqualTo(0));
            Assert.That(sim.CurrentEra, Is.EqualTo(0));
        }

        [Test]
        public void Tap_EarnsComputeAndCountsTowardLifetime()
        {
            var sim = TestFactory.CreateSimulation();

            Assert.That(sim.TryTap(), Is.True);

            Assert.That(sim.State.Compute, Is.EqualTo(sim.ComputePerTap));
            Assert.That(sim.State.LifetimeCompute, Is.EqualTo(sim.ComputePerTap));
            Assert.That(sim.State.TotalTaps, Is.EqualTo(1));
        }

        [Test]
        public void Tap_IsRateLimited()
        {
            var sim = TestFactory.CreateSimulation();
            int max = sim.Balance.MaxTapsPerSecond;

            int accepted = 0;
            for (int i = 0; i < max * 3; i++)
            {
                if (sim.TryTap())
                {
                    accepted++;
                }
            }

            Assert.That(accepted, Is.EqualTo(max), "burst capped at one second's worth");

            sim.Tick(0.5);
            Assert.That(sim.TryTap(), Is.True, "limiter refills over time");
        }

        [Test]
        public void Buy_DeductsCostAndAddsUnit()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition calculator = sim.Content.GetGenerator("hw.pocket_calculator");
            sim.State.Compute = 100;

            Assert.That(sim.TryBuy(calculator, 1), Is.True);

            Assert.That(sim.GetOwned(calculator), Is.EqualTo(1));
            Assert.That(sim.State.Compute, Is.EqualTo(85).Within(1e-9));
            Assert.That(sim.GetCost(calculator, 1), Is.EqualTo(17.25).Within(1e-9), "next unit costs 15% more");
        }

        [Test]
        public void Buy_FailsWithoutEnoughCompute()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition calculator = sim.Content.GetGenerator("hw.pocket_calculator");
            sim.State.Compute = 14;

            Assert.That(sim.TryBuy(calculator, 1), Is.False);
            Assert.That(sim.State.Compute, Is.EqualTo(14));
            Assert.That(sim.GetOwned(calculator), Is.EqualTo(0));
        }

        [Test]
        public void Buy_FailsForLockedEraGenerator()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition gpu = sim.Content.GetGenerator("hw.gaming_gpu");
            sim.State.Compute = 5_000; // affordable, but Era 1 is not reached yet

            Assert.That(sim.IsUnlocked(gpu), Is.False);
            Assert.That(sim.TryBuy(gpu, 1), Is.False);
        }

        [Test]
        public void Tick_ProducesComputeAndResearch()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.beige_desktop", 3);   // 3 compute/s
            sim.State.SetOwned("rs.grad_student", 5);    // 1 RP/s

            sim.Tick(10);

            Assert.That(sim.State.Compute, Is.EqualTo(30).Within(1e-9));
            Assert.That(sim.State.Research, Is.EqualTo(10).Within(1e-9));
            Assert.That(sim.State.PlaySeconds, Is.EqualTo(10).Within(1e-9));
        }

        [Test]
        public void Tick_IgnoresInvalidDeltas()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.beige_desktop", 1);

            sim.Tick(-5);
            sim.Tick(double.NaN);

            Assert.That(sim.State.Compute, Is.EqualTo(0));
        }

        [Test]
        public void Capability_FollowsLogOfLifetimeCompute()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.LifetimeCompute = 1e6 - 1; // log10(1 + x) = 6

            Assert.That(sim.Capability, Is.EqualTo(sim.Balance.CapabilityScale * 6).Within(1e-9));
        }

        [Test]
        public void Era_AdvancesWhenCapabilityPassesThreshold()
        {
            var sim = TestFactory.CreateSimulation();
            double era1Threshold = sim.Content.Eras[1].CapabilityThreshold;
            sim.State.LifetimeCompute = System.Math.Pow(10, era1Threshold / sim.Balance.CapabilityScale);

            Assert.That(sim.CurrentEra, Is.EqualTo(1));
            Assert.That(sim.IsUnlocked(sim.Content.GetGenerator("hw.gaming_gpu")), Is.True);
        }

        [Test]
        public void ResolveBuyAmount_MaxShowsAtLeastOne()
        {
            var sim = TestFactory.CreateSimulation();
            GeneratorDefinition calculator = sim.Content.GetGenerator("hw.pocket_calculator");

            Assert.That(sim.ResolveBuyAmount(calculator, BuyMode.Max), Is.EqualTo(1));

            sim.State.Compute = sim.GetCost(calculator, 7);
            Assert.That(sim.ResolveBuyAmount(calculator, BuyMode.Max), Is.EqualTo(7));
            Assert.That(sim.ResolveBuyAmount(calculator, BuyMode.Ten), Is.EqualTo(10));
        }
    }
}
