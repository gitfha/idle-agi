using System;
using System.Collections.Generic;
using IdleAGI.Core.Numbers;

namespace IdleAGI.Core.Presentation
{
    /// <summary>Comparisons count operations, never the lab's speed. A multiply-add counts as two.</summary>
    public readonly struct ComputeMilestone
    {
        public ComputeMilestone(string id, double threshold, string title, string comparison)
        {
            Id = id;
            Threshold = threshold;
            Title = title;
            Comparison = comparison;
        }

        public string Id { get; }
        public double Threshold { get; }
        public string Title { get; }
        public string Comparison { get; }
    }

    public static class ComputeMilestones
    {
        public static IReadOnlyList<ComputeMilestone> All { get; } = Array.AsReadOnly(new[]
        {
            new ComputeMilestone("milestone.neuron", 2048, "One tiny neuron", "Enough to multiply 1,024 inputs by their weights and add each result to a bias."),
            new ComputeMilestone("milestone.edge", 9 * 2 * 64 * 64, "Find an edge", "One 3×3 filter over a padded 64×64 image, with nine multiply-adds per pixel."),
            new ComputeMilestone("milestone.layer", 2 * 1024 * 1024, "A million connections", "Enough for one pass through a dense layer with 1,024 inputs and 1,024 outputs, before activation."),
            new ComputeMilestone("milestone.hd", 18 * 1920 * 1080, "Full HD", "Enough for one 3×3 filter over a 1920×1080 frame in grayscale, including the edges."),
            new ComputeMilestone("milestone.video", 18d * 1920 * 1080 * 30, "Moving pictures", "One second of that grayscale filter at 30 full HD frames per second."),
            new ComputeMilestone("milestone.matrix", 2d * 4096 * 4096 * 4096, "Matrix mountain", "Enough for a standard matrix multiply with two 4,096×4,096 arrays, accumulating into zeros."),
            new ComputeMilestone("milestone.terascale", 1e12, "Terascale", "In 1997 a supercomputer passed one trillion operations per second on a linear algebra test. You have done that much work in total."),
            new ComputeMilestone("milestone.petascale", 1e15, "Petascale", "One second at a quadrillion operations per second. A supercomputer cleared that benchmark in 2008."),
            new ComputeMilestone("milestone.exascale", 1e18, "Exascale", "One second at a quintillion operations per second. A supercomputer cleared that benchmark in 2022."),
            new ComputeMilestone("milestone.training", 3.14e23, "A landmark training run", "About as much compute as training a 175-billion-parameter language model in 2020.")
        });

        public static ComputeMilestone Localized(int index, GameText language)
        {
            var item = All[index];
            if (!language.IsGerman) return item;
            return new ComputeMilestone(item.Id, item.Threshold, language.Get(item.Id, item.Title),
                language.Get(item.Id + ".text", item.Comparison));
        }

        public static int Count(double lifetime)
        {
            int count = 0;
            while (count < All.Count && lifetime >= All[count].Threshold) count++;
            return count;
        }

        // A single offline grant can cross several thresholds. Show only the highest in the summary.
        public static string Summary(double before, double after, bool scientific, GameText language = null)
        {
            language ??= GameText.English;
            int count = Count(after);
            int added = count - Count(before);
            if (added <= 0) return string.Empty;
            ComputeMilestone latest = Localized(count - 1, language);
            string prefix = added == 1 ? latest.Title : added + language.Pick(" milestones · ", " Meilensteine · ") + latest.Title;
            return prefix + " · " + NumberFormatter.FormatFlop(latest.Threshold, scientific) + "\n" + latest.Comparison;
        }
    }
}
