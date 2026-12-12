using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Minigames
{
    /// <summary>Each activity uses the same timed two-choice rules and its own domain's practice limit.</summary>
    public sealed class TrainingActivity
    {
        private TrainingActivity(string domainId, string title, string instructions, IReadOnlyList<PreferenceItem> items)
        {
            DomainId = domainId;
            Title = title;
            Instructions = instructions;
            Items = items;
        }

        public string DomainId { get; }
        public string Title { get; }
        public string Instructions { get; }
        public IReadOnlyList<PreferenceItem> Items { get; }

        public static IReadOnlyList<TrainingActivity> All { get; } = Array.AsReadOnly(new[]
        {
            new TrainingActivity(PreferenceContent.DomainId, "Rate the answers", "Pick the more helpful reply to train Writing.", PreferenceContent.CreateWritingItems()),
            new TrainingActivity("dom.coding", "Pass both tests", "Choose the line that gives both expected results to train Coding.", CodeTests()),
            new TrainingActivity("dom.vision_art", "Pixel match", "Match a flipped or rotated sprite to train Vision & Art.", PixelPuzzles.Create())
        });

        public DomainDefinition OpenDomain(GameSimulation sim)
        {
            if (!sim.IsFeatureUnlocked(Feature.TrainingTab)) return null;
            foreach (var domain in sim.Content.Domains)
                if (domain.Id == DomainId && sim.IsDomainOpen(domain)) return domain;
            return null;
        }

        private static IReadOnlyList<PreferenceItem> CodeTests()
        {
            var items = new List<PreferenceItem>();
            // The first input passes both candidates. The second catches the error.
            void Test(int first, int second, string good, Func<int, int> correct, string bad, Func<int, int> bug)
            {
                if (correct(first) != bug(first) || correct(second) == bug(second))
                    throw new InvalidOperationException("The second unit test must distinguish the two answers.");
                string prompt = "Which line passes both tests?\nx = " + first + "   →   " + correct(first)
                    + "       x = " + second + "   →   " + correct(second);
                string lesson = "For x = " + second + ", the other line gives " + bug(second) + ".";
                items.Add(new PreferenceItem(prompt, "return " + good, "return " + bad, lesson));
            }
            Test(2, 5, "x + 2", x => x + 2, "x * 2", x => x * 2);
            Test(0, 3, "x * x", x => x * x, "x + x", x => x + x);
            Test(1, 4, "3 * x", x => 3 * x, "x + 2", x => x + 2);
            Test(0, 5, "8 - x", x => 8 - x, "8 + x", x => 8 + x);
            Test(3, 1, "x + 6", x => x + 6, "x * x", x => x * x);
            Test(2, 0, "x - 2", x => x - 2, "2 - x", x => 2 - x);
            Test(1, 3, "2 * (x + 1)", x => 2 * (x + 1), "x + 3", x => x + 3);
            Test(1, 5, "x + 4", x => x + 4, "5 * x", x => 5 * x);
            Test(4, 2, "x * x", x => x * x, "4 * x", x => 4 * x);
            Test(0, 2, "x + 1", x => x + 1, "1 - x", x => 1 - x);
            Test(3, 5, "x + x", x => x + x, "x + 3", x => x + 3);
            Test(0, 4, "3 * x + 1", x => 3 * x + 1, "x + 1", x => x + 1);
            return items.AsReadOnly();
        }
    }
}
