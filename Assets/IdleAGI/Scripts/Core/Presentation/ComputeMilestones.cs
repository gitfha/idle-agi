using System;
using System.Collections.Generic;
using IdleAGI.Core.Numbers;

namespace IdleAGI.Core.Presentation
{
    /// <summary>Comparisons count operations, never the lab's speed. A multiply-add counts as two.</summary>
    public readonly struct ComputeMilestone
    {
        public ComputeMilestone(double threshold, string title, string comparison)
        {
            Threshold = threshold;
            Title = title;
            Comparison = comparison;
        }

        public double Threshold { get; }
        public string Title { get; }
        public string Comparison { get; }
    }

    public static class ComputeMilestones
    {
        public static IReadOnlyList<ComputeMilestone> All { get; } = Array.AsReadOnly(new[]
        {
            new ComputeMilestone(2048, "One tiny neuron", "Enough to multiply 1,024 inputs by their weights and add each result to a bias."),
            new ComputeMilestone(9 * 2 * 64 * 64, "Find an edge", "One 3×3 filter over a padded 64×64 image, with nine multiply-adds per pixel."),
            new ComputeMilestone(2 * 1024 * 1024, "A million connections", "Enough for one pass through a dense layer with 1,024 inputs and 1,024 outputs, before activation."),
            new ComputeMilestone(18 * 1920 * 1080, "Full HD", "Enough for one 3×3 filter over a 1920×1080 frame in grayscale, including the edges."),
            new ComputeMilestone(18d * 1920 * 1080 * 30, "Moving pictures", "One second of that grayscale filter at 30 full HD frames per second."),
            new ComputeMilestone(2d * 4096 * 4096 * 4096, "Matrix mountain", "Enough for a standard matrix multiply with two 4,096×4,096 arrays, accumulating into zeros."),
            new ComputeMilestone(1e12, "Terascale", "In 1997 a supercomputer passed one trillion operations per second on a linear algebra test. You have done that much work in total."),
            new ComputeMilestone(1e15, "Petascale", "One second at a quadrillion operations per second. A supercomputer cleared that benchmark in 2008."),
            new ComputeMilestone(1e18, "Exascale", "One second at a quintillion operations per second. A supercomputer cleared that benchmark in 2022."),
            new ComputeMilestone(3.14e23, "A landmark training run", "About as much compute as training a 175-billion-parameter language model in 2020.")
        });

        public static int Count(double lifetime)
        {
            int count = 0;
            while (count < All.Count && lifetime >= All[count].Threshold) count++;
            return count;
        }

        // A single offline grant can cross several thresholds. Show only the highest in the summary.
        public static string Summary(double before, double after, bool scientific)
        {
            int count = Count(after);
            int added = count - Count(before);
            if (added <= 0) return string.Empty;
            ComputeMilestone latest = All[count - 1];
            string prefix = added == 1 ? latest.Title : added + " milestones · " + latest.Title;
            return prefix + " · " + NumberFormatter.FormatFlop(latest.Threshold, scientific) + "\n" + latest.Comparison;
        }
    }
}
