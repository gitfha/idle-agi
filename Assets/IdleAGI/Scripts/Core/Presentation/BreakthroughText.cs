using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>One entry of the Archive tab: a discovered breakthrough card, or a "???" placeholder.</summary>
    public readonly struct ArchiveEntryState
    {
        public ArchiveEntryState(bool discovered, string title, string tag, string text, string effect, string iconId = null)
        {
            IconId = iconId;
            Discovered = discovered;
            Title = title;
            Tag = tag;
            Text = text;
            Effect = effect;
        }

        public string IconId { get; }

        public bool Discovered { get; }

        public string Title { get; }

        /// <summary>"REAL · 1958" or "SPECULATIVE"; for placeholders, the era it belongs to.</summary>
        public string Tag { get; }

        public string Text { get; }

        public string Effect { get; }
    }

    /// <summary>Texts for breakthroughs: shop rows, the "Eureka!" card and the Archive.</summary>
    public static class BreakthroughText
    {
        public const string Kicker = "BREAKTHROUGH";

        /// <summary>"REAL · 1958" or "SPECULATIVE": the game is always honest about which is which (GDD).</summary>
        public static string Tag(BreakthroughCard card, GameText language = null)
        {
            language ??= GameText.English;
            if (card.Tag == BreakthroughTag.Speculative)
            {
                return language.Pick("SPECULATIVE", "SPEKULATIV");
            }

            return string.IsNullOrEmpty(card.Year) ? "REAL" : "REAL · " + card.Year;
        }

        /// <summary>"4 of 12 breakthroughs discovered".</summary>
        public static string Progress(GameSimulation sim, GameText language = null)
        {
            if (language == GameText.German) return sim.BreakthroughsOwned() + " von " + Count(sim.Content) + " Durchbrüchen entdeckt";
            return sim.BreakthroughsOwned() + " of " + Count(sim.Content) + " breakthroughs discovered";
        }

        /// <summary>
        /// Archive entries in catalog order: discovered cards in full; undiscovered ones of eras already reached as
        /// "???"; later eras are left out so the Archive never spoils what is coming.
        /// </summary>
        public static List<ArchiveEntryState> Entries(GameSimulation sim, GameText language = null)
        {
            language ??= GameText.English;
            var entries = new List<ArchiveEntryState>();
            foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
            {
                if (!upgrade.IsBreakthrough)
                {
                    continue;
                }

                BreakthroughCard card = upgrade.Breakthrough;
                if (sim.State.HasUpgrade(upgrade.Id))
                {
                    entries.Add(new ArchiveEntryState(true, language.Get(upgrade.Id, upgrade.DisplayName), Tag(card, language), language.Get(upgrade.Id + ".text", card.Text), UpgradeRowState.DescribeEffects(sim.Content, upgrade, language), upgrade.Id));
                }
                else if (card.Era <= sim.CurrentEra)
                {
                    entries.Add(new ArchiveEntryState(false, FeatureTeaser.Label, language.Era(sim.Content.Eras[card.Era]), language.Pick("Not discovered yet. Breakthroughs are in the Research section of Upgrades.", "Noch nicht entdeckt. Durchbrüche findest du unter Ausbau im Bereich Forschung."), string.Empty));
                }
            }

            return entries;
        }

        private static int Count(ContentCatalog content)
        {
            int count = 0;
            foreach (UpgradeDefinition upgrade in content.Upgrades)
            {
                if (upgrade.IsBreakthrough)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
