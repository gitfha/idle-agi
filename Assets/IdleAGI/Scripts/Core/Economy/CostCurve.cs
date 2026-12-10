using System;

namespace IdleAGI.Core.Economy
{
    /// <summary>
    /// Classic idle-game cost curve: cost_n = base * growth^n (GDD: Cost and output formulas).
    /// All methods are pure so they can be unit-tested and reused by the UI for previews.
    /// </summary>
    public static class CostCurve
    {
        /// <summary>Price of the next single unit when <paramref name="owned"/> are already owned.</summary>
        public static double NextCost(double baseCost, double growth, int owned)
        {
            return baseCost * Math.Pow(growth, owned);
        }

        /// <summary>Total price of buying <paramref name="amount"/> units starting from <paramref name="owned"/>.</summary>
        public static double BulkCost(double baseCost, double growth, int owned, int amount)
        {
            if (amount <= 0)
            {
                return 0d;
            }

            // Geometric series: base * g^n * (g^k - 1) / (g - 1)
            return NextCost(baseCost, growth, owned) * (Math.Pow(growth, amount) - 1d) / (growth - 1d);
        }

        /// <summary>Largest number of units affordable with <paramref name="budget"/>. Never negative.</summary>
        public static int MaxAffordable(double baseCost, double growth, int owned, double budget)
        {
            double next = NextCost(baseCost, growth, owned);
            if (budget < next || next <= 0d)
            {
                return 0;
            }

            double estimate = Math.Log(budget * (growth - 1d) / next + 1d) / Math.Log(growth);
            int amount = (int)Math.Min(Math.Floor(estimate), int.MaxValue - 1);

            // Correct for floating-point drift at the boundaries.
            while (amount > 0 && BulkCost(baseCost, growth, owned, amount) > budget)
            {
                amount--;
            }

            while (BulkCost(baseCost, growth, owned, amount + 1) <= budget)
            {
                amount++;
            }

            return amount;
        }
    }
}
