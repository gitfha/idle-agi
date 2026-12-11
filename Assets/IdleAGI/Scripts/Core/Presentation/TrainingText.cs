using System;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>What one domain row on the Training tab shows.</summary>
    public readonly struct TrainingRowState
    {
        private TrainingRowState(bool isOpen, string title, string share, string rlBonus, bool canDecrease, bool canIncrease, string benefit = "")
        {
            Benefit = benefit;
            IsOpen = isOpen;
            Title = title;
            Share = share;
            RlBonus = rlBonus;
            CanDecrease = canDecrease;
            CanIncrease = canIncrease;
        }

        public string Benefit { get; }

        public bool IsOpen { get; }

        public string Title { get; }

        /// <summary>"40% of RL"; empty while locked.</summary>
        public string Share { get; }

        /// <summary>"+3.2 skill from RL", plus practice when there is some, or the opening hint while locked.</summary>
        public string RlBonus { get; }

        public bool CanDecrease { get; }

        public bool CanIncrease { get; }

        public static TrainingRowState Create(GameSimulation sim, DomainDefinition domain)
        {
            if (!sim.IsDomainOpen(domain))
            {
                return new TrainingRowState(false, FeatureTeaser.Label, string.Empty, "Opens in " + sim.Content.Eras[domain.OpenEra].DisplayName, false, false);
            }

            int weight = sim.GetFocusWeight(domain);
            var progress = sim.GetDomainProgress(domain);
            string benefit = DomainRowState.DescribeEffect(domain, progress.EffectBonus)
                + "\n" + (progress.IsComplete ? "Ladder complete" : "Target: " + progress.CurrentBenchmark.DisplayName);
            if (sim.CurrentRival != null && sim.CurrentRival.CatchUp && sim.RivalDomain == domain)
            {
                benefit += "\n" + StoryText.RivalRow(sim, sim.CurrentRival)
                    + "\n" + (sim.IsDefendingRival
                        ? "Defending · " + PaperText.Seconds(System.Math.Ceiling(sim.CurrentRival.RemainingSeconds / sim.RivalRecoveryRate)) + " left"
                        : "Defend with at least " + TrainingText.Percent(sim.Balance.RivalFocusShare) + " of RL");
            }
            return new TrainingRowState(
                true,
                domain.DisplayName,
                TrainingText.Percent(sim.GetFocusShare(domain)) + " of RL",
                Bonus(sim, domain),
                weight > 0,
                weight < sim.Balance.RlMaxFocus, benefit);
        }

        private static string Bonus(GameSimulation sim, DomainDefinition domain)
        {
            string text = "+" + TrainingText.Skill(sim.State.GetRlCapability(domain.Id)) + " skill from RL";
            double practice = sim.State.GetPractice(domain.Id);
            return practice > 0d ? text + " · +" + TrainingText.Skill(practice) + " from practice" : text;
        }
    }

    /// <summary>Texts of the Training tab and its minigames.</summary>
    public static class TrainingText
    {
        public const string Explainer =
            "RL trains the model on tasks in each domain. Focus decides where the RL compute goes. Gains slow down: every 10x more compute adds the same.";

        /// <summary>"RL uses 20% of hardware output (2.5 kFLOP/s)".</summary>
        public static string ShareLine(GameSimulation sim)
        {
            return "RL uses " + Percent(sim.Balance.RlShareOfCompute) + " of hardware output ("
                + NumberFormatter.FormatFlop(sim.RlComputePerSecond) + "/s)";
        }

        /// <summary>"Reward ×1.0: fresh" or "Reward ×0.6: fresh again in 2m 10s".</summary>
        public static string Freshness(GameSimulation sim, DomainDefinition domain)
        {
            double freshness = sim.GetFreshness(domain);
            string reward = "Reward ×" + freshness.ToString("0.0", CultureInfo.InvariantCulture);
            if (freshness >= 0.999d)
            {
                return reward + ": fresh";
            }

            double seconds = (1d - freshness) * sim.Balance.MinigameRecoverySeconds;
            return reward + ": fresh again in " + NumberFormatter.FormatDuration(Math.Ceiling(seconds));
        }

        /// <summary>"Practice 1.2 / 6.0 (the limit rises with Intelligence)".</summary>
        public static string Practice(GameSimulation sim, DomainDefinition domain)
        {
            return "Practice " + Skill(sim.State.GetPractice(domain.Id)) + " / " + Skill(sim.GetPracticeLimit(domain))
                + " (the limit rises with Intelligence)";
        }

        /// <summary>"4/5 correct · +1.3 Writing skill", plus a reward-hacking note when the reward was cut.</summary>
        public static string Result(int correct, int rounds, MinigameReward reward, DomainDefinition domain)
        {
            string text = correct + "/" + rounds + " correct · +" + Skill(reward.Capability) + " " + domain.DisplayName + " skill"
                + "\nPractice " + Skill(reward.Practice) + " / " + Skill(reward.Limit);
            if (reward.Freshness < 0.999d)
            {
                text += "\nReward ×" + reward.Freshness.ToString("0.0", CultureInfo.InvariantCulture)
                    + ": the model learned to game this test. Let it rest a few minutes.";
            }

            return text;
        }

        public static string Round(int index, int rounds)
        {
            return "Round " + Math.Min(index + 1, rounds) + "/" + rounds;
        }

        /// <summary>Skill points, truncated: two decimals below 1 (small gains stay visible), one above.</summary>
        public static string Skill(double value)
        {
            value = Math.Max(0d, value);
            if (value < 1d)
            {
                return (Math.Floor(value * 100d + 1e-9) / 100d).ToString("0.00", CultureInfo.InvariantCulture);
            }

            return (Math.Floor(value * 10d + 1e-9) / 10d).ToString("0.0", CultureInfo.InvariantCulture);
        }

        public static string Percent(double share)
        {
            return Math.Floor(share * 100d + 1e-9).ToString("0", CultureInfo.InvariantCulture) + "%";
        }
    }
}
