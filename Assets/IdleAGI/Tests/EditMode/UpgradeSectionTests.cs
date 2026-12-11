using IdleAGI.Core.Content;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class UpgradeSectionTests
    {
        [Test]
        public void Sections_SplitHardwareAndResearch()
        {
            ContentCatalog content = PrototypeContent.Create();

            Assert.That(UpgradeSections.SectionOf(content.GetGenerator("hw.gaming_gpu")), Is.EqualTo(UpgradeSection.Compute));
            Assert.That(UpgradeSections.SectionOf(content.GetGenerator("rs.postdoc")), Is.EqualTo(UpgradeSection.Research));
            Assert.That(UpgradeSections.SectionOf(content.GetUpgrade("up.overclocking")), Is.EqualTo(UpgradeSection.Compute));
            Assert.That(UpgradeSections.SectionOf(content.GetUpgrade("up.mixed_precision")), Is.EqualTo(UpgradeSection.Research));
        }

        [Test]
        public void Badge_ShowsWhenSomethingIsAffordable()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Funding = 0;

            Assert.That(UpgradeSections.HasAnyAffordable(sim), Is.False);

            sim.State.Funding = 15; // one Pocket Calculator
            Assert.That(UpgradeSections.HasAffordable(sim, UpgradeSection.Compute), Is.True);
            Assert.That(UpgradeSections.HasAffordable(sim, UpgradeSection.Research), Is.False);
            Assert.That(UpgradeSections.HasAnyAffordable(sim), Is.True);
        }

        [Test]
        public void Badge_IgnoresSectionsThatAreNotOpen()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.Funding = 1e6; // could afford a Grad Student, but Research is still locked

            Assert.That(UpgradeSections.IsOpen(sim, UpgradeSection.Research), Is.False);
            Assert.That(UpgradeSections.HasAffordable(sim, UpgradeSection.Research), Is.False);
        }

        [Test]
        public void Badge_CountsResearchUpgrades()
        {
            var sim = TestFactory.CreateSimulation(new GameState { LifetimeCompute = 1e4 }); // Research section open
            sim.State.Funding = 0;
            sim.State.SetOwned("rs.grad_student", 1);
            sim.State.Research = 15; // Backpropagation

            Assert.That(UpgradeSections.HasAffordable(sim, UpgradeSection.Research), Is.True);
            Assert.That(UpgradeSections.HasAffordable(sim, UpgradeSection.Safety), Is.False);
        }
    }
}
