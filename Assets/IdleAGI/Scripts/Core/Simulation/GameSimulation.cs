using System;
using System.Collections.Generic;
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
        private int _highestEra;
        private Modifiers _modifiers;
        private int _modifiersVersion = -1;
        private readonly HashSet<Feature> _unlockedFeatures = new HashSet<Feature>();
        private readonly int[] _saturated;

        public GameSimulation(ContentCatalog content, BalanceConfig balance, GameState state = null)
        {
            Content = content ?? throw new ArgumentNullException(nameof(content));
            Balance = balance ?? throw new ArgumentNullException(nameof(balance));
            State = state ?? new GameState { Funding = balance.StartingFunding };
            _tapLimiter = new TapLimiter(balance.MaxTapsPerSecond);
            _highestEra = CurrentEra;

            // Benchmarks already saturated in a loaded save do not announce themselves again.
            _saturated = new int[Content.Domains.Count];
            for (int i = 0; i < _saturated.Length; i++)
            {
                _saturated[i] = GetDomainProgress(Content.Domains[i]).Saturated;
            }

            // Features already open in a loaded save do not announce themselves again.
            foreach (FeatureDefinition feature in Content.Features)
            {
                if (IsConditionMet(feature))
                {
                    _unlockedFeatures.Add(feature.Feature);
                }
            }
        }

        /// <summary>Raised after any successful purchase, whoever made it (player now, the model later).</summary>
        public event Action<GeneratorDefinition, int> Purchased;

        /// <summary>Raised once per era entered during this session, in order, even if several are crossed at once.</summary>
        public event Action<int> EraReached;

        /// <summary>Raised once when a feature of the unlock schedule opens during this session.</summary>
        public event Action<FeatureDefinition> FeatureUnlocked;

        /// <summary>Raised once per benchmark that reaches 100% during this session, in ladder order.</summary>
        public event Action<DomainDefinition, BenchmarkDefinition> BenchmarkSaturated;

        /// <summary>Raised after an upgrade is bought.</summary>
        public event Action<UpgradeDefinition> UpgradePurchased;

        public ContentCatalog Content { get; }

        public BalanceConfig Balance { get; }

        public GameState State { get; }

        public double ComputePerSecond => ProductionPerSecond(Currency.Compute);

        /// <summary>Researchers' output times the Research boost from domains (coding assistant, ...).</summary>
        public double ResearchPerSecond => ProductionPerSecond(Currency.Research) * ResearchMultiplier;

        /// <summary>Investor income plus product revenue.</summary>
        public double FundingPerSecond => InvestorFundingPerSecond + ProductFundingPerSecond;

        /// <summary>Investor income: base * growth^Intelligence (Design v2, section 3).</summary>
        public double InvestorFundingPerSecond => Balance.InvestorBasePerSecond * Math.Pow(Balance.InvestorGrowthPerIntelligence, Intelligence);

        /// <summary>Product revenue: investor income times the sum of product domains' bonuses.</summary>
        public double ProductFundingPerSecond => InvestorFundingPerSecond * DomainBonus(DomainEffectKind.FundingBoost);

        /// <summary>1 + the sum of Research-boosting domains' bonuses.</summary>
        public double ResearchMultiplier => 1d + DomainBonus(DomainEffectKind.ResearchBoost);

        public DomainProgress GetDomainProgress(DomainDefinition domain)
        {
            double threshold = Content.Eras[domain.OpenEra].IntelligenceThreshold;
            return DomainProgress.Create(domain, Intelligence, threshold, CurrentEra >= domain.OpenEra);
        }

        /// <summary>Base tap value times tap multipliers, plus any share of Compute/s (Data Pipeline).</summary>
        public double ComputePerTap
        {
            get
            {
                Modifiers mods = Modifiers;
                return Balance.BaseComputePerTap * mods.TapMultiplier + mods.TapShareOfComputePerSecond * ComputePerSecond;
            }
        }

        /// <summary>The combined effect of all purchased upgrades. Cached until the upgrade set changes.</summary>
        public Modifiers Modifiers
        {
            get
            {
                if (_modifiers == null || _modifiersVersion != State.UpgradesVersion)
                {
                    _modifiers = new Modifiers(EffectsOf(PurchasedUpgradeDefinitions()));
                    _modifiersVersion = State.UpgradesVersion;
                }

                return _modifiers;
            }
        }

        /// <summary>Intelligence = k * log10(total FLOP). Breakthrough multipliers arrive in Milestone 2.</summary>
        public double Intelligence => Balance.IntelligenceScale * Math.Log10(1d + State.LifetimeCompute);

        /// <summary>
        /// Inverse of <see cref="Intelligence"/>: the lifetime compute at which a given Intelligence is reached.
        /// Each extra point needs 10^(1/k) times more total compute (about 2.5x at k = 2.5): the scaling law.
        /// </summary>
        public double LifetimeComputeForIntelligence(double intelligence)
        {
            return Math.Max(0d, Math.Pow(10d, intelligence / Balance.IntelligenceScale) - 1d);
        }

        public int CurrentEra
        {
            get
            {
                double intelligence = Intelligence;
                int era = 0;
                for (int i = 0; i < Content.Eras.Count; i++)
                {
                    if (intelligence >= Content.Eras[i].IntelligenceThreshold)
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
            Earn(Currency.Funding, FundingPerSecond * deltaSeconds);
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

            State.TotalTaps++;
            Earn(Currency.Compute, ComputePerTap);
            return true;
        }

        /// <summary>Credits income for time spent away, using the offline falloff rules.</summary>
        public OfflineReport ApplyOfflineProgress(double awaySeconds)
        {
            double effective = OfflineProgress.EffectiveSeconds(awaySeconds, Balance);
            double compute = ComputePerSecond * effective;
            double research = ResearchPerSecond * effective;
            double funding = FundingPerSecond * effective;
            Earn(Currency.Compute, compute);
            Earn(Currency.Research, research);
            Earn(Currency.Funding, funding);
            return new OfflineReport(Math.Max(0d, awaySeconds), effective, compute, research, funding);
        }

        /// <summary>
        /// Adds currency from outside the normal loop: paper drops, rewards and debug tools.
        /// Compute granted this way counts toward Intelligence like any other compute.
        /// </summary>
        public void Grant(Currency currency, double amount)
        {
            Earn(currency, amount);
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
            Purchased?.Invoke(generator, amount);
            CheckFeatureUnlocks();
            return true;
        }

        public double GetOutputPerSecond(GeneratorDefinition generator)
        {
            return OutputPerSecond(generator, Modifiers);
        }

        /// <summary>Features not in the schedule are open from the start.</summary>
        public bool IsFeatureUnlocked(Feature feature)
        {
            return _unlockedFeatures.Contains(feature) || IndexOf(feature) < 0;
        }

        /// <summary>
        /// Hidden, teased or unlocked. Only the first locked feature of the schedule is teased, so the
        /// player always sees what comes next, and nothing further.
        /// </summary>
        public FeatureState GetFeatureState(Feature feature)
        {
            if (IsFeatureUnlocked(feature))
            {
                return FeatureState.Unlocked;
            }

            FeatureDefinition next = NextLockedFeature();
            return next != null && next.Feature == feature ? FeatureState.Teased : FeatureState.Hidden;
        }

        /// <summary>The first feature of the schedule that is still locked, or null when all are open.</summary>
        public FeatureDefinition NextLockedFeature()
        {
            foreach (FeatureDefinition feature in Content.Features)
            {
                if (!_unlockedFeatures.Contains(feature.Feature))
                {
                    return feature;
                }
            }

            return null;
        }

        public FeatureDefinition GetFeatureDefinition(Feature feature)
        {
            int index = IndexOf(feature);
            return index < 0 ? null : Content.Features[index];
        }

        /// <summary>Whether the upgrade's unlock threshold has been met (it may already be bought).</summary>
        public bool IsUpgradeUnlocked(UpgradeDefinition upgrade)
        {
            UnlockCondition unlock = upgrade.Unlock;
            switch (unlock.Kind)
            {
                case UnlockKind.Always:
                    return true;
                case UnlockKind.OwnedAtLeast:
                    return State.GetOwned(unlock.GeneratorId) >= unlock.Amount;
                case UnlockKind.EraAtLeast:
                    return CurrentEra >= unlock.Amount;
                default:
                    return false;
            }
        }

        /// <summary>Unlocked and not yet bought: the upgrade should be shown in the shop.</summary>
        public bool IsUpgradeAvailable(UpgradeDefinition upgrade)
        {
            return !State.HasUpgrade(upgrade.Id) && IsUpgradeUnlocked(upgrade);
        }

        public bool CanBuyUpgrade(UpgradeDefinition upgrade)
        {
            return IsUpgradeAvailable(upgrade) && GetBalance(upgrade.CostCurrency) >= upgrade.Cost;
        }

        public bool TryBuyUpgrade(UpgradeDefinition upgrade)
        {
            if (!CanBuyUpgrade(upgrade))
            {
                return false;
            }

            Spend(upgrade.CostCurrency, upgrade.Cost);
            State.AddUpgrade(upgrade.Id);
            UpgradePurchased?.Invoke(upgrade);
            return true;
        }

        /// <summary>
        /// The Compute/s the player would have if <paramref name="upgrade"/> were bought now.
        /// Used for tooltips ("+X/s") and by the balance bot.
        /// </summary>
        public double ComputePerSecondWith(UpgradeDefinition upgrade)
        {
            var effects = new List<UpgradeEffect>(EffectsOf(PurchasedUpgradeDefinitions()));
            if (!State.HasUpgrade(upgrade.Id))
            {
                effects.AddRange(upgrade.Effects);
            }

            var mods = new Modifiers(effects);
            double total = 0d;
            foreach (GeneratorDefinition generator in Content.Generators)
            {
                if (generator.Produces == Currency.Compute)
                {
                    total += OutputPerSecond(generator, mods);
                }
            }

            return total;
        }

        public double GetBalance(Currency currency)
        {
            switch (currency)
            {
                case Currency.Compute:
                    return State.Compute;
                case Currency.Research:
                    return State.Research;
                case Currency.Funding:
                    return State.Funding;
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

        private double DomainBonus(DomainEffectKind kind)
        {
            double total = 0d;
            foreach (DomainDefinition domain in Content.Domains)
            {
                if (domain.Effect == kind)
                {
                    total += GetDomainProgress(domain).EffectBonus;
                }
            }

            return total;
        }

        private void CheckBenchmarks()
        {
            for (int i = 0; i < _saturated.Length; i++)
            {
                DomainDefinition domain = Content.Domains[i];
                int saturated = GetDomainProgress(domain).Saturated;
                while (_saturated[i] < saturated)
                {
                    BenchmarkDefinition benchmark = domain.Benchmarks[_saturated[i]];
                    _saturated[i]++;
                    BenchmarkSaturated?.Invoke(domain, benchmark);
                }
            }
        }

        private int IndexOf(Feature feature)
        {
            for (int i = 0; i < Content.Features.Count; i++)
            {
                if (Content.Features[i].Feature == feature)
                {
                    return i;
                }
            }

            return -1;
        }

        private bool IsConditionMet(FeatureDefinition feature)
        {
            switch (feature.Kind)
            {
                case FeatureUnlockKind.TotalTaps:
                    return State.TotalTaps >= feature.Amount;
                case FeatureUnlockKind.Intelligence:
                    return Intelligence >= feature.Amount;
                case FeatureUnlockKind.Era:
                    return CurrentEra >= feature.Amount;
                case FeatureUnlockKind.HardwareOwned:
                    return HardwareOwned() >= feature.Amount;
                default:
                    return false;
            }
        }

        private int HardwareOwned()
        {
            int total = 0;
            foreach (GeneratorDefinition generator in Content.Generators)
            {
                if (generator.Track == GeneratorTrack.Hardware)
                {
                    total += GetOwned(generator);
                }
            }

            return total;
        }

        // Opens features in schedule order, raising one event each.
        private void CheckFeatureUnlocks()
        {
            if (_unlockedFeatures.Count == Content.Features.Count)
            {
                return;
            }

            foreach (FeatureDefinition feature in Content.Features)
            {
                if (!_unlockedFeatures.Contains(feature.Feature) && IsConditionMet(feature))
                {
                    _unlockedFeatures.Add(feature.Feature);
                    FeatureUnlocked?.Invoke(feature);
                }
            }
        }

        private double OutputPerSecond(GeneratorDefinition generator, Modifiers mods)
        {
            return generator.BaseOutputPerSecond * GetOwned(generator) * mods.ForGenerator(generator);
        }

        private IEnumerable<UpgradeDefinition> PurchasedUpgradeDefinitions()
        {
            foreach (string id in State.PurchasedUpgrades)
            {
                if (Content.TryGetUpgrade(id, out UpgradeDefinition upgrade))
                {
                    yield return upgrade;
                }
            }
        }

        private static IEnumerable<UpgradeEffect> EffectsOf(IEnumerable<UpgradeDefinition> upgrades)
        {
            foreach (UpgradeDefinition upgrade in upgrades)
            {
                foreach (UpgradeEffect effect in upgrade.Effects)
                {
                    yield return effect;
                }
            }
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
                    CheckEraProgress();
                    CheckFeatureUnlocks();
                    CheckBenchmarks();
                    break;
                case Currency.Research:
                    State.Research += amount;
                    break;
                case Currency.Funding:
                    State.Funding += amount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }

        private void CheckEraProgress()
        {
            int era = CurrentEra;
            while (_highestEra < era)
            {
                _highestEra++;
                EraReached?.Invoke(_highestEra);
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
                case Currency.Funding:
                    State.Funding = Math.Max(0d, State.Funding - amount);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(currency), currency, null);
            }
        }
    }
}
