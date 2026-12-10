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
    }
}
