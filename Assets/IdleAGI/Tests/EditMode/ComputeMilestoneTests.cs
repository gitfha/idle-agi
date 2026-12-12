using System.Collections.Generic;
using IdleAGI.Core.Presentation;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class ComputeMilestoneTests
    {
        [Test]
        public void ThresholdsAreOrderedAndInclusive()
        {
            double previous = 0;
            Assert.That(ComputeMilestones.Count(previous), Is.Zero);
            for (int i = 0; i < ComputeMilestones.All.Count; i++)
            {
                var item = ComputeMilestones.All[i];
                Assert.That(item.Threshold, Is.GreaterThan(previous));
                Assert.That(ComputeMilestones.Count(item.Threshold), Is.EqualTo(i + 1));
                Assert.That(ComputeMilestones.Summary(previous, item.Threshold, false), Contains.Substring(item.Title));
                previous = item.Threshold;
            }
            Assert.That(ComputeMilestones.Count(double.MaxValue), Is.EqualTo(ComputeMilestones.All.Count));
        }

        [TestCase(0, 2047)]
        [TestCase(2048, 2048)]
        [TestCase(2048, 5000)]
        [TestCase(1e12, 0)]
        public void NoNewRecordStaysQuiet(double from, double to)
        {
            Assert.That(ComputeMilestones.Summary(from, to, false), Is.Empty);
        }

        [Test]
        public void OfflineSummaryIncludesOnlyTheHighestCrossing()
        {
            var sim = TestFactory.CreateSimulation();
            sim.State.SetOwned("hw.beige_desktop", 10);
            var report = sim.ApplyOfflineProgress(14400);
            Assert.That(report.TrainingCompute, Is.Zero);
            string summary = ComputeMilestones.Summary(report.LifetimeBefore, report.LifetimeAfter, true);
            Assert.That(summary, Contains.Substring("2 milestones"));
            Assert.That(summary, Contains.Substring("Find an edge"));
            Assert.That(summary, Contains.Substring("e4 FLOP"));
            Assert.That(summary.Contains("tiny neuron"), Is.False);
            Assert.That(ComputeMilestones.Summary(report.LifetimeAfter, sim.State.LifetimeCompute, false), Is.Empty);
        }

        [Test]
        public void GlossaryHasUniqueTermsAndDefinitions()
        {
            var terms = new HashSet<string>();
            foreach (var entry in LabGlossary.Entries)
            {
                Assert.That(terms.Add(entry.Term), Is.True);
                Assert.That(entry.Topic, Is.Not.Empty);
                Assert.That(entry.Meaning, Is.Not.Empty);
            }
            Assert.That(terms, Has.Member("FLOP"));
        }
    }
}
