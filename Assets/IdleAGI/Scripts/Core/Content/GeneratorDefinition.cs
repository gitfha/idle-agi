using System;
using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Content
{
    /// <summary>Which building track a generator belongs to (GDD: Generators and upgrades).</summary>
    public enum GeneratorTrack
    {
        Hardware = 0,
        Researcher = 1,
    }

    /// <summary>Immutable description of a buildable generator. Runtime counts live in GameState.</summary>
    public sealed class GeneratorDefinition
    {
        public GeneratorDefinition(
            string id,
            string displayName,
            string flavor,
            GeneratorTrack track,
            int era,
            Currency costCurrency,
            double baseCost,
            Currency produces,
            double baseOutputPerSecond)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Generator id must not be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName;
            Flavor = flavor;
            Track = track;
            Era = era;
            CostCurrency = costCurrency;
            BaseCost = baseCost;
            Produces = produces;
            BaseOutputPerSecond = baseOutputPerSecond;
        }

        /// <summary>Stable id used in saves and (later) localization keys. Never rename once shipped.</summary>
        public string Id { get; }

        public string DisplayName { get; }

        public string Flavor { get; }

        public GeneratorTrack Track { get; }

        /// <summary>Era in which this generator becomes available.</summary>
        public int Era { get; }

        public Currency CostCurrency { get; }

        public double BaseCost { get; }

        public Currency Produces { get; }

        public double BaseOutputPerSecond { get; }
    }
}
