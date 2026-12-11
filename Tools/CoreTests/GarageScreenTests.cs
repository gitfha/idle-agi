using IdleAGI.Runtime;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class GarageScreenTests
    {
        [Test]
        public void TapPurchaseHireResearchAndReturn()
        {
            var screen = new GarageScreen();
            var sim = TestFactory.CreateSimulation();
            Feedback Press(int x, int y) => screen.Press(sim, false, x, y, 1);
            Assert.That(Press(180, 273), Is.EqualTo(Feedback.Tap));
            sim.State.Compute = 65;
            Assert.That(Press(280, 445), Is.EqualTo(Feedback.Buy));
            Press(180, 607);
            Assert.That(Press(280, 525), Is.EqualTo(Feedback.Buy));
            sim.Tick(20);
            Assert.That(Press(280, 445), Is.EqualTo(Feedback.Discovery));
            Assert.That(sim.ComputePerTap, Is.EqualTo(2));
            Assert.That(screen.Press(sim, true, 180, 273, 4), Is.EqualTo(Feedback.None));
            Assert.That(screen.Press(sim, true, 180, 380, 4), Is.EqualTo(Feedback.Collect));
            Assert.That(sim.State.TotalTaps, Is.EqualTo(1));
        }

        [Test]
        public void BulkModeAppliesToSecondHardwarePage()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Compute = sim.State.LifetimeCompute = 1e6;
            var screen = new GarageScreen();
            screen.Press(sim, false, 140, 385, 1);
            screen.Press(sim, false, 270, 385, 1);
            screen.Press(sim, false, 280, 445, 1);
            Assert.That(sim.State.GetOwned("hw.gaming_gpu"), Is.EqualTo(10));
        }

        [Test]
        public void DrawAllTabsAndOfflineReport()
        {
            var sim = TestFactory.CreateSimulation();
            var screen = new GarageScreen();
            sim.State.Compute = sim.State.LifetimeCompute = 1e12;
            foreach (var item in sim.Content.Generators) sim.TryBuy(item, 10);
            for (int x = 60; x < 360; x += 120)
            {
                screen.Press(sim, false, x, 608, 1);
                screen.Draw(sim, null, 2);
                Assert.That(screen.Canvas.Pixels[0], Is.Not.Zero);
            }
            screen.Draw(sim, sim.ApplyOfflineProgress(7200), 3);
        }
    }
}
