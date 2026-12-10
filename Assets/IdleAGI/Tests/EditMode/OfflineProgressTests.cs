using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class OfflineProgressTests
    {
        private const double Hour = 3600;
        private readonly BalanceConfig _balance = BalanceConfig.CreateDefault();

        [TestCase(0, 0)]
        [TestCase(-500, 0)]
        [TestCase(1 * Hour, 1 * Hour)]
        [TestCase(2 * Hour, 2 * Hour)]
        [TestCase(4 * Hour, 3 * Hour)]   // 2h full + 2h at 50%
        [TestCase(8 * Hour, 5 * Hour)]   // 2h full + 6h at 50%
        [TestCase(48 * Hour, 5 * Hour)]  // capped at 8h
        public void EffectiveSeconds_AppliesFalloffAndCap(double away, double expected)
        {
            Assert.That(OfflineProgress.EffectiveSeconds(away, _balance), Is.EqualTo(expected).Within(1e-6));
        }

        [Test]
        public void ApplyOfflineProgress_CreditsIncomeForEffectiveTime()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.beige_desktop", 10); // 10 compute/s

            OfflineReport report = sim.ApplyOfflineProgress(4 * Hour);

            Assert.That(report.ComputeGained, Is.EqualTo(10 * 3 * Hour).Within(1e-6));
            Assert.That(sim.State.Compute, Is.EqualTo(report.ComputeGained).Within(1e-6));
            Assert.That(sim.State.LifetimeCompute, Is.EqualTo(report.ComputeGained).Within(1e-6));
        }
    }
}
