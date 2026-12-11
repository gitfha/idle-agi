using IdleAGI.BalanceSim;
using IdleAGI.Core.Content;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class BotTests
    {
        [Test]
        public void RichBotStillWaitsForVisibleShopAndResearch()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Funding = 10000;
            sim.State.Research = 100;
            Assert.That(Bot.BuyGreedy(sim, 0), Is.Zero);
            for (int i = 0; i < 5; i++) sim.TryTap();

            Assert.That(Bot.BuyGreedy(sim, 0), Is.Positive);
            Assert.That(sim.State.GetOwned("rs.grad_student"), Is.Zero);
            Assert.That(sim.State.Research, Is.EqualTo(100));
            sim.Tick(300);
            Assert.That(sim.IsFeatureUnlocked(Feature.ResearchSection), Is.True);
            sim.State.Funding = 10000;
            Bot.BuyGreedy(sim, 0);
            Assert.That(sim.State.GetOwned("rs.grad_student"), Is.Positive);
            Assert.That(sim.State.Research, Is.LessThan(100));
        }
    }
}
