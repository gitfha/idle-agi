using System;
using System.Collections.Generic;
using IdleAGI.Core.Economy;

namespace IdleAGI.Core.Content
{
    public enum UpgradeEffectKind
    {
        /// <summary>Multiplies one generator's output.</summary>
        GeneratorMultiplier = 0,

        /// <summary>Multiplies every generator on a track (all hardware, all researchers).</summary>
        TrackMultiplier = 1,

        /// <summary>Multiplies the base compute per tap.</summary>
        TapMultiplier = 2,

        /// <summary>Each tap also earns this share of the current Compute/s (GDD: Data Pipeline).</summary>
        TapShareOfComputePerSecond = 3,

        /// <summary>Multiplies Intelligence itself (GDD: "Capability × breakthrough multipliers").</summary>
        IntelligenceMultiplier = 4,

        /// <summary>Papers drop this many times as often.</summary>
        PaperFrequency = 5,
    }

    /// <summary>Breakthrough cards say honestly whether something happened or is imagined (GDD).</summary>
    public enum BreakthroughTag
    {
        Real = 0,
        Speculative = 1,
    }

    /// <summary>The card shown on a breakthrough ("Eureka!") and kept in the Archive.</summary>
    public sealed class BreakthroughCard
    {
        public BreakthroughCard(int era, BreakthroughTag tag, string year, string text)
        {
            Era = era;
            Tag = tag;
            Year = year ?? string.Empty;
            Text = text ?? string.Empty;
        }

        /// <summary>The era whose tech tree it belongs to.</summary>
        public int Era { get; }

        public BreakthroughTag Tag { get; }

        /// <summary>"1958", "1970s"; empty for speculative ones.</summary>
        public string Year { get; }

        /// <summary>One or two plain sentences.</summary>
        public string Text { get; }
    }

    /// <summary>One effect of an upgrade. Immutable; created through the factory methods.</summary>
    public sealed class UpgradeEffect
    {
        private UpgradeEffect(UpgradeEffectKind kind, double value, string generatorId, GeneratorTrack track)
        {
            Kind = kind;
            Value = value;
            GeneratorId = generatorId;
            Track = track;
        }

        public UpgradeEffectKind Kind { get; }

        public double Value { get; }

        /// <summary>Only for <see cref="UpgradeEffectKind.GeneratorMultiplier"/>.</summary>
        public string GeneratorId { get; }

        /// <summary>Only for <see cref="UpgradeEffectKind.TrackMultiplier"/>.</summary>
        public GeneratorTrack Track { get; }

        public static UpgradeEffect Generator(string generatorId, double multiplier)
        {
            return new UpgradeEffect(UpgradeEffectKind.GeneratorMultiplier, multiplier, generatorId, default);
        }

        public static UpgradeEffect AllOf(GeneratorTrack track, double multiplier)
        {
            return new UpgradeEffect(UpgradeEffectKind.TrackMultiplier, multiplier, null, track);
        }

        public static UpgradeEffect Taps(double multiplier)
        {
            return new UpgradeEffect(UpgradeEffectKind.TapMultiplier, multiplier, null, default);
        }

        public static UpgradeEffect TapShare(double shareOfComputePerSecond)
        {
            return new UpgradeEffect(UpgradeEffectKind.TapShareOfComputePerSecond, shareOfComputePerSecond, null, default);
        }

        public static UpgradeEffect Intelligence(double multiplier)
        {
            return new UpgradeEffect(UpgradeEffectKind.IntelligenceMultiplier, multiplier, null, default);
        }

        public static UpgradeEffect PaperFrequency(double multiplier)
        {
            return new UpgradeEffect(UpgradeEffectKind.PaperFrequency, multiplier, null, default);
        }
    }

    public enum UnlockKind
    {
        Always = 0,
        OwnedAtLeast = 1,
        EraAtLeast = 2,
    }

    /// <summary>When an upgrade appears in the shop (Cookie Clicker style thresholds).</summary>
    public sealed class UnlockCondition
    {
        private UnlockCondition(UnlockKind kind, string generatorId, int amount)
        {
            Kind = kind;
            GeneratorId = generatorId;
            Amount = amount;
        }

        public UnlockKind Kind { get; }

        public string GeneratorId { get; }

        public int Amount { get; }

        public static UnlockCondition Always { get; } = new UnlockCondition(UnlockKind.Always, null, 0);

        public static UnlockCondition Owned(string generatorId, int amount)
        {
            return new UnlockCondition(UnlockKind.OwnedAtLeast, generatorId, amount);
        }

        public static UnlockCondition Era(int era)
        {
            return new UnlockCondition(UnlockKind.EraAtLeast, null, era);
        }
    }

    /// <summary>A one-time purchase that permanently boosts something (GDD: Upgrades).</summary>
    public sealed class UpgradeDefinition
    {
        public UpgradeDefinition(
            string id,
            string displayName,
            string concept,
            Currency costCurrency,
            double cost,
            UnlockCondition unlock,
            params UpgradeEffect[] effects)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Upgrade id must not be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName;
            Concept = concept;
            CostCurrency = costCurrency;
            Cost = cost;
            Unlock = unlock ?? UnlockCondition.Always;
            Effects = Array.AsReadOnly(effects ?? Array.Empty<UpgradeEffect>());
        }

        /// <summary>Stable id stored in saves. Never rename once shipped.</summary>
        public string Id { get; }

        public string DisplayName { get; }

        /// <summary>One sentence on the real technique behind the name (long-press explainer).</summary>
        public string Concept { get; }

        public Currency CostCurrency { get; }

        public double Cost { get; }

        public UnlockCondition Unlock { get; }

        public IReadOnlyList<UpgradeEffect> Effects { get; }

        /// <summary>Set for breakthroughs: the card shown when bought and kept in the Archive.</summary>
        public BreakthroughCard Breakthrough { get; private set; }

        public bool IsBreakthrough => Breakthrough != null;

        /// <summary>Another upgrade that must be bought first (a breakthrough's place in its era's tech tree), or null.</summary>
        public string Requires { get; private set; }

        /// <summary>
        /// A breakthrough: costs Research, appears in its era once <paramref name="requires"/> is bought,
        /// and shows <paramref name="card"/>.
        /// </summary>
        public static UpgradeDefinition CreateBreakthrough(string id, string displayName, BreakthroughCard card, double cost, string requires, params UpgradeEffect[] effects)
        {
            if (card == null)
            {
                throw new ArgumentNullException(nameof(card));
            }

            return new UpgradeDefinition(id, displayName, card.Text, Currency.Research, cost, UnlockCondition.Era(card.Era), effects)
            {
                Breakthrough = card,
                Requires = requires,
            };
        }
    }
}
