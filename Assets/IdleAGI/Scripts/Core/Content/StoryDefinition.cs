using System;
using System.Collections.Generic;

namespace IdleAGI.Core.Content
{
    /// <summary>When a story beat arrives. Every condition only grows, so each beat fires once.</summary>
    public enum StoryTriggerKind
    {
        Intelligence = 0,
        Era = 1,

        /// <summary>Amount = benchmarks saturated across all domains.</summary>
        BenchmarksSaturated = 2,

        /// <summary>Amount = ladder level of <see cref="StoryEventDefinition.DomainId"/>.</summary>
        DomainLevel = 3,
    }

    public enum StoryEffectKind
    {
        /// <summary>Starts a timed buff.</summary>
        Buff = 0,

        /// <summary>Seconds of current Funding income; negative is a cost (never more than the player has).</summary>
        FundingSeconds = 1,

        ResearchSeconds = 2,

        ComputeSeconds = 3,
    }

    public sealed class StoryEffect
    {
        private StoryEffect(StoryEffectKind kind, double seconds, BuffDefinition buff)
        {
            Kind = kind;
            Seconds = seconds;
            Buff = buff;
        }

        public StoryEffectKind Kind { get; }

        public double Seconds { get; }

        public BuffDefinition Buff { get; }

        public static StoryEffect Timed(BuffDefinition buff)
        {
            return new StoryEffect(StoryEffectKind.Buff, 0d, buff ?? throw new ArgumentNullException(nameof(buff)));
        }

        public static StoryEffect Funding(double seconds)
        {
            return new StoryEffect(StoryEffectKind.FundingSeconds, seconds, null);
        }

        public static StoryEffect Research(double seconds)
        {
            return new StoryEffect(StoryEffectKind.ResearchSeconds, seconds, null);
        }

        public static StoryEffect Compute(double seconds)
        {
            return new StoryEffect(StoryEffectKind.ComputeSeconds, seconds, null);
        }
    }

    public sealed class StoryChoice
    {
        public StoryChoice(string label, string reply, params StoryEffect[] effects)
        {
            if (string.IsNullOrEmpty(label))
            {
                throw new ArgumentException("A choice needs a label.", nameof(label));
            }

            Label = label;
            Reply = reply ?? string.Empty;
            Effects = effects ?? Array.Empty<StoryEffect>();
        }

        /// <summary>The button text, e.g. "Pitch the investor".</summary>
        public string Label { get; }

        /// <summary>What the speaker says after the choice, e.g. "They wrote a cheque on a napkin."</summary>
        public string Reply { get; }

        public IReadOnlyList<StoryEffect> Effects { get; }
    }

    /// <summary>A short message from someone at or around the lab, usually with a choice (Design v2, section 8).</summary>
    public sealed class StoryEventDefinition
    {
        public StoryEventDefinition(string id, string speaker, string text, StoryTriggerKind trigger, double amount, string domainId, params StoryChoice[] choices)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(speaker) || string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("A story event needs an id, a speaker and a text.");
            }

            if (choices == null || choices.Length == 0)
            {
                throw new ArgumentException("A story event needs at least one choice.", nameof(choices));
            }

            if (trigger == StoryTriggerKind.DomainLevel && string.IsNullOrEmpty(domainId))
            {
                throw new ArgumentException("A domain-level trigger needs a domain id.", nameof(domainId));
            }

            Id = id;
            Speaker = speaker;
            Text = text;
            Trigger = trigger;
            Amount = amount;
            DomainId = domainId;
            Choices = choices;
        }

        /// <summary>Stored in saves once seen: never rename without a migration.</summary>
        public string Id { get; }

        /// <summary>"Co-founder", "The board", "Press"...</summary>
        public string Speaker { get; }

        public string Text { get; }

        public StoryTriggerKind Trigger { get; }

        public double Amount { get; }

        public string DomainId { get; }

        public IReadOnlyList<StoryChoice> Choices { get; }
    }
}
