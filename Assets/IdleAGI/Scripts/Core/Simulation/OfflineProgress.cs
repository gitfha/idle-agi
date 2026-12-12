using System;
using IdleAGI.Core.Content;

namespace IdleAGI.Core.Simulation
{
    /// <summary>What the player earned while the app was closed.</summary>
    public readonly struct OfflineReport
    {
        public OfflineReport(double awaySeconds, double effectiveSeconds, double computeGained, double researchGained, double fundingGained = 0d,
            double trainingCompute = 0d, double lifetimeBefore = 0d, double lifetimeAfter = 0d)
        {
            TrainingCompute = trainingCompute;
            LifetimeBefore = lifetimeBefore;
            LifetimeAfter = lifetimeAfter;
            FundingGained = fundingGained;
            AwaySeconds = awaySeconds;
            EffectiveSeconds = effectiveSeconds;
            ComputeGained = computeGained;
            ResearchGained = researchGained;
        }

        public double AwaySeconds { get; }

        /// <summary>Away time after the offline rate falloff and cap were applied.</summary>
        public double EffectiveSeconds { get; }

        public double ComputeGained { get; }

        public double ResearchGained { get; }

        public double FundingGained { get; }

        public double TrainingCompute { get; }
        public double LifetimeBefore { get; }
        public double LifetimeAfter { get; }

        public bool HasGains => TrainingCompute + ComputeGained + ResearchGained + FundingGained > 0d;
    }

    /// <summary>Offline earnings rules (GDD: Mobile-specific rules).</summary>
    public static class OfflineProgress
    {
        /// <summary>
        /// Converts real time away into "full-rate seconds": 100% for the first window,
        /// a reduced rate after that, and nothing beyond the cap.
        /// </summary>
        public static double EffectiveSeconds(double awaySeconds, BalanceConfig balance)
        {
            if (double.IsNaN(awaySeconds) || awaySeconds <= 0d)
            {
                return 0d;
            }

            double capped = Math.Min(awaySeconds, balance.OfflineCapSeconds);
            double fullRate = Math.Min(capped, balance.OfflineFullRateSeconds);
            double reduced = Math.Max(0d, capped - balance.OfflineFullRateSeconds);
            return fullRate + reduced * balance.OfflineReducedRate;
        }
    }
}
