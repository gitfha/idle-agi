using System.Collections.Generic;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>What an upgrade row shows. Display rules live here so they are unit-tested.</summary>
    public readonly struct UpgradeRowState
    {
        private UpgradeRowState(string title, string effect, string costLabel, bool canBuy, string kicker, string buyLabel)
        {
            Title = title;
            Effect = effect;
            CostLabel = costLabel;
            CanBuy = canBuy;
            Kicker = kicker;
            BuyLabel = buyLabel;
        }

        /// <summary>"BREAKTHROUGH · REAL · 1958" above a breakthrough's title; empty for other upgrades.</summary>
        public string Kicker { get; }

        /// <summary>The buy button: "Upgrade" or, for breakthroughs, "Discover", then the cost.</summary>
        public string BuyLabel { get; }

        public string Title { get; }

        /// <summary>Short effect line, e.g. "Gaming GPU and GPU Rig ×2".</summary>
        public string Effect { get; }

        public string CostLabel { get; }

        public bool CanBuy { get; }

        public static UpgradeRowState Create(GameSimulation sim, UpgradeDefinition upgrade, bool scientific)
        {
            string cost = CurrencyFormatter.Format(upgrade.CostCurrency, upgrade.Cost, scientific);
            return new UpgradeRowState(
                upgrade.DisplayName,
                DescribeEffects(sim.Content, upgrade),
                cost,
                sim.CanBuyUpgrade(upgrade),
                upgrade.IsBreakthrough ? BreakthroughText.Kicker + " · " + BreakthroughText.Tag(upgrade.Breakthrough) : string.Empty,
                (upgrade.IsBreakthrough ? "Discover\n" : "Upgrade\n") + cost);
        }

        /// <summary>
        /// The upgrades the shop should list for one currency, in catalog order: unlocked and not yet bought.
        /// </summary>
        public static List<UpgradeDefinition> Available(GameSimulation sim, Economy.Currency costCurrency)
        {
            var list = new List<UpgradeDefinition>();
            foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
            {
                if (upgrade.CostCurrency == costCurrency && sim.IsUpgradeAvailable(upgrade))
                {
                    list.Add(upgrade);
                }
            }

            return list;
        }

        /// <summary>One line for all effects. Generator multipliers with the same factor are merged.</summary>
        public static string DescribeEffects(ContentCatalog content, UpgradeDefinition upgrade)
        {
            var parts = new List<string>();
            var names = new List<string>();
            double groupValue = 0d;

            void FlushGroup()
            {
                if (names.Count > 0)
                {
                    parts.Add(JoinNames(names) + " " + Times(groupValue));
                    names.Clear();
                }
            }

            foreach (UpgradeEffect effect in upgrade.Effects)
            {
                if (effect.Kind == UpgradeEffectKind.GeneratorMultiplier)
                {
                    if (names.Count > 0 && effect.Value != groupValue)
                    {
                        FlushGroup();
                    }

                    groupValue = effect.Value;
                    names.Add(content.TryGetGenerator(effect.GeneratorId, out GeneratorDefinition g) ? g.DisplayName : effect.GeneratorId);
                    continue;
                }

                FlushGroup();
                parts.Add(Describe(effect));
            }

            FlushGroup();
            return string.Join(", ", parts);
        }

        private static string Describe(UpgradeEffect effect)
        {
            switch (effect.Kind)
            {
                case UpgradeEffectKind.TrackMultiplier:
                    return (effect.Track == GeneratorTrack.Hardware ? "All hardware " : "All researchers ") + Times(effect.Value);
                case UpgradeEffectKind.TapMultiplier:
                    return "Taps " + Times(effect.Value);
                case UpgradeEffectKind.TapShareOfComputePerSecond:
                    return "Taps also give " + (effect.Value * 100d).ToString("0.#", CultureInfo.InvariantCulture) + "% of Compute/s";
                case UpgradeEffectKind.IntelligenceMultiplier:
                    return "Intelligence " + Times(effect.Value);
                case UpgradeEffectKind.PaperFrequency:
                    return "Papers " + Times(effect.Value) + " as often";
                default:
                    return string.Empty;
            }
        }

        private static string Times(double value)
        {
            return "×" + value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string JoinNames(List<string> names)
        {
            if (names.Count == 1)
            {
                return names[0];
            }

            return string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
        }
    }
}
