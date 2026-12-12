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
    public sealed partial class GameSimulation
    {
        private readonly TapLimiter _tapLimiter;
        private int _highestEra;
        private Modifiers _modifiers;
        private int _modifiersVersion = -1;
        private readonly HashSet<Feature> _unlockedFeatures = new HashSet<Feature>();
        private readonly int[] _saturated;
        private readonly IRandomSource _random;
        private double _nextPaperIn;

        public GameSimulation(ContentCatalog content, BalanceConfig balance, GameState state = null, IRandomSource random = null)
        {
            _random = random ?? new SystemRandomSource();
            Content = content ?? throw new ArgumentNullException(nameof(content));
            Balance = balance ?? throw new ArgumentNullException(nameof(balance));
            State = state ?? new GameState { Funding = balance.StartingFunding };
            _tapLimiter = new TapLimiter(balance.MaxTapsPerSecond);
            _highestEra = CurrentEra;
            _nextPaperIn = NextPaperInterval();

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

            InitStory();
        }

        /// <summary>Raised after any successful purchase, whoever made it (player now, the model later).</summary>
        public event Action<GeneratorDefinition, int> Purchased;

        /// <summary>Raised once per era entered during this session, in order, even if several are crossed at once.</summary>
        public event Action<int> EraReached;

        /// <summary>Raised once when a feature of the unlock schedule opens during this session.</summary>
        public event Action<FeatureDefinition> FeatureUnlocked;

        /// <summary>Raised once per benchmark that reaches 100% during this session, in ladder order.</summary>
        public event Action<DomainDefinition, BenchmarkDefinition> BenchmarkSaturated;

        /// <summary>A paper appeared and can be tapped (<see cref="CurrentPaper"/>).</summary>
        public event Action PaperSpawned;

        /// <summary>The current paper was not tapped in time.</summary>
        public event Action PaperExpired;

        /// <summary>A paper was tapped; carries what it gave.</summary>
        public event Action<PaperResult> PaperCollected;

        /// <summary>Raised after an upgrade is bought.</summary>
        public event Action<UpgradeDefinition> UpgradePurchased;

        public ContentCatalog Content { get; }

        public BalanceConfig Balance { get; }

        public GameState State { get; }

        /// <summary>Hardware output, including timed buffs.</summary>
        public double ComputePerSecond => ProductionPerSecond(Currency.Compute) * Buffs.Multiplier(BuffTarget.ComputeOutput);

        /// <summary>Timed buffs currently running (not saved).</summary>
        public Buffs Buffs { get; } = new Buffs();

        /// <summary>The paper waiting to be tapped, or null.</summary>
        public PaperDrop CurrentPaper { get; private set; }

        /// <summary>Researchers' output times the Research boost from domains (coding assistant, ...).</summary>
        public double ResearchPerSecond => ProductionPerSecond(Currency.Research) * ResearchMultiplier * Buffs.Multiplier(BuffTarget.Research);

        /// <summary>Investor income plus product revenue, including timed buffs (e.g. AI Winter) and a running rival event.</summary>
        public double FundingPerSecond => FundingWithoutRival * RivalFundingMultiplier;

        private double FundingWithoutRival => (InvestorFundingPerSecond + ProductFundingPerSecond) * Buffs.Multiplier(BuffTarget.Funding);

        /// <summary>Investor income: base * growth^Intelligence (Design v2, section 3).</summary>
        public double InvestorFundingPerSecond => Balance.InvestorBasePerSecond * Math.Pow(Balance.InvestorGrowthPerIntelligence, Intelligence);

        /// <summary>Product revenue: investor income times the sum of product domains' bonuses.</summary>
        public double ProductFundingPerSecond => InvestorFundingPerSecond * DomainBonus(DomainEffectKind.FundingBoost);

        /// <summary>1 + the sum of Research-boosting domains' bonuses.</summary>
        public double ResearchMultiplier => 1d + DomainBonus(DomainEffectKind.ResearchBoost);

        public DomainProgress GetDomainProgress(DomainDefinition domain)
        {
            double threshold = Content.Eras[domain.OpenEra].IntelligenceThreshold;
            double trained = State.GetRlCapability(domain.Id) + State.GetPractice(domain.Id);
            return DomainProgress.Create(domain, Intelligence, threshold, CurrentEra >= domain.OpenEra, trained);
        }

        /// <summary>Base tap value times tap multipliers, plus any share of Compute/s (Data Pipeline).</summary>
        public double ComputePerTap
        {
            get
            {
                Modifiers mods = Modifiers;
                return Balance.BaseComputePerTap * mods.TapMultiplier * Buffs.Multiplier(BuffTarget.Taps)
                    + mods.TapShareOfComputePerSecond * ComputePerSecond;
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

        /// <summary>Intelligence = k * log10(total FLOP) * breakthrough multipliers (GDD).</summary>
        public double Intelligence => Balance.IntelligenceScale * Math.Log10(1d + State.LifetimeCompute) * Modifiers.IntelligenceMultiplier;

        /// <summary>
        /// Inverse of <see cref="Intelligence"/>: the lifetime compute at which a given Intelligence is reached.
        /// Each extra point needs 10^(1/k) times more total compute (about 2.5x at k = 2.5): the scaling law.
        /// </summary>
        public double LifetimeComputeForIntelligence(double intelligence)
        {
            return Math.Max(0d, Math.Pow(10d, intelligence / (Balance.IntelligenceScale * Modifiers.IntelligenceMultiplier)) - 1d);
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

            EarnHardwareCompute(ComputePerSecond * deltaSeconds);
            Earn(Currency.Research, ResearchPerSecond * deltaSeconds);
            Earn(Currency.Funding, FundingPerSecond * deltaSeconds);
            RecoverFreshness(deltaSeconds);
            State.PlaySeconds += deltaSeconds;
            _tapLimiter.Advance(deltaSeconds);
            Buffs.Advance(deltaSeconds);
            AdvancePapers(deltaSeconds);
            AdvanceRival(deltaSeconds, true);
        }

        /// <summary>Makes a paper appear now, whatever the timer or unlocks say (debug tools, tutorials).</summary>
        public void SpawnPaperNow()
        {
            if (CurrentPaper != null || Content.PaperOutcomes.Count == 0)
            {
                return;
            }

            CurrentPaper = new PaperDrop(Balance.PaperWindowSeconds);
            PaperSpawned?.Invoke();
        }

        /// <summary>RL runs once the Training tab is open and at least one domain is open to train.</summary>
        public bool IsRlActive => IsFeatureUnlocked(Feature.TrainingTab) && AnyDomainOpen();

        /// <summary>Share of hardware output going to RL right now (0 before Training opens).</summary>
        public double RlShare => IsRlActive ? Balance.RlShareOfCompute : 0d;

        public double RlComputePerSecond => ComputePerSecond * RlShare;

        /// <summary>Hardware output that reaches the Compute bank (the rest goes to RL).</summary>
        public double BankedComputePerSecond => ComputePerSecond - RlComputePerSecond;

        public int GetFocusWeight(DomainDefinition domain)
        {
            return State.GetRlFocus(domain.Id, Balance.RlDefaultFocus);
        }

        public void SetFocusWeight(DomainDefinition domain, int weight)
        {
            State.SetRlFocus(domain.Id, Math.Max(0, Math.Min(Balance.RlMaxFocus, weight)));
        }

        /// <summary>This domain's share of RL among the open domains (0..1). All weights 0 means an even split.</summary>
        public double GetFocusShare(DomainDefinition domain)
        {
            if (!IsDomainOpen(domain))
            {
                return 0d;
            }

            int total = 0;
            int open = 0;
            foreach (DomainDefinition other in Content.Domains)
            {
                if (IsDomainOpen(other))
                {
                    total += GetFocusWeight(other);
                    open++;
                }
            }

            return total > 0 ? GetFocusWeight(domain) / (double)total : 1d / open;
        }

        private bool AnyDomainOpen()
        {
            foreach (DomainDefinition domain in Content.Domains)
            {
                if (IsDomainOpen(domain))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsDomainOpen(DomainDefinition domain)
        {
            return CurrentEra >= domain.OpenEra;
        }

        /// <summary>Minigame reward multiplier for this domain (1 = fresh, lower right after playing it).</summary>
        public double GetFreshness(DomainDefinition domain)
        {
            return State.GetFreshness(domain.Id);
        }

        /// <summary>
        /// The most skill minigames can add to a domain right now: a base plus a share of the skill that
        /// Intelligence gives it, so practice keeps a domain ahead of the curve but never runs away.
        /// </summary>
        public double GetPracticeLimit(DomainDefinition domain)
        {
            if (!IsDomainOpen(domain))
            {
                return 0d;
            }

            double threshold = Content.Eras[domain.OpenEra].IntelligenceThreshold;
            return Balance.PracticeLimitBase + Balance.PracticeLimitShare * Math.Max(0d, Intelligence - threshold) * domain.Aptitude;
        }

        /// <summary>
        /// Applies a finished minigame: it closes (gap share x score x freshness) of the gap to the practice
        /// limit, then freshness drops ("reward hacking": the model learns to game a test it sees too often).
        /// </summary>
        public MinigameReward ApplyMinigameResult(DomainDefinition domain, double score)
        {
            score = Math.Max(0d, Math.Min(1d, score));
            double freshness = GetFreshness(domain);
            double practice = State.GetPractice(domain.Id);
            double limit = GetPracticeLimit(domain);
            double gained = Balance.MinigameGapShare * score * freshness * Math.Max(0d, limit - practice);
            State.SetPractice(domain.Id, practice + gained);
            State.SetFreshness(domain.Id, freshness * Balance.MinigameFreshnessDecay);
            CheckSkills();
            return new MinigameReward(score, freshness, gained, practice + gained, limit);
        }

        /// <summary>Taps the current paper. Returns false if there is none.</summary>
        public bool TryCollectPaper()
        {
            if (CurrentPaper == null)
            {
                return false;
            }

            CurrentPaper = null;
            PaperOutcomeDefinition outcome = RollPaperOutcome();
            if (outcome == null)
            {
                return false;
            }

            double amount = PaperOutcomeValue(outcome);
            switch (outcome.Kind)
            {
                case PaperOutcomeKind.Buff:
                    Buffs.Add(outcome.Buff);
                    break;
                case PaperOutcomeKind.FundingLump:
                    Earn(Currency.Funding, amount);
                    break;
                case PaperOutcomeKind.ResearchLump:
                    Earn(Currency.Research, amount);
                    break;
                case PaperOutcomeKind.ComputeLump:
                    Earn(Currency.Compute, amount);
                    break;
            }

            PaperCollected?.Invoke(new PaperResult(outcome, amount));
            return true;
        }

        /// <summary>
        /// What an outcome would give right now (0 for buffs, which always count as available).
        /// Outcomes worth nothing (e.g. Research with no researchers) are left out of the roll.
        /// </summary>
        public double PaperOutcomeValue(PaperOutcomeDefinition outcome)
        {
            switch (outcome.Kind)
            {
                case PaperOutcomeKind.FundingLump:
                    return FundingPerSecond * outcome.Seconds;
                case PaperOutcomeKind.ResearchLump:
                    return ResearchPerSecond * outcome.Seconds;
                case PaperOutcomeKind.ComputeLump:
                    return Math.Min(State.Compute * outcome.BankShare, ComputePerSecond * outcome.Seconds);
                default:
                    return 0d;
            }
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
            // Buffs and papers last seconds: they ran out while the player was away.
            Buffs.Clear();
            CurrentPaper = null;
            double effective = OfflineProgress.EffectiveSeconds(awaySeconds, Balance);
            double before = State.LifetimeCompute;
            double gross = ComputePerSecond * effective;
            double training = gross * RlShare;
            double research = ResearchPerSecond * effective;
            // Rival events are news while you play: they neither count down nor lower income offline.
            double funding = FundingWithoutRival * effective;
            EarnHardwareCompute(gross);
            RecoverFreshness(Math.Max(0d, awaySeconds));
            AdvanceRival(Math.Max(0d, awaySeconds), false);
            Earn(Currency.Research, research);
            Earn(Currency.Funding, funding);
            return new OfflineReport(Math.Max(0d, awaySeconds), effective, gross - training, research, funding,
                training, before, State.LifetimeCompute);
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
                    break;
                case UnlockKind.OwnedAtLeast:
                    if (State.GetOwned(unlock.GeneratorId) < unlock.Amount)
                    {
                        return false;
                    }

                    break;
                case UnlockKind.EraAtLeast:
                    if (CurrentEra < unlock.Amount)
                    {
                        return false;
                    }

                    break;
                default:
                    return false;
            }

            return upgrade.Requires == null || State.HasUpgrade(upgrade.Requires);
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

            // Breakthroughs can raise Intelligence (and so the era) and open the Archive.
            CheckEraProgress();
            CheckFeatureUnlocks();
            CheckSkills();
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

            return total * Buffs.Multiplier(BuffTarget.ComputeOutput);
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

        // Hardware output: RL takes its share, the rest is banked; all of it counts toward Intelligence.
        private void EarnHardwareCompute(double amount)
        {
            if (amount <= 0d)
            {
                return;
            }

            double rl = amount * RlShare;
            if (rl > 0d)
            {
                AddRlCompute(rl);
            }

            Earn(Currency.Compute, amount - rl);
        }

        // RL capability grows by a fixed amount per 10x more RL compute, split by focus between open domains.
        private void AddRlCompute(double flop)
        {
            double before = State.RlCompute;
            State.RlCompute += flop;
            State.LifetimeCompute += flop;
            double reference = Balance.RlReferenceFlop;
            double gained = Balance.RlCapabilityPerDecade
                * (Math.Log10(1d + State.RlCompute / reference) - Math.Log10(1d + before / reference));

            foreach (DomainDefinition domain in Content.Domains)
            {
                double share = GetFocusShare(domain);
                if (share > 0d)
                {
                    State.SetRlCapability(domain.Id, State.GetRlCapability(domain.Id) + gained * share);
                }
            }
        }

        private void RecoverFreshness(double seconds)
        {
            if (State.Freshness.Count == 0)
            {
                return;
            }

            double recovered = seconds / Balance.MinigameRecoverySeconds;
            foreach (DomainDefinition domain in Content.Domains)
            {
                double freshness = State.GetFreshness(domain.Id);
                if (freshness < 1d)
                {
                    State.SetFreshness(domain.Id, freshness + recovered);
                }
            }
        }

        private double NextPaperInterval()
        {
            double min = Balance.PaperMinIntervalSeconds;
            return (min + (Balance.PaperMaxIntervalSeconds - min) * _random.NextDouble()) / Modifiers.PaperFrequency;
        }

        private void AdvancePapers(double seconds)
        {
            if (CurrentPaper != null)
            {
                CurrentPaper.RemainingSeconds -= seconds;
                if (CurrentPaper.RemainingSeconds <= 0d)
                {
                    CurrentPaper = null;
                    PaperExpired?.Invoke();
                }

                return;
            }

            if (Content.PaperOutcomes.Count == 0 || !IsFeatureUnlocked(Feature.PaperDrops))
            {
                return;
            }

            _nextPaperIn -= seconds;
            if (_nextPaperIn <= 0d)
            {
                _nextPaperIn = NextPaperInterval();
                CurrentPaper = new PaperDrop(Balance.PaperWindowSeconds);
                PaperSpawned?.Invoke();
            }
        }

        private PaperOutcomeDefinition RollPaperOutcome()
        {
            double total = 0d;
            foreach (PaperOutcomeDefinition outcome in Content.PaperOutcomes)
            {
                if (IsRollable(outcome))
                {
                    total += outcome.Weight;
                }
            }

            double roll = _random.NextDouble() * total;
            PaperOutcomeDefinition last = null;
            foreach (PaperOutcomeDefinition outcome in Content.PaperOutcomes)
            {
                if (!IsRollable(outcome))
                {
                    continue;
                }

                last = outcome;
                roll -= outcome.Weight;
                if (roll < 0d)
                {
                    return outcome;
                }
            }

            return last;
        }

        private bool IsRollable(PaperOutcomeDefinition outcome)
        {
            return outcome.Kind == PaperOutcomeKind.Buff || PaperOutcomeValue(outcome) > 0d;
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

        // Everything that depends on domain skill: benchmarks, story beats, the rival's score.
        private void CheckSkills()
        {
            CheckBenchmarks();
            CheckStory();
            CheckRivalBeaten();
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
                case FeatureUnlockKind.BreakthroughsOwned:
                    return BreakthroughsOwned() >= feature.Amount;
                default:
                    return false;
            }
        }

        /// <summary>Breakthroughs bought so far.</summary>
        public int BreakthroughsOwned()
        {
            int total = 0;
            foreach (UpgradeDefinition upgrade in PurchasedUpgradeDefinitions())
            {
                if (upgrade.IsBreakthrough)
                {
                    total++;
                }
            }

            return total;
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
                    CheckSkills();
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
