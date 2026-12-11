using System;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>Texts for paper drops and the running-buff chips.</summary>
    public static class PaperText
    {
        /// <summary>The toast after collecting a paper, e.g. "Scaling Insight! Compute ×3 for 30s".</summary>
        public static string Describe(PaperResult result, bool scientific)
        {
            PaperOutcomeDefinition outcome = result.Outcome;
            switch (outcome.Kind)
            {
                case PaperOutcomeKind.Buff:
                    return outcome.Title + "! " + Effect(outcome.Buff) + " for " + Seconds(outcome.Buff.DurationSeconds);
                case PaperOutcomeKind.FundingLump:
                    return outcome.Title + "! +" + CurrencyFormatter.Format(Currency.Funding, result.Amount, scientific);
                case PaperOutcomeKind.ResearchLump:
                    return outcome.Title + "! +" + CurrencyFormatter.Format(Currency.Research, result.Amount, scientific);
                case PaperOutcomeKind.ComputeLump:
                    return outcome.Title + "! +" + CurrencyFormatter.Format(Currency.Compute, result.Amount, scientific);
                default:
                    return outcome.Title + "!";
            }
        }

        /// <summary>A running buff, e.g. "Compute ×3 · 24s".</summary>
        public static string Chip(ActiveBuff buff)
        {
            return Effect(buff.Definition) + " · " + Seconds(Math.Ceiling(buff.RemainingSeconds));
        }

        public static string Effect(BuffDefinition buff)
        {
            return TargetName(buff.Target) + " ×" + buff.Multiplier.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private static string TargetName(BuffTarget target)
        {
            switch (target)
            {
                case BuffTarget.ComputeOutput:
                    return "Compute";
                case BuffTarget.Taps:
                    return "Taps";
                case BuffTarget.Funding:
                    return "Funding";
                default:
                    return "Research";
            }
        }

        private static string Seconds(double seconds)
        {
            return seconds.ToString("0", CultureInfo.InvariantCulture) + "s";
        }
    }
}
