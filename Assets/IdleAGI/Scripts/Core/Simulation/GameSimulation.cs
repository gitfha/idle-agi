using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.State;

namespace IdleAGI.Core.Simulation
{
    /// <summary>
    /// The rules of the game. Owns no Unity code and no clock: callers pass time in,
    /// which makes every rule deterministic and testable, and lets a headless balance
    /// simulator run months of play in seconds.
    /// </summary>
    public sealed class GameSimulation
    {
        private readonly TapLimiter _tapLimiter;

        public GameSimulation(ContentCatalog content, BalanceConfig balance, GameState state = null)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            Balance = balance ?? throw new ArgumentNullException(nameof(balance));
            State = state ?? new GameState();
            _tapLimiter = new TapLimiter(balance.MaxTapsPerSecond);
        }

        public ContentCatalog Content { get; }

        public BalanceConfig Balance { get; }

        public GameState State { get; }

        public double ComputePerSecond => ProductionPerSecond(Currency.Compute);

        public double ResearchPerSecond => ProductionPerSecond(Currency.Research);

        public double ComputePerTap => Balance.BaseComputePerTap *
            (State.HasPerceptron ? Balance.PerceptronTapMultiplier : 1d);

        public bool CanResearchPerceptron => !State.HasPerceptron && State.Research >= Balance.PerceptronCost;

        public bool TryResearchPerceptron()
        {
            if (!CanResearchPerceptron)
            {
                return false;
            }

            Spend(Currency.Research, Balance.PerceptronCost);
            State.HasPerceptron = true;
            return true;
        }

        /// <summary>Capability = k * log10(total FLOP). Breakthrough multipliers arrive in Milestone 2.</summary>
        public double Capability => Balance.CapabilityScale * Math.Log10(1d + State.LifetimeCompute);

        public int CurrentEra
        {
            get
            {
                double capability = Capability;
                int era = 0;
                for (int i = 0; i < Content.Eras.Count; i++)
                {
                    if (capability >= Content.Eras[i].CapabilityThreshold)
                    {
                        era = i;
                    }
                }

                return era;
            }
        }

        /// <summary>Advances the simulation by <paramref name="deltaSeconds"/> of real time.</summary>
        public void Tick(double deltaSeconds)
        {
            if (double.IsNaN(deltaSeconds) || deltaSeconds <= 0d)
            {
                return;
            }

            Earn(Currency.Compute, ComputePerSecond * deltaSeconds);
            Earn(Currency.Research, ResearchPerSecond * deltaSeconds);
            State.PlaySeconds += deltaSeconds;
            _tapLimiter.Advance(deltaSeconds);
        }

        /// <summary>Taps the model. Returns false if the tap was dropped by the rate limit.</summary>
        public bool TryTap()
        {
            if (!_tapLimiter.TryConsume())
            {
                return false;
            }

            Earn(Currency.Compute, ComputePerTap);
            State.TotalTaps++;
            return true;
        }

        /// <summary>Credits income for time spent away, using the offline falloff rules.</summary>
        public OfflineReport ApplyOfflineProgress(double awaySeconds)
        {
            double effective = OfflineProgress.EffectiveSeconds(awaySeconds, Balance);
            double compute = ComputePerSecond * effective;
            double research = ResearchPerSecond * effective;
            Earn(Currency.Compute, compute);
            Earn(Currency.Research, research);
            return new OfflineReport(Math.Max(0d, awaySeconds), effective, compute, research);
        }

        public bool IsUnlocked(GeneratorDefinition generator)
        {
            return generator.Era <= CurrentEra;
        }

        public int GetOwned(GeneratorDefinition generator)
        {
            return State.GetOwned(generator.Id);
        }

        public double GetCost(GeneratorDefinition generator, int amount)
        {
            return CostCurve.BulkCost(generator.BaseCost, Balance.CostGrowth, GetOwned(generator), amount);
        }

        public int GetMaxAffordable(GeneratorDefinition generator)
        {
            return CostCurve.MaxAffordable(generator.BaseCost, Balance.CostGrowth, GetOwned(generator), GetBalance(generator.CostCurrency));
        }

        /// <summary>
        /// How many units a buy button should offer for the given mode.
        /// Max mode shows at least 1 so the button can display the next price.
        /// </summary>
        public int ResolveBuyAmount(GeneratorDefinition generator, BuyMode mode)
        {
            switch (mode)
            {
                case BuyMode.One:
                    return 1;
                case BuyMode.Ten:
                    return 10;
                case BuyMode.Max:
                    return Math.Max(1, GetMaxAffordable(generator));
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
            }
        }

        public bool CanBuy(GeneratorDefinition generator, int amount)
        {
            return amount > 0
                && IsUnlocked(generator)
                && GetBalance(generator.CostCurrency) >= GetCost(generator, amount);
        }

        public bool TryBuy(GeneratorDefinition generator, int amount)
        {
            if (!CanBuy(generator, amount))
            {
                return false;
            }

            Spend(generator.CostCurrency, GetCost(generator, amount));
            State.SetOwned(generator.Id, GetOwned(generator) + amount);
            return true;
        }

        public double GetOutputPerSecond(GeneratorDefinition generator)
        {
            return generator.BaseOutputPerSecond * GetOwned(generator);
        }

        public double GetBalance(Currency currency)
        {
            switch (currency)
            {
                case Currency.Compute:
                    return State.Compute;
                case Currency.Research:
                    return State.Research;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }

        private double ProductionPerSecond(Currency currency)
        {
            double total = 0d;
            foreach (GeneratorDefinition generator in Content.Generators)
            {
                if (generator.Produces == currency)
                {
                    total += GetOutputPerSecond(generator);
                }
            }

            return total;
        }

        private void Earn(Currency currency, double amount)
        {
            if (amount <= 0d)
            {
                return;
            }

            switch (currency)
            {
                case Currency.Compute:
                    State.Compute += amount;
                    State.LifetimeCompute += amount;
                    break;
                case Currency.Research:
                    State.Research += amount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }

        private void Spend(Currency currency, double amount)
        {
            switch (currency)
            {
                case Currency.Compute:
                    State.Compute = Math.Max(0d, State.Compute - amount);
                    break;
                case Currency.Research:
                    State.Research = Math.Max(0d, State.Research - amount);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }
    }
}
