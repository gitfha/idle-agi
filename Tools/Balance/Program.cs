using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Balance
{
    internal static class Program
    {
        // Buy one calculator and hire one student. Then save for the unlocked
        // machine with the best payback. Attempt at most one purchase per second.
        private static void Main()
        {
            foreach (int taps in new[] { 1, 2, 4 })
            {
                Simulate(taps);
            }
        }

        private static void Simulate(int taps)
        {
            var sim = new GameSimulation(PrototypeContent.Create(), BalanceConfig.CreateDefault());
            var calculator = sim.Content.GetGenerator("hw.pocket_calculator");
            var student = sim.Content.GetGenerator("rs.grad_student");
            Console.WriteLine($"Starter pace: {taps} taps/s until Perceptron, then passive with automatic purchases");
            int era = 0;
            const int limit = 30 * 86400;
            while (sim.State.PlaySeconds < limit)
            {
                if (!sim.State.HasPerceptron)
                {
                    for (int i = 0; i < taps; i++) sim.TryTap();
                }

                if (sim.GetOwned(calculator) == 0) sim.TryBuy(calculator, 1);
                else if (sim.GetOwned(student) == 0) sim.TryBuy(student, 1);
                else
                {
                    if (sim.TryResearchPerceptron())
                    {
                        Console.WriteLine($"  Perceptron: {sim.State.PlaySeconds}s");
                    }
                    GeneratorDefinition best = calculator;
                    double shortest = double.PositiveInfinity;
                    foreach (var item in sim.Content.Generators)
                    {
                        if (item.Produces != Currency.Compute || !sim.IsUnlocked(item)) continue;
                        double payback = sim.GetCost(item, 1) / item.BaseOutputPerSecond;
                        if (payback < shortest)
                        {
                            best = item;
                            shortest = payback;
                        }
                    }
                    sim.TryBuy(best, 1);
                }

                sim.Tick(1);
                if (sim.CurrentEra > era)
                {
                    era = sim.CurrentEra;
                    Console.WriteLine($"  Era {era}: {TimeSpan.FromSeconds(sim.State.PlaySeconds)}");
                    if (era == 2) return;
                }
            }
            Console.WriteLine("  Era 2 not reached within 30 days.");
        }
    }
}
