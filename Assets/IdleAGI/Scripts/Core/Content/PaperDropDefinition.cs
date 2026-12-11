using System;

namespace IdleAGI.Core.Content
{
    /// <summary>What a timed buff multiplies.</summary>
    public enum BuffTarget
    {
        ComputeOutput = 0,
        Taps = 1,
        Funding = 2,
        Research = 3,
    }

    /// <summary>A temporary multiplier (Design v2, section 6). Different buffs stack multiplicatively.</summary>
    public sealed class BuffDefinition
    {
        public BuffDefinition(string id, string displayName, BuffTarget target, double multiplier, double durationSeconds)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Buff id must not be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName;
            Target = target;
            Multiplier = multiplier;
            DurationSeconds = durationSeconds;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public BuffTarget Target { get; }

        /// <summary>Below 1 for debuffs (e.g. AI Winter).</summary>
        public double Multiplier { get; }

        public double DurationSeconds { get; }
    }

    public enum PaperOutcomeKind
    {
        /// <summary>Starts a timed buff.</summary>
        Buff = 0,

        /// <summary>Grants Funding worth <see cref="PaperOutcomeDefinition.Seconds"/> of current income.</summary>
        FundingLump = 1,

        /// <summary>Grants Research worth <see cref="PaperOutcomeDefinition.Seconds"/> of current output.</summary>
        ResearchLump = 2,

        /// <summary>
        /// Grants a share of banked Compute, capped at <see cref="PaperOutcomeDefinition.Seconds"/> of production
        /// (rewards saving up, like a lucky roll).
        /// </summary>
        ComputeLump = 3,
    }

    /// <summary>One entry of the paper-drop table (GDD: arXiv drops, renamed: no trademarks).</summary>
    public sealed class PaperOutcomeDefinition
    {
        public PaperOutcomeDefinition(string id, string title, PaperOutcomeKind kind, double weight, BuffDefinition buff = null, double seconds = 0d, double bankShare = 0d)
        {
            Id = id;
            Title = title;
            Kind = kind;
            Weight = weight;
            Buff = buff;
            Seconds = seconds;
            BankShare = bankShare;
        }

        public string Id { get; }

        /// <summary>Headline shown when collected, e.g. "Scaling Insight".</summary>
        public string Title { get; }

        public PaperOutcomeKind Kind { get; }

        /// <summary>Relative chance in the weighted table.</summary>
        public double Weight { get; }

        /// <summary>Only for <see cref="PaperOutcomeKind.Buff"/>.</summary>
        public BuffDefinition Buff { get; }

        public double Seconds { get; }

        public double BankShare { get; }
    }
}
