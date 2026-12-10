using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.BalanceSim
{
    /// <summary>
    /// A greedy buyer: picks the hardware with the lowest "time to afford + time to pay back",
    /// buys it as soon as it can, repeats. Close to how a sensible player plays an idle game.
    /// Researchers are skipped: Research has nothing to buy until breakthroughs exist (step 2.3).
    /// </summary>
    public static class Bot
    {
        public static int BuyGreedy(GameSimulation sim, double tapIncomePerSecond)
        {
            int bought = 0;
            while (bought < 10_000)
            {
                GeneratorDefinition best = null;
                double bestScore = double.MaxValue;
                double income = sim.ComputePerSecond + tapIncomePerSecond;

                foreach (GeneratorDefinition generator in sim.Content.Generators)
                {
                    if (generator.Track != GeneratorTrack.Hardware || !sim.IsUnlocked(generator))
                    {
                        continue;
                    }

                    double cost = sim.GetCost(generator, 1);
                    double wait = cost > sim.State.Compute ? (cost - sim.State.Compute) / System.Math.Max(income, 1e-9) : 0d;
                    double score = cost / generator.BaseOutputPerSecond + wait;
                    if (score < bestScore)
                    {
                        bestScore = score;
                        best = generator;
                    }
                }

                if (best == null || !sim.TryBuy(best, 1))
                {
                    return bought;
                }

                bought++;
            }

            return bought;
        }
    }
}
