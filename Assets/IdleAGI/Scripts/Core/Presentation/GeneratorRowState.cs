using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>
    /// Everything a shop row needs to draw itself, computed from the simulation.
    /// Lives in Core so the display rules are unit-tested; the Unity view only copies fields to labels.
    /// </summary>
    public readonly struct GeneratorRowState
    {
        private GeneratorRowState(
            bool isLocked,
            string title,
            string detail,
            string buyLabel,
            string costLabel,
            bool canBuy,
            int buyAmount, string preview = "")
        {
            IsLocked = isLocked;
            Title = title;
            Detail = detail;
            BuyLabel = buyLabel;
            CostLabel = costLabel;
            CanBuy = canBuy;
            BuyAmount = buyAmount;
            Preview = preview;
        }

        public bool IsLocked { get; }

        public string Title { get; }

        /// <summary>Owned count and output, or the unlock hint while locked.</summary>
        public string Detail { get; }

        public string BuyLabel { get; }

        public string CostLabel { get; }

        public bool CanBuy { get; }

        public string Preview { get; }

        public int BuyAmount { get; }

        public static GeneratorRowState Create(GameSimulation sim, GeneratorDefinition generator, BuyMode mode, bool scientific, GameText text = null)
        {
            text ??= GameText.English;
            if (!sim.IsUnlocked(generator))
            {
                string eraName = text.Era(sim.Content.Eras[generator.Era]);
                return new GeneratorRowState(true, "???", text.Pick("Unlocks in ", "Verfügbar ab ") + eraName, string.Empty, string.Empty, false, 0);
            }

            int owned = sim.GetOwned(generator);
            int amount = sim.ResolveBuyAmount(generator, mode);
            string each = CurrencyFormatter.FormatRate(generator.Produces, generator.BaseOutputPerSecond * sim.Modifiers.ForGenerator(generator), scientific);
            string detail = owned > 0
                ? text.Pick("Owned ", "Bestand ") + owned + " · " + CurrencyFormatter.FormatRate(generator.Produces, sim.GetOutputPerSecond(generator), scientific)
                : each + text.Pick(" each", " pro Stück");

            // Gross output includes active buffs. Training allocation affects the bank, not gross output.
            double gain = amount * generator.BaseOutputPerSecond * sim.Modifiers.ForGenerator(generator);
            gain *= generator.Produces == Currency.Compute
                ? sim.Buffs.Multiplier(BuffTarget.ComputeOutput)
                : sim.ResearchMultiplier * sim.Buffs.Multiplier(BuffTarget.Research);
            string preview = "+" + CurrencyFormatter.FormatRate(generator.Produces, gain, scientific);
            double cost = sim.GetCost(generator, amount);
            double missing = cost - sim.GetBalance(generator.CostCurrency);
            if (missing > 0 && generator.CostCurrency == Currency.Funding && sim.FundingPerSecond > 0)
            {
                double wait = System.Math.Ceiling(missing / sim.FundingPerSecond);
                if (wait <= 86400) preview += "  ·  ~" + NumberFormatter.FormatDuration(wait);
            }

            return new GeneratorRowState(
                false,
                text.Get(generator.Id, generator.DisplayName),
                detail,
                text.Pick("Buy ", "Kauf ×") + amount,
                CurrencyFormatter.Format(generator.CostCurrency, cost, scientific),
                sim.CanBuy(generator, amount),
                amount, preview);
        }
    }
}
