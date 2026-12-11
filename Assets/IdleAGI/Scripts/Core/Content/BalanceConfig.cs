namespace IdleAGI.Core.Content
{
    /// <summary>
    /// Global tuning knobs. Kept in one place so balancing never means hunting through gameplay code.
    /// Defaults follow the GDD where it gives numbers; everything marked "tune" is a placeholder.
    /// </summary>
    public sealed class BalanceConfig
    {
        /// <summary>Each extra unit costs this much more than the last (GDD: 15%).</summary>
        public double CostGrowth { get; set; } = 1.15;

        /// <summary>k in Intelligence = k * log10(total FLOP). Provisional (see docs/balance/REPORT.md).</summary>
        public double IntelligenceScale { get; set; } = 3.5;

        /// <summary>Compute earned per tap before upgrades. Tune.</summary>
        public double BaseComputePerTap { get; set; } = 1.0;

        /// <summary>Funding a new lab starts with (Design v2: Funding). Tune.</summary>
        public double StartingFunding { get; set; } = 15;

        /// <summary>Investor income at Intelligence 0, in $/s. Tune.</summary>
        public double InvestorBasePerSecond { get; set; } = 1;

        /// <summary>
        /// Investor income grows by this factor per point of Intelligence: $/s = base * growth^Intelligence.
        /// Investors pay for progress, so smarter models attract exponentially more money. Tune.
        /// </summary>
        public double InvestorGrowthPerIntelligence { get; set; } = 1.4;

        /// <summary>Shortest wait between two paper drops, in seconds. Tune.</summary>
        public double PaperMinIntervalSeconds { get; set; } = 90;

        /// <summary>Longest wait between two paper drops, in seconds. Tune.</summary>
        public double PaperMaxIntervalSeconds { get; set; } = 240;

        /// <summary>GDD: a paper can be tapped for 8 s before it is gone.</summary>
        public double PaperWindowSeconds { get; set; } = 8;

        /// <summary>Share of hardware output that goes into RL once Training is open (Design v2, section 4).</summary>
        public double RlShareOfCompute { get; set; } = 0.2;

        /// <summary>
        /// Capability points RL adds per 10x more total RL compute (above <see cref="RlReferenceFlop"/>),
        /// split between domains by focus. Tune.
        /// </summary>
        public double RlCapabilityPerDecade { get; set; } = 2;

        /// <summary>RL compute below this barely counts, so the first minutes of RL are not a burst. Tune.</summary>
        public double RlReferenceFlop { get; set; } = 1e6;

        /// <summary>Focus weight a domain starts with (all equal: an even split).</summary>
        public int RlDefaultFocus { get; set; } = 1;

        /// <summary>Highest focus weight per domain.</summary>
        public int RlMaxFocus { get; set; } = 5;

        /// <summary>
        /// Share of the gap to the practice limit a perfect minigame run closes at full freshness. Tune.
        /// </summary>
        public double MinigameGapShare { get; set; } = 0.15;

        /// <summary>Practice limit with no Intelligence-based skill yet, so minigames matter as soon as a domain opens.</summary>
        public double PracticeLimitBase { get; set; } = 2;

        /// <summary>The practice limit grows by this share of the domain's Intelligence-based skill.</summary>
        public double PracticeLimitShare { get; set; } = 0.5;

        /// <summary>Freshness is multiplied by this after each run ("reward hacking").</summary>
        public double MinigameFreshnessDecay { get; set; } = 0.6;

        /// <summary>Seconds for freshness to recover from 0 to full.</summary>
        public double MinigameRecoverySeconds { get; set; } = 300;

        /// <summary>Rounds per minigame run.</summary>
        public int MinigameRounds { get; set; } = 5;

        /// <summary>Seconds to answer one round before it counts as wrong.</summary>
        public double MinigameSecondsPerRound { get; set; } = 6;

        /// <summary>GDD: tap rate capped at 20/s.</summary>
        public int MaxTapsPerSecond { get; set; } = 20;

        /// <summary>GDD: 100% offline income for the first 2 h...</summary>
        public double OfflineFullRateSeconds { get; set; } = 2 * 3600;

        /// <summary>...then 50%...</summary>
        public double OfflineReducedRate { get; set; } = 0.5;

        /// <summary>...capped at 8 h (extended later by Legacy perks).</summary>
        public double OfflineCapSeconds { get; set; } = 8 * 3600;

        /// <summary>Absences shorter than this do not show a "While you were away" summary.</summary>
        public double OfflineReportMinimumSeconds { get; set; } = 60;

        /// <summary>GDD: local autosave every 30 s.</summary>
        public double AutosaveIntervalSeconds { get; set; } = 30;

        public static BalanceConfig CreateDefault()
        {
            return new BalanceConfig();
        }
    }
}
