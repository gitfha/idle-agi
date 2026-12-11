using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.State;

namespace IdleAGI.Core.Simulation
{
    /// <summary>Story beats (inbox messages with choices) and rival events (Design v2, section 8).</summary>
    public sealed partial class GameSimulation
    {
        /// <summary>A story beat arrived in the inbox.</summary>
        public event Action<StoryEventDefinition> StoryArrived;

        /// <summary>The player answered a story beat.</summary>
        public event Action<StoryEventDefinition, StoryChoice> StoryAnswered;

        /// <summary>A rival event started (<see cref="CurrentRival"/>).</summary>
        public event Action<RivalChallenge> RivalStarted;

        /// <summary>A rival event ended, and how.</summary>
        public event Action<RivalChallenge, RivalOutcome> RivalEnded;

        /// <summary>Story beats waiting in the inbox.</summary>
        public int PendingStoryCount => State.PendingStory.Count;

        /// <summary>The oldest story beat waiting in the inbox, or null.</summary>
        public StoryEventDefinition NextPendingStory
        {
            get
            {
                foreach (string id in State.PendingStory)
                {
                    if (Content.TryGetStory(id, out StoryEventDefinition story))
                    {
                        return story;
                    }
                }

                return null;
            }
        }

        public RivalChallenge CurrentRival => State.Rival;

        /// <summary>Funding multiplier from the running rival event (1 without one).</summary>
        public double RivalFundingMultiplier => State.Rival != null ? State.Rival.FundingMultiplier : 1d;

        /// <summary>The domain a rival event is about, or null.</summary>
        public DomainDefinition RivalDomain
        {
            get
            {
                return State.Rival != null && Content.TryGetDomain(State.Rival.DomainId, out DomainDefinition domain) ? domain : null;
            }
        }

        /// <summary>Only productive training in the contested domain speeds up recovery.</summary>
        public bool IsDefendingRival => CurrentRival != null && CurrentRival.CatchUp
            && RivalDomain != null && RlComputePerSecond > 0
            && GetFocusShare(RivalDomain) >= Balance.RivalFocusShare;

        public double RivalRecoveryRate => IsDefendingRival ? Balance.RivalFocusSpeed : 1d;

        /// <summary>The benchmark position the rival announced (catch-up version), for display.</summary>
        public DomainProgress RivalTarget(RivalChallenge rival)
        {
            Content.TryGetDomain(rival.DomainId, out DomainDefinition domain);
            return DomainProgress.FromCapability(domain, rival.TargetCapability);
        }

        /// <summary>
        /// What a story effect gives right now: seconds of the matching income (negative for a cost,
        /// never more than the player has). 0 for buffs.
        /// </summary>
        public double StoryEffectValue(StoryEffect effect)
        {
            switch (effect.Kind)
            {
                case StoryEffectKind.FundingSeconds:
                    return Signed(FundingPerSecond * effect.Seconds, State.Funding);
                case StoryEffectKind.ResearchSeconds:
                    return Signed(ResearchPerSecond * effect.Seconds, State.Research);
                case StoryEffectKind.ComputeSeconds:
                    return Signed(ComputePerSecond * effect.Seconds, State.Compute);
                default:
                    return 0d;
            }
        }

        /// <summary>Answers a waiting story beat. Returns false if it is not in the inbox or the choice is unknown.</summary>
        public bool AnswerStory(StoryEventDefinition story, int choiceIndex)
        {
            if (story == null || choiceIndex < 0 || choiceIndex >= story.Choices.Count || !State.RemovePendingStory(story.Id))
            {
                return false;
            }

            StoryChoice choice = story.Choices[choiceIndex];
            var values = new List<double>(choice.Effects.Count);
            foreach (StoryEffect effect in choice.Effects)
            {
                values.Add(StoryEffectValue(effect));
            }

            for (int i = 0; i < choice.Effects.Count; i++)
            {
                ApplyStoryEffect(choice.Effects[i], values[i]);
            }

            StoryAnswered?.Invoke(story, choice);
            return true;
        }

        /// <summary>Catch-up version: what a counter-launch costs right now (Funding income without the rival's penalty).</summary>
        public double CounterLaunchCost => FundingWithoutRival * Balance.RivalCounterLaunchSeconds;

        public bool CanCounterLaunch => State.Rival != null && State.Rival.CatchUp && State.Funding >= CounterLaunchCost;

        /// <summary>Catch-up version: pays for a counter-launch that ends the rival event at once (no reward).</summary>
        public bool TryCounterLaunch()
        {
            if (!CanCounterLaunch)
            {
                return false;
            }

            Spend(Currency.Funding, CounterLaunchCost);
            EndRival(RivalOutcome.CounterLaunched);
            return true;
        }

        /// <summary>Starts a rival event now, whatever the timer says (debug tools). False if one is running or no domain is open.</summary>
        public bool StartRivalNow()
        {
            return State.Rival == null && StartRival();
        }

        private static double Signed(double amount, double available)
        {
            return amount >= 0d ? amount : -Math.Min(available, -amount);
        }

        private void ApplyStoryEffect(StoryEffect effect, double value)
        {
            Currency currency;
            switch (effect.Kind)
            {
                case StoryEffectKind.Buff:
                    Buffs.Add(effect.Buff);
                    return;
                case StoryEffectKind.FundingSeconds:
                    currency = Currency.Funding;
                    break;
                case StoryEffectKind.ResearchSeconds:
                    currency = Currency.Research;
                    break;
                default:
                    currency = Currency.Compute;
                    break;
            }

            if (value >= 0d)
            {
                Earn(currency, value);
            }
            else
            {
                Spend(currency, -value);
            }
        }

        // Saves from before story beats: what already happened stays unannounced.
        private void InitStory()
        {
            if (State.StoryStarted)
            {
                return;
            }

            foreach (StoryEventDefinition story in Content.Story)
            {
                if (IsStoryDue(story))
                {
                    State.AddStory(story.Id, false);
                }
            }

            State.StoryStarted = true;
        }

        private void CheckStory()
        {
            if (State.SeenStory.Count >= Content.Story.Count)
            {
                return;
            }

            foreach (StoryEventDefinition story in Content.Story)
            {
                if (!State.HasSeenStory(story.Id) && IsStoryDue(story))
                {
                    State.AddStory(story.Id, true);
                    StoryArrived?.Invoke(story);
                }
            }
        }

        private bool IsStoryDue(StoryEventDefinition story)
        {
            switch (story.Trigger)
            {
                case StoryTriggerKind.Intelligence:
                    return Intelligence >= story.Amount;
                case StoryTriggerKind.Era:
                    return CurrentEra >= story.Amount;
                case StoryTriggerKind.BenchmarksSaturated:
                    return TotalSaturated() >= story.Amount;
                case StoryTriggerKind.DomainLevel:
                    return Content.TryGetDomain(story.DomainId, out DomainDefinition domain)
                        && GetDomainProgress(domain).Level >= story.Amount;
                default:
                    return false;
            }
        }

        private int TotalSaturated()
        {
            int total = 0;
            for (int i = 0; i < _saturated.Length; i++)
            {
                total += _saturated[i];
            }

            return total;
        }

        // Rival events run on play time only: offline, a running one can be beaten (RL keeps going) but does not count down.
        private void AdvanceRival(double seconds, bool playing)
        {
            CheckRivalBeaten();
            RivalChallenge rival = State.Rival;
            if (rival != null)
            {
                if (!playing)
                {
                    return;
                }

                rival.RemainingSeconds -= seconds * RivalRecoveryRate;
                if (rival.RemainingSeconds <= 0d)
                {
                    EndRival(RivalOutcome.Faded);
                }

                return;
            }

            if (!playing || CurrentEra < Balance.RivalStartEra)
            {
                return;
            }

            if (State.NextRivalInSeconds < 0d)
            {
                State.NextRivalInSeconds = NextRivalInterval();
            }

            State.NextRivalInSeconds -= seconds;
            if (State.NextRivalInSeconds <= 0d && !StartRival())
            {
                State.NextRivalInSeconds = NextRivalInterval();
            }
        }

        private bool StartRival()
        {
            var candidates = new List<DomainDefinition>();
            foreach (DomainDefinition domain in Content.Domains)
            {
                if (IsDomainOpen(domain) && !GetDomainProgress(domain).IsComplete)
                {
                    candidates.Add(domain);
                }
            }

            if (candidates.Count == 0)
            {
                return false;
            }

            DomainDefinition target = candidates[Math.Min(candidates.Count - 1, (int)(_random.NextDouble() * candidates.Count))];
            IReadOnlyList<string> names = Content.RivalNames;
            string name = names[Math.Min(names.Count - 1, (int)(_random.NextDouble() * names.Count))];
            var rival = new RivalChallenge { RivalName = name, DomainId = target.Id };

            if (Balance.RivalMode == RivalMode.CatchUp)
            {
                double capability = GetDomainProgress(target).Capability;
                double top = target.Benchmarks[target.Benchmarks.Count - 1].CapabilityToSaturate;
                rival.CatchUp = true;
                rival.TargetCapability = Math.Min(top, capability + Math.Max(Balance.RivalLeadBase, Balance.RivalLeadShare * capability));
                rival.RemainingSeconds = Balance.RivalCatchUpMaxSeconds;
                rival.FundingMultiplier = Balance.RivalCatchUpMultiplier;
            }
            else
            {
                rival.RemainingSeconds = Balance.RivalDebuffSeconds;
                rival.FundingMultiplier = Balance.RivalDebuffMultiplier;
            }

            State.Rival = rival;
            State.NextRivalInSeconds = -1d;
            RivalStarted?.Invoke(rival);
            return true;
        }

        private void CheckRivalBeaten()
        {
            RivalChallenge rival = State.Rival;
            if (rival == null || !rival.CatchUp)
            {
                return;
            }

            DomainDefinition domain = RivalDomain;
            if (domain == null)
            {
                EndRival(RivalOutcome.Faded);
            }
            else if (GetDomainProgress(domain).Capability >= rival.TargetCapability)
            {
                EndRival(RivalOutcome.Beaten);
            }
        }

        private void EndRival(RivalOutcome outcome)
        {
            RivalChallenge rival = State.Rival;
            State.Rival = null;
            State.NextRivalInSeconds = NextRivalInterval();
            if (outcome == RivalOutcome.Beaten)
            {
                Buffs.Add(new BuffDefinition("buff.rival_win", "Ahead of the rival", BuffTarget.Funding, Balance.RivalWinMultiplier, Balance.RivalWinSeconds));
            }

            RivalEnded?.Invoke(rival, outcome);
        }

        private double NextRivalInterval()
        {
            return Balance.RivalMinIntervalSeconds + _random.NextDouble() * (Balance.RivalMaxIntervalSeconds - Balance.RivalMinIntervalSeconds);
        }
    }
}
