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
