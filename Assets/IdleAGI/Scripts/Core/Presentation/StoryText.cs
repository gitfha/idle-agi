using System;
using System.Collections.Generic;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;

namespace IdleAGI.Core.Presentation
{
    /// <summary>Texts for story beats (inbox messages) and rival events.</summary>
    public static class StoryText
    {
        /// <summary>"+$1.2K", "−80 RP" or "Research ×1.5 for 5m".</summary>
        public static string Effect(GameSimulation sim, StoryEffect effect, bool scientific)
        {
            switch (effect.Kind)
            {
                case StoryEffectKind.Buff:
                    return PaperText.Effect(effect.Buff) + " for " + PaperText.Seconds(effect.Buff.DurationSeconds);
                case StoryEffectKind.FundingSeconds:
                    return Amount(Currency.Funding, sim.StoryEffectValue(effect), scientific);
                case StoryEffectKind.ResearchSeconds:
                    return Amount(Currency.Research, sim.StoryEffectValue(effect), scientific);
                default:
                    return Amount(Currency.Compute, sim.StoryEffectValue(effect), scientific);
            }
        }

        /// <summary>All of a choice's effects, e.g. "Taps ×3 for 60s, −$240". Empty if it has none.</summary>
        public static string Effects(GameSimulation sim, StoryChoice choice, bool scientific)
        {
            var parts = new List<string>(choice.Effects.Count);
            foreach (StoryEffect effect in choice.Effects)
            {
                parts.Add(Effect(sim, effect, scientific));
            }

            return string.Join(", ", parts);
        }

        /// <summary>The header inbox button: "INBOX" or "INBOX 2".</summary>
        public static string InboxLabel(int pending)
        {
            return pending > 0 ? "INBOX " + pending : "INBOX";
        }

        /// <summary>The toast when a message arrives: "New message from the board".</summary>
        public static string Arrived(StoryEventDefinition story)
        {
            return "New message: " + story.Speaker;
        }

        /// <summary>Title of a rival announcement: "A big tech giant released a new frontier model".</summary>
        public static string RivalTitle(RivalChallenge rival)
        {
            return rival.RivalName + " released a new frontier model";
        }

        /// <summary>What the rival event does, for the announcement.</summary>
        public static string RivalBody(GameSimulation sim, RivalChallenge rival)
        {
            string penalty = "Funding " + Penalty(rival.FundingMultiplier);
            if (!rival.CatchUp)
            {
                return "Customers are trying it out. " + penalty + " for " + PaperText.Seconds(rival.RemainingSeconds) + ".";
            }

            DomainDefinition domain = sim.RivalDomain;
            string name = domain != null ? domain.DisplayName : rival.DomainId;
            return "It scores " + TargetText(sim, rival) + ". Customers are switching: " + penalty + " until our "
                + name + " beats that (at most " + PaperText.Seconds(Math.Ceiling(rival.RemainingSeconds)) + "). "
                + "Send at least " + TrainingText.Percent(sim.Balance.RivalFocusShare) + " of active RL to " + name
                + " for " + sim.Balance.RivalFocusSpeed.ToString("0.#", CultureInfo.InvariantCulture)
                + "× faster recovery. Only beating the score earns a bonus.";
        }

        /// <summary>The counter-launch button: "Counter-launch ($12.4K)".</summary>
        public static string CounterLaunch(GameSimulation sim, bool scientific)
        {
            return "Counter-launch (" + CurrencyFormatter.Format(Currency.Funding, sim.CounterLaunchCost, scientific) + ")";
        }

        /// <summary>The chip while a rival event runs: "Rival · Essay Writing 61% · Funding −25%".</summary>
        public static string RivalChip(GameSimulation sim, RivalChallenge rival)
        {
            string penalty = "Funding " + Penalty(rival.FundingMultiplier);
            if (rival.CatchUp && sim.IsDefendingRival)
            {
                return "Defending " + sim.RivalDomain.DisplayName + " · " + penalty + " · "
                    + PaperText.Seconds(Math.Ceiling(rival.RemainingSeconds / sim.RivalRecoveryRate)) + " left";
            }

            return rival.CatchUp
                ? "Rival · beat " + TargetText(sim, rival) + " · " + penalty
                : "Rival launch · " + penalty + " · " + PaperText.Seconds(Math.Ceiling(rival.RemainingSeconds));
        }

        /// <summary>The line on the rival's domain row (Benchmarks tab): "Rival: Essay Writing 61%".</summary>
        public static string RivalRow(GameSimulation sim, RivalChallenge rival)
        {
            return "Rival: " + TargetText(sim, rival);
        }

        /// <summary>The toast when a rival event ends.</summary>
        public static string RivalEnded(GameSimulation sim, RivalChallenge rival, RivalOutcome outcome)
        {
            if (outcome == RivalOutcome.CounterLaunched)
            {
                return "Our counter-launch won the customers back.";
            }

            if (outcome == RivalOutcome.Beaten)
            {
                return "We beat the rival on " + sim.RivalTarget(rival).CurrentBenchmark.DisplayName + "! Funding ×"
                    + sim.Balance.RivalWinMultiplier.ToString("0.##", CultureInfo.InvariantCulture)
                    + " for " + PaperText.Seconds(sim.Balance.RivalWinSeconds);
            }

            return "The rival's launch hype has faded. Funding is back to normal.";
        }

        /// <summary>"Essay Writing 61%" (or "all benchmarks" for a rival at the top of the ladder).</summary>
        public static string TargetText(GameSimulation sim, RivalChallenge rival)
        {
            DomainProgress target = sim.RivalTarget(rival);
            if (target.IsComplete)
            {
                return "100% on " + target.CurrentBenchmark.DisplayName;
            }

            return Math.Floor(target.CurrentScore * 100d).ToString("0", CultureInfo.InvariantCulture) + "% on " + target.CurrentBenchmark.DisplayName;
        }

        private static string Penalty(double multiplier)
        {
            return "−" + Math.Round((1d - multiplier) * 100d).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        private static string Amount(Currency currency, double value, bool scientific)
        {
            string sign = value < 0d ? "−" : "+";
            return sign + CurrencyFormatter.Format(currency, Math.Abs(value), scientific);
        }
    }
}
