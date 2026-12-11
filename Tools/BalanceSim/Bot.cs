using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;

namespace IdleAGI.BalanceSim
{
    /// <summary>
    /// A greedy buyer, close to how a sensible player plays an idle game:
    /// - Hardware (Funding) and hardware upgrades (Compute): picks the option with the lowest
    ///   "time to afford + time to pay back" (cost / Compute/s gained), buys it as soon as it can, repeats.
    ///   Waiting time is measured in the option's own currency.
    /// - Research: buys any Research upgrade it can afford straight away.
    /// - Researchers: hires one whenever it costs under <see cref="ResearcherBudgetShare"/> of the Funding
    ///   in hand, so Research keeps trickling in without starving hardware.
    /// </summary>
    public static class Bot
    {
        public const double ResearcherBudgetShare = 0.1;

        public static int BuyGreedy(GameSimulation sim, double tapIncomePerSecond)
        {
            if (!sim.IsFeatureUnlocked(Feature.UpgradesTab))
            {
                return 0;
            }

            int bought = 0;
            while (bought < 10_000)
            {
                if (UpgradeSections.IsOpen(sim, UpgradeSection.Research) &&
                    (TryBuyResearch(sim) || TryHireResearcher(sim)))
                {
                    bought++;
                    continue;
                }

                double computeIncome = sim.ComputePerSecond + tapIncomePerSecond;
                double bestScore = double.MaxValue;
                GeneratorDefinition bestGenerator = null;
                UpgradeDefinition bestUpgrade = null;

                foreach (GeneratorDefinition generator in sim.Content.Generators)
                {
                    if (generator.Track != GeneratorTrack.Hardware || !sim.IsUnlocked(generator))
                    {
                        continue;
                    }

                    double gain = generator.BaseOutputPerSecond * sim.Modifiers.ForGenerator(generator);
                    double score = Score(sim.GetCost(generator, 1), gain, sim.GetBalance(generator.CostCurrency), IncomeOf(sim, generator.CostCurrency, computeIncome));
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestGenerator = generator;
                        bestUpgrade = null;
                    }
                }

                foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
                {
                    if (upgrade.CostCurrency == Currency.Research || !sim.IsUpgradeAvailable(upgrade))
                    {
                        continue;
                    }

                    double gain = sim.ComputePerSecondWith(upgrade) - sim.ComputePerSecond;
                    double score = Score(upgrade.Cost, gain, sim.GetBalance(upgrade.CostCurrency), IncomeOf(sim, upgrade.CostCurrency, computeIncome));
                    if (score < bestScore)
                    {
                        bestScore = score;
                        bestUpgrade = upgrade;
                        bestGenerator = null;
                    }
                }

                bool ok = bestUpgrade != null
                    ? sim.TryBuyUpgrade(bestUpgrade)
                    : bestGenerator != null && sim.TryBuy(bestGenerator, 1);
                if (!ok)
                {
                    return bought;
                }

                bought++;
            }

            return bought;
        }

        private static double IncomeOf(GameSimulation sim, Currency currency, double computeIncome)
        {
            switch (currency)
            {
                case Currency.Compute:
                    return computeIncome;
                case Currency.Funding:
                    return sim.FundingPerSecond;
                default:
                    return sim.ResearchPerSecond;
            }
        }

        private static double Score(double cost, double gainPerSecond, double balance, double income)
        {
            if (gainPerSecond <= 0d)
            {
                return double.MaxValue;
            }

            double wait = cost > balance ? (cost - balance) / Math.Max(income, 1e-9) : 0d;
            return cost / gainPerSecond + wait;
        }

        private static bool TryBuyResearch(GameSimulation sim)
        {
            foreach (UpgradeDefinition upgrade in sim.Content.Upgrades)
            {
                if (upgrade.CostCurrency == Currency.Research && sim.TryBuyUpgrade(upgrade))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool TryHireResearcher(GameSimulation sim)
        {
            GeneratorDefinition cheapest = null;
            double cheapestCost = double.MaxValue;
            foreach (GeneratorDefinition generator in sim.Content.Generators)
            {
                if (generator.Track != GeneratorTrack.Researcher || !sim.IsUnlocked(generator))
                {
                    continue;
                }

                // Value per Funding unit: prefer the researcher with the best RP/s per cost.
                double cost = sim.GetCost(generator, 1) / (generator.BaseOutputPerSecond * sim.Modifiers.ForGenerator(generator));
                if (cost < cheapestCost)
                {
                    cheapestCost = cost;
                    cheapest = generator;
                }
            }

            return cheapest != null
                && sim.GetCost(cheapest, 1) <= sim.GetBalance(cheapest.CostCurrency) * ResearcherBudgetShare
                && sim.TryBuy(cheapest, 1);
        }
    }
}
