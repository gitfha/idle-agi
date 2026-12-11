using System;
using System.Collections.Generic;

namespace IdleAGI.Core.Content
{
    /// <summary>What a domain's skill does for the lab (Design v2, section 4).</summary>
    public enum DomainEffectKind
    {
        /// <summary>A product: adds a share of investor income as revenue.</summary>
        FundingBoost = 0,

        /// <summary>Internal use: multiplies Research.</summary>
        ResearchBoost = 1,
    }

    /// <summary>One rung of a domain's benchmark ladder.</summary>
    public sealed class BenchmarkDefinition
    {
        public BenchmarkDefinition(string displayName, double capabilityToSaturate)
        {
            DisplayName = displayName;
            CapabilityToSaturate = capabilityToSaturate;
        }

        public string DisplayName { get; }

        /// <summary>Domain capability at which this benchmark reaches 100%. Ladders are ascending.</summary>
        public double CapabilityToSaturate { get; }
    }

    /// <summary>
    /// A skill area of the model (coding, writing, ...). Its capability grows with Intelligence
    /// from the era it opens in, at its own aptitude: that difference makes the model jagged.
    /// </summary>
    public sealed class DomainDefinition
    {
        public DomainDefinition(
            string id,
            string displayName,
            string shortName,
            int openEra,
            double aptitude,
            DomainEffectKind effect,
            double effectPerLevel,
            string effectName,
            params BenchmarkDefinition[] benchmarks)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Domain id must not be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName;
            ShortName = shortName;
            OpenEra = openEra;
            Aptitude = aptitude;
            Effect = effect;
            EffectPerLevel = effectPerLevel;
            EffectName = effectName;
            Benchmarks = Array.AsReadOnly(benchmarks ?? Array.Empty<BenchmarkDefinition>());
        }

        /// <summary>Stable id (RL progress will be saved under it). Never rename once shipped.</summary>
        public string Id { get; }

        public string DisplayName { get; }

        /// <summary>Label on the radar chart.</summary>
        public string ShortName { get; }

        public int OpenEra { get; }

        /// <summary>Capability gained per point of Intelligence above the era threshold.</summary>
        public double Aptitude { get; }

        public DomainEffectKind Effect { get; }

        /// <summary>Effect strength per ladder level (one saturated benchmark = one level), e.g. 0.2 = +20%.</summary>
        public double EffectPerLevel { get; }

        /// <summary>What the effect is called in the UI, e.g. "Chat product".</summary>
        public string EffectName { get; }

        public IReadOnlyList<BenchmarkDefinition> Benchmarks { get; }
    }
}
