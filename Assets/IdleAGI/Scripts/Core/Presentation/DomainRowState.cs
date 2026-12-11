using System;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>What one domain row and radar axis on the Benchmarks tab show.</summary>
    public readonly struct DomainRowState
    {
        private DomainRowState(bool isOpen, string title, string radarLabel, string benchmark, double score, string effect, double radarValue, int rungs, string rival)
        {
            IsOpen = isOpen;
            Title = title;
            RadarLabel = radarLabel;
            Benchmark = benchmark;
            Score = score;
            Effect = effect;
            RadarValue = radarValue;
            Rungs = rungs;
            Rival = rival;
        }

        public bool IsOpen { get; }

        public string Title { get; }

        public string RadarLabel { get; }

        /// <summary>"Object Recognition 42%", or the opening hint while locked.</summary>
        public string Benchmark { get; }

        /// <summary>Score on the current benchmark (0..1), as in the <see cref="Benchmark"/> text.</summary>
        public double Score { get; }

        /// <summary>"Image product: +67% Funding"; empty while locked.</summary>
        public string Effect { get; }

        /// <summary>Progress through the whole ladder, 0..1: the radar radius and the row's segmented bar.</summary>
        public double RadarValue { get; }

        /// <summary>Benchmarks in the ladder: segments of the row bar and rings of the radar.</summary>
        public int Rungs { get; }

        /// <summary>"Rival: 61% on Essay Writing" while a catch-up rival targets this domain; otherwise empty.</summary>
        public string Rival { get; }

        public static DomainRowState Create(GameSimulation sim, DomainDefinition domain)
        {
            DomainProgress progress = sim.GetDomainProgress(domain);
            if (!progress.IsOpen)
            {
                string hint = "Opens in " + sim.Content.Eras[domain.OpenEra].DisplayName;
                return new DomainRowState(false, FeatureTeaser.Label, FeatureTeaser.Label, hint, 0d, string.Empty, 0d, domain.Benchmarks.Count, string.Empty);
            }

            string benchmark = progress.IsComplete
                ? "All benchmarks saturated"
                : progress.CurrentBenchmark.DisplayName + " " + Percent(progress.CurrentScore);

            return new DomainRowState(
                true,
                domain.DisplayName,
                domain.ShortName,
                benchmark,
                progress.CurrentScore,
                DescribeEffect(domain, progress.EffectBonus),
                progress.LadderShare,
                domain.Benchmarks.Count,
                RivalLine(sim, domain));
        }

        private static string RivalLine(GameSimulation sim, DomainDefinition domain)
        {
            var rival = sim.CurrentRival;
            return rival != null && rival.CatchUp && rival.DomainId == domain.Id ? StoryText.RivalRow(sim, rival) : string.Empty;
        }

        public static string DescribeEffect(DomainDefinition domain, double bonus)
        {
            string target = domain.Effect == DomainEffectKind.FundingBoost ? "Funding" : "Research";
            return domain.EffectName + ": +" + Percent(bonus) + " " + target;
        }

        // Truncated, like every other number in the game: 99.9% shows as 99%, never 100%.
        private static string Percent(double share)
        {
            return Math.Floor(share * 100d).ToString("0", CultureInfo.InvariantCulture) + "%";
        }
    }
}
