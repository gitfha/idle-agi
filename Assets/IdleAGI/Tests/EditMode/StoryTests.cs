using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class StoryTests
    {
        private static readonly BuffDefinition Rested = new BuffDefinition("b.rested", "Rested", BuffTarget.Research, 1.5, 300);

        private static readonly StoryEventDefinition Pitch = new StoryEventDefinition("s.pitch", "Co-founder", "Pitch?",
            StoryTriggerKind.Intelligence, 3, null,
            new StoryChoice("Pitch", "Yes!", StoryEffect.Funding(100)),
            new StoryChoice("Rest", "Zzz", StoryEffect.Timed(Rested), StoryEffect.Funding(-1000)));

        private static readonly StoryEventDefinition Later = new StoryEventDefinition("s.later", "Board", "Later",
            StoryTriggerKind.Intelligence, 20, null, new StoryChoice("OK", ""));

        private static GameSimulation StorySim(GameState state = null)
        {
            var generators = new[] { new GeneratorDefinition("a", "a", "", GeneratorTrack.Hardware, 0, Currency.Funding, 1, Currency.Compute, 1) };
            var eras = new[] { new EraDefinition(0, "E", 0) };
            var content = new ContentCatalog(generators, eras, Array.Empty<UpgradeDefinition>(), Array.Empty<FeatureDefinition>(),
                null, null, new[] { Pitch, Later });
            var balance = new BalanceConfig { InvestorBasePerSecond = 1, InvestorGrowthPerIntelligence = 1 };
            return new GameSimulation(content, balance, state ?? new GameState(), new SystemRandomSource(1));
        }

        private static GameSimulation RivalSim(RivalMode mode, double intelligence = 26)
        {
            var balance = BalanceConfig.CreateDefault();
            balance.RivalMode = mode;
            balance.RivalMinIntervalSeconds = 100;
            balance.RivalMaxIntervalSeconds = 100;
            balance.PaperMinIntervalSeconds = 1e9;
            balance.PaperMaxIntervalSeconds = 1e9;
            var probe = TestFactory.CreateSimulation();
            var state = new GameState { LifetimeCompute = probe.LifetimeComputeForIntelligence(intelligence) * 1.0000001 };
            return new GameSimulation(PrototypeContent.Create(), balance, state, new SystemRandomSource(3));
        }

        [Test]
        public void Story_ArrivesOnceWhenItsConditionIsMet()
        {
            var sim = StorySim();
            var arrived = new List<string>();
            sim.StoryArrived += story => arrived.Add(story.Id);

            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(3) * 1.01);
            sim.Grant(Currency.Compute, 1);

            Assert.That(arrived, Is.EqualTo(new[] { "s.pitch" }));
            Assert.That(sim.PendingStoryCount, Is.EqualTo(1));
            Assert.That(sim.NextPendingStory, Is.SameAs(Pitch));
        }

        [Test]
        public void Answer_AppliesEffectsAndEmptiesTheInbox()
        {
            var sim = StorySim();
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(3) * 1.01);
            double before = sim.State.Funding;
            double perSecond = sim.FundingPerSecond;

            Assert.That(sim.AnswerStory(Pitch, 0), Is.True);

            Assert.That(sim.State.Funding - before, Is.EqualTo(perSecond * 100).Within(1e-9));
            Assert.That(sim.PendingStoryCount, Is.EqualTo(0));
            Assert.That(sim.AnswerStory(Pitch, 0), Is.False, "only once");
        }

        [Test]
        public void Answer_CostsNeverExceedWhatThePlayerHasAndBuffsStart()
        {
            var sim = StorySim();
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(3) * 1.01);
            sim.State.Funding = 50;

            Assert.That(sim.StoryEffectValue(Pitch.Choices[1].Effects[1]), Is.EqualTo(-50d));
            sim.AnswerStory(Pitch, 1);

            Assert.That(sim.State.Funding, Is.EqualTo(0d));
            Assert.That(sim.Buffs.Multiplier(BuffTarget.Research), Is.EqualTo(1.5d));
        }

        [Test]
        public void Answer_RejectsBeatsNotInTheInboxAndBadChoices()
        {
            var sim = StorySim();
            Assert.That(sim.AnswerStory(Pitch, 0), Is.False, "not arrived yet");
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(3) * 1.01);
            Assert.That(sim.AnswerStory(Pitch, 5), Is.False);
            Assert.That(sim.PendingStoryCount, Is.EqualTo(1));
        }

        [Test]
        public void OldSave_MarksBeatsAlreadyDueAsSeenWithoutMessages()
        {
            var probe = StorySim();
            var state = new GameState { StoryStarted = false, LifetimeCompute = probe.LifetimeComputeForIntelligence(5) };

            var sim = StorySim(state);

            Assert.That(sim.PendingStoryCount, Is.EqualTo(0));
            Assert.That(sim.State.HasSeenStory("s.pitch"), Is.True);
            Assert.That(sim.State.HasSeenStory("s.later"), Is.False);
            Assert.That(sim.State.StoryStarted, Is.True);
        }

        [Test]
        public void Save_RoundTripsStoryAndRival()
        {
            var state = new GameState { NextRivalInSeconds = 42 };
            state.AddStory("story.noodles", false);
            state.AddStory("story.blog", true);
            state.AddStory("story.removed", true);
            state.Rival = new RivalChallenge { RivalName = "R", DomainId = "dom.writing", TargetCapability = 3, RemainingSeconds = 100, FundingMultiplier = 0.75, CatchUp = true };

            GameState loaded = SaveMapper.FromSaveData(SaveMapper.ToSaveData(state, DateTime.UtcNow), PrototypeContent.Create());

            Assert.That(loaded.HasSeenStory("story.noodles"), Is.True);
            Assert.That(loaded.PendingStory, Is.EqualTo(new[] { "story.blog" }), "unknown ids are dropped from the inbox");
            Assert.That(loaded.StoryStarted, Is.True);
            Assert.That(loaded.NextRivalInSeconds, Is.EqualTo(42d));
            Assert.That(loaded.Rival.DomainId, Is.EqualTo("dom.writing"));
            Assert.That(loaded.Rival.TargetCapability, Is.EqualTo(3d));
            Assert.That(loaded.Rival.FundingMultiplier, Is.EqualTo(0.75d));
            Assert.That(loaded.Rival.CatchUp, Is.True);
        }

        [Test]
        public void Save_FromVersion4StartsTheStoryQuietly()
        {
            GameState loaded = SaveMapper.FromSaveData(new SaveData { Version = 4 }, PrototypeContent.Create());

            Assert.That(loaded.StoryStarted, Is.False);
            Assert.That(loaded.Rival, Is.Null);
            Assert.That(loaded.NextRivalInSeconds, Is.EqualTo(-1d));
        }

        [Test]
        public void Rival_DoesNotComeBeforeItsEra()
        {
            var sim = RivalSim(RivalMode.Debuff, 15);
            sim.Tick(500);
            Assert.That(sim.CurrentRival, Is.Null);
        }

        [Test]
        public void RivalDebuff_LowersFundingForAWhile()
        {
            var sim = RivalSim(RivalMode.Debuff);
            RivalChallenge started = null;
            RivalOutcome? beaten = null;
            sim.RivalStarted += rival => started = rival;
            sim.RivalEnded += (rival, outcome) => beaten = outcome;
            double normal = sim.FundingPerSecond;

            sim.Tick(99);
            Assert.That(started, Is.Null);
            sim.Tick(1);

            Assert.That(started, Is.Not.Null);
            Assert.That(sim.FundingPerSecond, Is.EqualTo(normal * 0.8).Within(normal * 1e-6));
            sim.Tick(300);
            Assert.That(beaten, Is.EqualTo(RivalOutcome.Faded));
            Assert.That(sim.CurrentRival, Is.Null);
            Assert.That(sim.State.NextRivalInSeconds, Is.EqualTo(100d), "the next one is scheduled");
        }

        [Test]
        public void RivalCatchUp_EndsWhenTheDomainBeatsTheRivalScore()
        {
            var sim = RivalSim(RivalMode.CatchUp);
            RivalOutcome? beaten = null;
            sim.RivalEnded += (rival, outcome) => beaten = outcome;
            sim.Tick(100);
            RivalChallenge rival = sim.CurrentRival;
            DomainDefinition domain = sim.RivalDomain;
            double capability = sim.GetDomainProgress(domain).Capability;

            Assert.That(rival.CatchUp, Is.True);
            Assert.That(rival.TargetCapability, Is.EqualTo(capability + Math.Max(0.5, 0.05 * capability)).Within(1e-6));
            Assert.That(sim.RivalFundingMultiplier, Is.EqualTo(0.75d));

            sim.State.SetPractice(domain.Id, rival.TargetCapability - capability + 0.01);
            sim.Tick(1);

            Assert.That(beaten, Is.EqualTo(RivalOutcome.Beaten));
            Assert.That(sim.CurrentRival, Is.Null);
            Assert.That(sim.Buffs.Multiplier(BuffTarget.Funding), Is.EqualTo(2d), "a reward for beating it");
        }

        [Test]
        public void FocusedDefense_RequiresHardwareAndShare_PausesOfflineAndIsNotAWin()
        {
            var sim = RivalSim(RivalMode.CatchUp);
            sim.StartRivalNow();
            var domain = sim.RivalDomain;
            sim.SetFocusWeight(domain, 3);
            Assert.That(sim.IsDefendingRival, Is.False, "no hardware to train with");
            sim.State.SetOwned("hw.pocket_calculator", 1);
            sim.SetFocusWeight(domain, 2);
            sim.Tick(1);
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(899));
            sim.SetFocusWeight(domain, 3);
            Assert.That(sim.GetFocusShare(domain), Is.EqualTo(0.6).Within(1e-8));
            Assert.That(sim.IsDefendingRival, Is.True);
            Assert.That(TrainingRowState.Create(sim, domain).Benefit, Contains.Substring("Defending"));
            sim.Tick(1);
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(895));
            sim.ApplyOfflineProgress(60);
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(895));
            sim.SetFocusWeight(domain, 1);
            sim.Tick(3);
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(892));
            sim.SetFocusWeight(domain, 3);
            sim.Tick(223);
            Assert.That(sim.CurrentRival, Is.Null);
            Assert.That(sim.Buffs.Multiplier(BuffTarget.Funding), Is.EqualTo(1));
        }

        [Test]
        public void SimpleRival_IgnoresFocusedDefense()
        {
            var sim = RivalSim(RivalMode.Debuff);
            sim.StartRivalNow();
            sim.State.SetOwned("hw.beige_desktop", 1);
            sim.SetFocusWeight(sim.RivalDomain, 5);
            sim.Tick(5);
            Assert.That(sim.IsDefendingRival, Is.False);
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(295));
        }

        [Test]
        public void RivalCatchUp_FadesAfterItsLongestTime()
        {
            var sim = RivalSim(RivalMode.CatchUp);
            RivalOutcome? beaten = null;
            sim.RivalEnded += (rival, outcome) => beaten = outcome;
            sim.Tick(100);
            sim.Tick(899);
            Assert.That(beaten, Is.Null);
            sim.Tick(1);

            Assert.That(beaten, Is.EqualTo(RivalOutcome.Faded));
            Assert.That(sim.Buffs.Multiplier(BuffTarget.Funding), Is.EqualTo(1d));
        }

        [Test]
        public void CounterLaunch_EndsACatchUpRivalForSomeFunding()
        {
            var sim = RivalSim(RivalMode.CatchUp);
            RivalOutcome? outcome = null;
            sim.RivalEnded += (rival, how) => outcome = how;
            sim.Tick(100);
            double cost = sim.CounterLaunchCost;
            Assert.That(cost, Is.EqualTo(sim.FundingPerSecond / 0.75 * 120).Within(cost * 1e-9), "priced without the penalty");

            sim.State.Funding = cost - 1;
            Assert.That(sim.TryCounterLaunch(), Is.False);
            sim.State.Funding = cost + 10;
            Assert.That(sim.TryCounterLaunch(), Is.True);

            Assert.That(outcome, Is.EqualTo(RivalOutcome.CounterLaunched));
            Assert.That(sim.State.Funding, Is.EqualTo(10d).Within(1e-6));
            Assert.That(sim.Buffs.Multiplier(BuffTarget.Funding), Is.EqualTo(1d), "no reward for paying");
        }

        [Test]
        public void CounterLaunch_IsOnlyForCatchUp()
        {
            var sim = RivalSim(RivalMode.Debuff);
            sim.Tick(100);
            sim.State.Funding = 1e30;
            Assert.That(sim.TryCounterLaunch(), Is.False);
        }

        [Test]
        public void Offline_RivalsPauseAndDoNotLowerIncome()
        {
            var sim = RivalSim(RivalMode.Debuff);
            sim.Tick(100);
            double normal = sim.FundingPerSecond / 0.8;
            double remaining = sim.CurrentRival.RemainingSeconds;

            OfflineReport report = sim.ApplyOfflineProgress(600);

            Assert.That(report.FundingGained, Is.EqualTo(normal * report.EffectiveSeconds).Within(normal * 1e-3));
            Assert.That(sim.CurrentRival.RemainingSeconds, Is.EqualTo(remaining));
        }

        [Test]
        public void Offline_CanBeatACatchUpRival()
        {
            var sim = RivalSim(RivalMode.CatchUp);
            sim.Tick(100);
            RivalOutcome? beaten = null;
            sim.RivalEnded += (rival, outcome) => beaten = outcome;
            sim.State.SetPractice(sim.RivalDomain.Id, 100);

            sim.ApplyOfflineProgress(60);

            Assert.That(beaten, Is.EqualTo(RivalOutcome.Beaten));
        }

        [Test]
        public void Offline_DoesNotStartRivals()
        {
            var sim = RivalSim(RivalMode.Debuff);
            sim.ApplyOfflineProgress(10000);
            Assert.That(sim.CurrentRival, Is.Null);
        }

        [Test]
        public void Text_DescribesChoicesAndRivals()
        {
            var sim = StorySim();
            sim.Grant(Currency.Compute, sim.LifetimeComputeForIntelligence(3) * 1.01);
            sim.State.Funding = 50;
            Assert.That(StoryText.Effects(sim, Pitch.Choices[0], false), Is.EqualTo("+$100"));
            Assert.That(StoryText.Effects(sim, Pitch.Choices[1], false), Is.EqualTo("Research ×1.5 for 5m, −$50"));
            Assert.That(StoryText.InboxLabel(0), Is.EqualTo("INBOX"));
            Assert.That(StoryText.InboxLabel(2), Is.EqualTo("INBOX 2"));

            var rivalSim = RivalSim(RivalMode.CatchUp);
            rivalSim.Tick(100);
            RivalChallenge rival = rivalSim.CurrentRival;
            string target = StoryText.TargetText(rivalSim, rival);
            Assert.That(StoryText.RivalChip(rivalSim, rival), Is.EqualTo("Rival · beat " + target + " · Funding −25%"));
            Assert.That(StoryText.RivalBody(rivalSim, rival), Contains.Substring("at most 15m"));
            Assert.That(DomainRowState.Create(rivalSim, rivalSim.RivalDomain).Rival, Is.EqualTo("Rival: " + target));
        }

        [Test]
        public void Content_StoryIsValid()
        {
            ContentCatalog content = PrototypeContent.Create();
            Assert.That(content.Story.Count, Is.GreaterThanOrEqualTo(6));
            Assert.That(content.RivalNames.Count, Is.GreaterThan(1));
            Assert.Throws<ArgumentException>(() => new ContentCatalog(
                content.Generators, content.Eras, content.Upgrades, content.Features, content.Domains, null, new[] { Pitch, Pitch }));
        }
    }
}
