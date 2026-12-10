using IdleAGI.Core.Content;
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
            int buyAmount)
        {
            IsLocked = isLocked;
            Title = title;
            Detail = detail;
            BuyLabel = buyLabel;
            CostLabel = costLabel;
            CanBuy = canBuy;
            BuyAmount = buyAmount;
        }

        public bool IsLocked { get; }

        public string Title { get; }

        /// <summary>Owned count and output, or the unlock hint while locked.</summary>
        public string Detail { get; }

        public string BuyLabel { get; }

        public string CostLabel { get; }

        public bool CanBuy { get; }

        public int BuyAmount { get; }

        public static GeneratorRowState Create(GameSimulation sim, GeneratorDefinition generator, BuyMode mode, bool scientific)
        {
            if (!sim.IsUnlocked(generator))
            {
                string eraName = sim.Content.Eras[generator.Era].DisplayName;
                return new GeneratorRowState(true, "???", "Unlocks in " + eraName, string.Empty, string.Empty, false, 0);
            }

            int owned = sim.GetOwned(generator);
            int amount = sim.ResolveBuyAmount(generator, mode);
            string each = CurrencyFormatter.FormatRate(generator.Produces, generator.BaseOutputPerSecond * sim.Modifiers.ForGenerator(generator), scientific);
            string detail = owned > 0
                ? "Owned " + owned + " · " + CurrencyFormatter.FormatRate(generator.Produces, sim.GetOutputPerSecond(generator), scientific)
                : each + " each";

            return new GeneratorRowState(
                false,
                generator.DisplayName,
                detail,
                "Buy " + amount,
                CurrencyFormatter.Format(generator.CostCurrency, sim.GetCost(generator, amount), scientific),
                sim.CanBuy(generator, amount),
                amount);
        }
    }
}
