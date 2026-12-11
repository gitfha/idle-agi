using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>The sub-tabs of the Upgrades screen (Design v2, section 10).</summary>
    public enum UpgradeSection
    {
        /// <summary>Hardware and the upgrades that make it faster.</summary>
        Compute = 0,

        /// <summary>Researchers and technique upgrades.</summary>
        Research = 1,

        /// <summary>Safety projects (Milestone 3).</summary>
        Safety = 2,
    }

    /// <summary>Which section shows what, and whether a section has something the player can buy now.</summary>
    public static class UpgradeSections
    {
        public static UpgradeSection SectionOf(GeneratorDefinition generator)
        {
            return generator.Track == GeneratorTrack.Researcher ? UpgradeSection.Research : UpgradeSection.Compute;
        }

        public static UpgradeSection SectionOf(UpgradeDefinition upgrade)
        {
            return upgrade.CostCurrency == Currency.Research ? UpgradeSection.Research : UpgradeSection.Compute;
        }

        /// <summary>The unlock-schedule feature that opens a section; null for sections open from the start.</summary>
        public static Feature? FeatureOf(UpgradeSection section)
        {
            switch (section)
            {
                case UpgradeSection.Research:
                    return Feature.ResearchSection;
                case UpgradeSection.Safety:
                    return Feature.SafetySection;
                default:
                    return null;
            }
        }

        public static bool IsOpen(GameSimulation sim, UpgradeSection section)
        {
            Feature? feature = FeatureOf(section);
            return !feature.HasValue || sim.IsFeatureUnlocked(feature.Value);
        }

        /// <summary>
        /// True when at least one item in an open section can be bought right now (drives the badge dot).
        /// Sections that are not open yet never count.
        /// </summary>
        public static bool HasAffordable(GameSimulation sim, UpgradeSection section)
        {
            if (!IsOpen(sim, section))
            {
                return false;
            }

            foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
            {
                if (SectionOf(upgrade) == section && sim.CanBuyUpgrade(upgrade))
                {
                    return true;
                }
            }

            foreach (GeneratorDefinition generator in sim.Content.Generators)
            {
                if (SectionOf(generator) == section && sim.CanBuy(generator, 1))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>True when any section has something affordable (the badge on the Upgrades tab).</summary>
        public static bool HasAnyAffordable(GameSimulation sim)
        {
            return HasAffordable(sim, UpgradeSection.Compute)
                || HasAffordable(sim, UpgradeSection.Research)
                || HasAffordable(sim, UpgradeSection.Safety);
        }
    }
}
