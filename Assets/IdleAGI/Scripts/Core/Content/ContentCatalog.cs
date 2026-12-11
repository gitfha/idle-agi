using System;
using System.Collections.Generic;
using System.Linq;
using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Content
{
    /// <summary>All static game content for a run, validated once on construction.</summary>
    public sealed class ContentCatalog
    {
        private readonly Dictionary<string, GeneratorDefinition> _generatorsById;
        private readonly Dictionary<string, UpgradeDefinition> _upgradesById;

        public ContentCatalog(IEnumerable<GeneratorDefinition> generators, IEnumerable<EraDefinition> eras)
            : this(generators, eras, Array.Empty<UpgradeDefinition>())
        {
        }

        public ContentCatalog(IEnumerable<GeneratorDefinition> generators, IEnumerable<EraDefinition> eras, IEnumerable<UpgradeDefinition> upgrades)
            : this(generators, eras, upgrades, Array.Empty<FeatureDefinition>())
        {
        }

        /// <param name="features">
        /// The unlock schedule, in the order features open. Features not listed are open from the start.
        /// </param>
        /// <param name="domains">Benchmark domains; none if null.</param>
        /// <param name="paperOutcomes">The paper-drop table; none if null.</param>
        /// <param name="story">Story beats, in the order they are checked; none if null.</param>
        /// <param name="rivalNames">Names rivals are announced with; a generic one if null or empty.</param>
        public ContentCatalog(
            IEnumerable<GeneratorDefinition> generators,
            IEnumerable<EraDefinition> eras,
            IEnumerable<UpgradeDefinition> upgrades,
            IEnumerable<FeatureDefinition> features,
            IEnumerable<DomainDefinition> domains = null,
            IEnumerable<PaperOutcomeDefinition> paperOutcomes = null,
            IEnumerable<StoryEventDefinition> story = null,
            IEnumerable<string> rivalNames = null)
        {
            Generators = generators.ToList().AsReadOnly();
            Eras = eras.OrderBy(e => e.Index).ToList().AsReadOnly();
            _generatorsById = new Dictionary<string, GeneratorDefinition>(StringComparer.Ordinal);

            foreach (GeneratorDefinition generator in Generators)
            {
                if (_generatorsById.ContainsKey(generator.Id))
                {
                    throw new ArgumentException("Duplicate generator id: " + generator.Id);
                }

                if (generator.BaseCost <= 0d || generator.BaseOutputPerSecond <= 0d)
                {
                    throw new ArgumentException("Generator " + generator.Id + " needs a positive cost and output.");
                }

                _generatorsById.Add(generator.Id, generator);
            }

            if (Eras.Count == 0 || Eras[0].IntelligenceThreshold > 0d)
            {
                throw new ArgumentException("The first era must exist and start at Intelligence 0.");
            }

            for (int i = 0; i < Eras.Count; i++)
            {
                if (Eras[i].Index != i)
                {
                    throw new ArgumentException("Era indices must be contiguous from 0.");
                }

                if (i > 0 && Eras[i].IntelligenceThreshold <= Eras[i - 1].IntelligenceThreshold)
                {
                    throw new ArgumentException("Era thresholds must strictly increase.");
                }
            }

            foreach (GeneratorDefinition generator in Generators)
            {
                if (generator.Era < 0 || generator.Era >= Eras.Count)
                {
                    throw new ArgumentException("Generator " + generator.Id + " references unknown era " + generator.Era);
                }
            }

            Upgrades = upgrades.ToList().AsReadOnly();
            _upgradesById = new Dictionary<string, UpgradeDefinition>(StringComparer.Ordinal);
            foreach (UpgradeDefinition upgrade in Upgrades)
            {
                ValidateUpgrade(upgrade);
                if (upgrade.Requires != null && !_upgradesById.ContainsKey(upgrade.Requires))
                {
                    throw new ArgumentException("Upgrade " + upgrade.Id + " requires " + upgrade.Requires + ", which must come earlier in the catalog.");
                }

                if (upgrade.IsBreakthrough && (upgrade.CostCurrency != Currency.Research || upgrade.Breakthrough.Era < 0 || upgrade.Breakthrough.Era >= Eras.Count))
                {
                    throw new ArgumentException("Breakthrough " + upgrade.Id + " must cost Research and belong to a known era.");
                }

                _upgradesById.Add(upgrade.Id, upgrade);
            }

            Features = features.ToList().AsReadOnly();
            var seen = new HashSet<Feature>();
            foreach (FeatureDefinition feature in Features)
            {
                if (!seen.Add(feature.Feature))
                {
                    throw new ArgumentException("Feature listed twice: " + feature.Feature);
                }

                if (feature.Kind == FeatureUnlockKind.Era && (feature.Amount < 0 || feature.Amount >= Eras.Count))
                {
                    throw new ArgumentException("Feature " + feature.Feature + " unlocks at unknown era " + feature.Amount);
                }
            }

            ValidateDomains(domains);

            PaperOutcomes = (paperOutcomes ?? Array.Empty<PaperOutcomeDefinition>()).ToList().AsReadOnly();
            foreach (PaperOutcomeDefinition outcome in PaperOutcomes)
            {
                if (outcome.Weight <= 0d || (outcome.Kind == PaperOutcomeKind.Buff && outcome.Buff == null))
                {
                    throw new ArgumentException("Paper outcome " + outcome.Id + " needs a positive weight (and a buff for buff outcomes).");
                }

                if (outcome.Kind == PaperOutcomeKind.Buff && (outcome.Buff.Multiplier <= 0d || outcome.Buff.DurationSeconds <= 0d))
                {
                    throw new ArgumentException("Paper outcome " + outcome.Id + " has a bad buff.");
                }
            }

            ValidateStory(story);
            RivalNames = (rivalNames ?? Array.Empty<string>()).Where(n => !string.IsNullOrEmpty(n)).ToList().AsReadOnly();
            if (RivalNames.Count == 0)
            {
                RivalNames = new[] { "A rival lab" };
            }
        }

        /// <summary>Generic names rival events use ("A big tech giant"): never real companies.</summary>
        public IReadOnlyList<string> RivalNames { get; }

        /// <summary>Story beats, in the order they are checked.</summary>
        public IReadOnlyList<StoryEventDefinition> Story { get; private set; }

        public bool TryGetStory(string id, out StoryEventDefinition story)
        {
            foreach (StoryEventDefinition candidate in Story)
            {
                if (candidate.Id == id)
                {
                    story = candidate;
                    return true;
                }
            }

            story = null;
            return false;
        }

        public bool TryGetDomain(string id, out DomainDefinition domain)
        {
            foreach (DomainDefinition candidate in Domains)
            {
                if (candidate.Id == id)
                {
                    domain = candidate;
                    return true;
                }
            }

            domain = null;
            return false;
        }

        private void ValidateStory(IEnumerable<StoryEventDefinition> story)
        {
            Story = (story ?? Array.Empty<StoryEventDefinition>()).ToList().AsReadOnly();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (StoryEventDefinition beat in Story)
            {
                if (!ids.Add(beat.Id))
                {
                    throw new ArgumentException("Duplicate story id: " + beat.Id);
                }

                if (beat.Trigger == StoryTriggerKind.Era && (beat.Amount < 0 || beat.Amount >= Eras.Count))
                {
                    throw new ArgumentException("Story " + beat.Id + " triggers at unknown era " + beat.Amount);
                }

                if (beat.Trigger == StoryTriggerKind.DomainLevel && !TryGetDomain(beat.DomainId, out _))
                {
                    throw new ArgumentException("Story " + beat.Id + " references unknown domain " + beat.DomainId);
                }

                foreach (StoryChoice choice in beat.Choices)
                {
                    foreach (StoryEffect effect in choice.Effects)
                    {
                        if (effect.Kind == StoryEffectKind.Buff && (effect.Buff.Multiplier <= 0d || effect.Buff.DurationSeconds <= 0d))
                        {
                            throw new ArgumentException("Story " + beat.Id + " has a bad buff.");
                        }
                    }
                }
            }
        }

        /// <summary>The unlock schedule, in opening order.</summary>
        public IReadOnlyList<FeatureDefinition> Features { get; }

        /// <summary>The weighted paper-drop table.</summary>
        public IReadOnlyList<PaperOutcomeDefinition> PaperOutcomes { get; }

        /// <summary>Benchmark domains, in radar order.</summary>
        public IReadOnlyList<DomainDefinition> Domains { get; private set; }

        private void ValidateDomains(IEnumerable<DomainDefinition> domains)
        {
            Domains = (domains ?? Array.Empty<DomainDefinition>()).ToList().AsReadOnly();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (DomainDefinition domain in Domains)
            {
                if (!ids.Add(domain.Id) || _generatorsById.ContainsKey(domain.Id) || _upgradesById.ContainsKey(domain.Id))
                {
                    throw new ArgumentException("Duplicate id: " + domain.Id);
                }

                if (domain.OpenEra < 0 || domain.OpenEra >= Eras.Count)
                {
                    throw new ArgumentException("Domain " + domain.Id + " opens in unknown era " + domain.OpenEra);
                }

                if (domain.Aptitude <= 0d || domain.EffectPerLevel < 0d || domain.Benchmarks.Count == 0)
                {
                    throw new ArgumentException("Domain " + domain.Id + " needs a positive aptitude and at least one benchmark.");
                }

                double previous = 0d;
                foreach (BenchmarkDefinition benchmark in domain.Benchmarks)
                {
                    if (benchmark.CapabilityToSaturate <= previous)
                    {
                        throw new ArgumentException("Domain " + domain.Id + " needs an ascending benchmark ladder.");
                    }

                    previous = benchmark.CapabilityToSaturate;
                }
            }
        }

        public IReadOnlyList<UpgradeDefinition> Upgrades { get; }

        public bool TryGetUpgrade(string id, out UpgradeDefinition upgrade)
        {
            return _upgradesById.TryGetValue(id, out upgrade);
        }

        public UpgradeDefinition GetUpgrade(string id)
        {
            if (!_upgradesById.TryGetValue(id, out UpgradeDefinition upgrade))
            {
                throw new KeyNotFoundException("Unknown upgrade id: " + id);
            }

            return upgrade;
        }

        private void ValidateUpgrade(UpgradeDefinition upgrade)
        {
            if (_upgradesById.ContainsKey(upgrade.Id) || _generatorsById.ContainsKey(upgrade.Id))
            {
                throw new ArgumentException("Duplicate id: " + upgrade.Id);
            }

            if (upgrade.Cost <= 0d || upgrade.Effects.Count == 0)
            {
                throw new ArgumentException("Upgrade " + upgrade.Id + " needs a positive cost and at least one effect.");
            }

            foreach (UpgradeEffect effect in upgrade.Effects)
            {
                if (effect.Kind == UpgradeEffectKind.GeneratorMultiplier && !_generatorsById.ContainsKey(effect.GeneratorId ?? string.Empty))
                {
                    throw new ArgumentException("Upgrade " + upgrade.Id + " targets unknown generator " + effect.GeneratorId);
                }

                if (effect.Value <= 0d)
                {
                    throw new ArgumentException("Upgrade " + upgrade.Id + " has a non-positive effect value.");
                }
            }

            UnlockCondition unlock = upgrade.Unlock;
            if (unlock.Kind == UnlockKind.OwnedAtLeast && !_generatorsById.ContainsKey(unlock.GeneratorId ?? string.Empty))
            {
                throw new ArgumentException("Upgrade " + upgrade.Id + " unlocks from unknown generator " + unlock.GeneratorId);
            }

            if (unlock.Kind == UnlockKind.EraAtLeast && (unlock.Amount < 0 || unlock.Amount >= Eras.Count))
            {
                throw new ArgumentException("Upgrade " + upgrade.Id + " unlocks at unknown era " + unlock.Amount);
            }
        }

        public IReadOnlyList<GeneratorDefinition> Generators { get; }

        public IReadOnlyList<EraDefinition> Eras { get; }

        public bool TryGetGenerator(string id, out GeneratorDefinition generator)
        {
            return _generatorsById.TryGetValue(id, out generator);
        }

        public GeneratorDefinition GetGenerator(string id)
        {
            if (!_generatorsById.TryGetValue(id, out GeneratorDefinition generator))
            {
                throw new KeyNotFoundException("Unknown generator id: " + id);
            }

            return generator;
        }
    }
}
