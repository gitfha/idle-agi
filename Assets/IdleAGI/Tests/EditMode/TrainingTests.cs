using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Minigames;
using IdleAGI.Core.Persistence;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using NUnit.Framework;

namespace IdleAGI.Core.Tests
{
    public class TrainingTests
    {
        private static GameSimulation SimAtIntelligence(double intelligence)
        {
            var probe = TestFactory.CreateSimulation();
            var state = new GameState { LifetimeCompute = probe.LifetimeComputeForIntelligence(intelligence) * 1.0000001 };
            state.SetOwned("hw.pocket_calculator", 10);
            return TestFactory.CreateSimulation(state);
        }

        private static DomainDefinition Domain(GameSimulation sim, string id)
        {
            foreach (DomainDefinition domain in sim.Content.Domains)
            {
                if (domain.Id == id)
                {
                    return domain;
                }
            }

            throw new KeyNotFoundException(id);
        }

        [Test]
        public void Rl_IsOffBeforeTheTrainingTabOpens()
        {
            var sim = SimAtIntelligence(15);
            double before = sim.State.Compute;
            double perSecond = sim.ComputePerSecond;

            sim.Tick(10);

            Assert.That(sim.IsRlActive, Is.False);
            Assert.That(sim.State.RlCompute, Is.EqualTo(0d));
            Assert.That(sim.State.Compute - before, Is.EqualTo(perSecond * 10).Within(1e-6));
        }

        [Test]
        public void Rl_TakesItsShareButAllComputeCountsForIntelligence()
        {
            var sim = SimAtIntelligence(26);
            double perSecond = sim.ComputePerSecond;
            double lifetime = sim.State.LifetimeCompute;
            double bank = sim.State.Compute;

            sim.Tick(10);

            Assert.That(sim.IsRlActive, Is.True);
            Assert.That(sim.State.RlCompute, Is.EqualTo(perSecond * 10 * 0.2).Within(1e-6));
            Assert.That(sim.State.Compute - bank, Is.EqualTo(perSecond * 10 * 0.8).Within(1e-6));
            Assert.That(sim.State.LifetimeCompute - lifetime, Is.EqualTo(perSecond * 10).Within(1e-6));
            Assert.That(sim.BankedComputePerSecond, Is.EqualTo(perSecond * 0.8).Within(1e-9));
        }

        [Test]
        public void Rl_GivesTheSamePointsPerTenfoldSplitByFocus()
        {
            var sim = SimAtIntelligence(26);
            DomainDefinition art = Domain(sim, "dom.vision_art");
            DomainDefinition writing = Domain(sim, "dom.writing");
            DomainDefinition coding = Domain(sim, "dom.coding");
            sim.SetFocusWeight(art, 0);
            sim.SetFocusWeight(writing, 3);
            sim.SetFocusWeight(coding, 1);

            // From 0 to 9x the reference: log10(10) = 1 decade = 2 points.
            sim.State.SetOwned("hw.pocket_calculator", 1);
            double rlPerSecond = sim.ComputePerSecond * sim.Balance.RlShareOfCompute;
            sim.Tick(9 * sim.Balance.RlReferenceFlop / rlPerSecond);

            Assert.That(sim.State.GetRlCapability(writing.Id), Is.EqualTo(1.5d).Within(1e-9));
            Assert.That(sim.State.GetRlCapability(coding.Id), Is.EqualTo(0.5d).Within(1e-9));
            Assert.That(sim.State.GetRlCapability(art.Id), Is.EqualTo(0d));
            Assert.That(sim.State.GetRlCapability("dom.maths"), Is.EqualTo(0d), "closed domains get nothing");
        }

        [Test]
        public void FocusShare_IsEvenWhenAllWeightsAreZero()
        {
            var sim = SimAtIntelligence(26);
            foreach (DomainDefinition domain in sim.Content.Domains)
            {
                sim.SetFocusWeight(domain, 0);
            }

            Assert.That(sim.GetFocusShare(Domain(sim, "dom.writing")), Is.EqualTo(1d / 3).Within(1e-9));
            Assert.That(sim.GetFocusShare(Domain(sim, "dom.maths")), Is.EqualTo(0d));
        }

        [Test]
        public void FocusWeight_IsClamped()
        {
            var sim = SimAtIntelligence(26);
            DomainDefinition writing = Domain(sim, "dom.writing");

            sim.SetFocusWeight(writing, 99);
            Assert.That(sim.GetFocusWeight(writing), Is.EqualTo(sim.Balance.RlMaxFocus));
            sim.SetFocusWeight(writing, -4);
            Assert.That(sim.GetFocusWeight(writing), Is.EqualTo(0));
        }

        [Test]
        public void RlCapability_AddsToTheDomain()
        {
            var sim = SimAtIntelligence(35);
            DomainDefinition writing = Domain(sim, "dom.writing");
            double before = sim.GetDomainProgress(writing).Capability;

            sim.State.SetRlCapability(writing.Id, 3);

            Assert.That(sim.GetDomainProgress(writing).Capability, Is.EqualTo(before + 3).Within(1e-9));
        }

        [Test]
        public void Minigame_RewardDropsWhenRepeatedAndRecoversOverTime()
        {
            var sim = SimAtIntelligence(26);
            DomainDefinition writing = Domain(sim, "dom.writing");

            double limit = sim.GetPracticeLimit(writing);
            MinigameReward first = sim.ApplyMinigameResult(writing, 1);
            MinigameReward second = sim.ApplyMinigameResult(writing, 1);

            Assert.That(first.Capability, Is.EqualTo(0.15 * limit).Within(1e-9), "closes 15% of the gap");
            Assert.That(second.Freshness, Is.EqualTo(0.6d).Within(1e-9));
            Assert.That(second.Capability, Is.EqualTo(0.15 * 0.6 * (limit - first.Capability)).Within(1e-9));
            Assert.That(sim.State.GetPractice(writing.Id), Is.EqualTo(first.Capability + second.Capability).Within(1e-9));
            Assert.That(sim.GetFreshness(Domain(sim, "dom.coding")), Is.EqualTo(1d), "other domains stay fresh");

            sim.Tick(60);
            Assert.That(sim.GetFreshness(writing), Is.EqualTo(0.36d + 0.2d).Within(1e-9), "+1 per 300 s");
            sim.Tick(600);
            Assert.That(sim.GetFreshness(writing), Is.EqualTo(1d));
        }

        [Test]
        public void PracticeLimit_IsABasePlusAShareOfIntelligenceSkill()
        {
            var sim = SimAtIntelligence(35);
            DomainDefinition writing = Domain(sim, "dom.writing");

            Assert.That(sim.GetPracticeLimit(writing), Is.EqualTo(2d + 0.5 * 12).Within(1e-3), "2 + half of (35 - 25) x 1.2");
            Assert.That(sim.GetPracticeLimit(Domain(sim, "dom.maths")), Is.EqualTo(0d));
        }

        [Test]
        public void Practice_NeverPassesTheLimitAndAddsToTheDomain()
        {
            var sim = SimAtIntelligence(35);
            DomainDefinition writing = Domain(sim, "dom.writing");
            double before = sim.GetDomainProgress(writing).Capability;

            for (int i = 0; i < 200; i++)
            {
                sim.ApplyMinigameResult(writing, 1);
                sim.Tick(sim.Balance.MinigameRecoverySeconds);
            }

            double limit = sim.GetPracticeLimit(writing);
            Assert.That(sim.State.GetPractice(writing.Id), Is.LessThanOrEqualTo(limit));
            Assert.That(sim.State.GetPractice(writing.Id), Is.GreaterThan(limit * 0.99));
            Assert.That(sim.GetDomainProgress(writing).Capability, Is.GreaterThan(before + limit * 0.99));
        }

        [Test]
        public void Minigame_InAClosedDomainGivesNothing()
        {
            var sim = SimAtIntelligence(26);
            Assert.That(sim.ApplyMinigameResult(Domain(sim, "dom.maths"), 1).Capability, Is.EqualTo(0d));
        }

        [Test]
        public void Offline_FeedsRlAndRestoresFreshness()
        {
            var sim = SimAtIntelligence(26);
            DomainDefinition writing = Domain(sim, "dom.writing");
            sim.ApplyMinigameResult(writing, 1);
            double perSecond = sim.ComputePerSecond;

            double before = sim.State.LifetimeCompute;
            OfflineReport report = sim.ApplyOfflineProgress(600);

            Assert.That(report.TrainingCompute, Is.EqualTo(perSecond * report.EffectiveSeconds * 0.2).Within(1e-6));
            Assert.That(report.LifetimeBefore, Is.EqualTo(before));
            Assert.That(report.LifetimeAfter, Is.EqualTo(sim.State.LifetimeCompute));
            Assert.That(report.LifetimeAfter - before, Is.EqualTo(report.ComputeGained + report.TrainingCompute).Within(1e-5));

            Assert.That(sim.GetFreshness(writing), Is.EqualTo(1d));
            Assert.That(sim.State.RlCompute, Is.GreaterThan(0d));
            Assert.That(report.ComputeGained, Is.EqualTo(perSecond * report.EffectiveSeconds * 0.8).Within(1e-6), "the report shows banked compute");
        }

        [Test]
        public void Save_RoundTripsRl()
        {
            var state = new GameState { RlCompute = 1234 };
            state.SetRlCapability("dom.writing", 2.5);
            state.SetPractice("dom.writing", 1.5);
            state.SetRlFocus("dom.coding", 4);
            state.SetFreshness("dom.writing", 0.6);
            state.SetRlCapability("dom.removed", 9);

            GameState loaded = SaveMapper.FromSaveData(SaveMapper.ToSaveData(state, DateTime.UtcNow), PrototypeContent.Create());

            Assert.That(loaded.RlCompute, Is.EqualTo(1234d));
            Assert.That(loaded.GetRlCapability("dom.writing"), Is.EqualTo(2.5d));
            Assert.That(loaded.GetPractice("dom.writing"), Is.EqualTo(1.5d));
            Assert.That(loaded.GetRlFocus("dom.coding", 1), Is.EqualTo(4));
            Assert.That(loaded.GetRlFocus("dom.writing", 1), Is.EqualTo(1), "default focus");
            Assert.That(loaded.GetFreshness("dom.writing"), Is.EqualTo(0.6d));
            Assert.That(loaded.GetRlCapability("dom.removed"), Is.EqualTo(0d));
        }

        [Test]
        public void Save_FromVersion3HasNoRl()
        {
            var data = new SaveData { Version = 3, Compute = 5 };

            GameState loaded = SaveMapper.FromSaveData(data, PrototypeContent.Create());

            Assert.That(loaded.RlCompute, Is.EqualTo(0d));
            Assert.That(loaded.RlCapability, Is.Empty);
            Assert.That(loaded.GetFreshness("dom.writing"), Is.EqualTo(1d));
        }

        [TestCase(0, "dom.writing")]
        [TestCase(1, "dom.coding")]
        [TestCase(2, "dom.vision_art")]
        public void ActivityRequiresTrainingAndRewardsOnlyItsDomain(int index, string id)
        {
            var activity = TrainingActivity.All[index];
            Assert.That(activity.OpenDomain(SimAtIntelligence(15)), Is.Null);
            var sim = SimAtIntelligence(26);
            var domain = activity.OpenDomain(sim);
            Assert.That(domain.Id, Is.EqualTo(id));
            var game = new PreferenceGame(activity.Items, new SystemRandomSource(13), sim.Balance.MinigameRounds);
            var seen = new HashSet<PreferenceItem>();
            while (!game.IsFinished)
            {
                Assert.That(seen.Add(game.Current), Is.True);
                Assert.That(game.LeftAnswer, Is.Not.EqualTo(game.RightAnswer));
                game.Answer(game.GoodIsLeft);
            }

            Assert.That(game.Correct, Is.EqualTo(sim.Balance.MinigameRounds));
            sim.ApplyMinigameResult(domain, game.Score);
            foreach (var other in sim.Content.Domains)
            {
                if (other.Id == id)
                {
                    Assert.That(sim.State.GetPractice(id), Is.GreaterThan(0));
                    Assert.That(sim.GetFreshness(other), Is.LessThan(1));
                }
                else
                {
                    Assert.That(sim.State.GetPractice(other.Id), Is.Zero);
                    Assert.That(sim.GetFreshness(other), Is.EqualTo(1));
                }
            }
        }

        [Test]
        public void PixelPuzzlesHaveDistinctAnswersAndPreserveShape()
        {
            foreach (var item in PixelPuzzles.Create())
            {
                string sample = item.ReferencePixels;
                Assert.That(sample.Length, Is.EqualTo(49));
                Assert.That(item.Good, Is.Not.EqualTo(item.Bad));
                Assert.That(item.Good, Is.Not.EqualTo(sample));
                Assert.That(item.Good.Split('#').Length, Is.EqualTo(item.Bad.Split('#').Length));
                bool turn = item.Prompt.StartsWith("Turn", StringComparison.Ordinal);
                string pixels = item.Good;
                for (int i = 0; i < (turn ? 3 : 1); i++) pixels = PixelPuzzles.Transform(pixels, turn);
                Assert.That(pixels, Is.EqualTo(sample));
            }
        }

        [Test]
        public void PixelTransformsMoveTopLeftToTopRightAndDifferOnBottomLeft()
        {
            string sample = "A" + new string('.', 41) + "B......";
            var mirror = PixelPuzzles.Transform(sample, false);
            var turn = PixelPuzzles.Transform(sample, true);
            Assert.That(mirror[6], Is.EqualTo('A'));
            Assert.That(turn[6], Is.EqualTo('A'));
            Assert.That(mirror[48], Is.EqualTo('B'));
            Assert.That(turn[0], Is.EqualTo('B'));
        }

        [Test]
        public void PreferenceGame_ScoresCorrectPicksAndTimeouts()
        {
            var game = new PreferenceGame(PreferenceContent.CreateWritingItems(), new SystemRandomSource(7), 5, 6);
            var seen = new HashSet<string>();

            Assert.That(game.Answer(game.GoodIsLeft), Is.True);
            Assert.That(game.Answer(!game.GoodIsLeft), Is.False);
            Assert.That(game.Tick(5.9), Is.False);
            Assert.That(game.Tick(0.2), Is.True, "timeout");
            Assert.That(game.RoundIndex, Is.EqualTo(3));
            Assert.That(game.TimeLeft, Is.EqualTo(6d));
            while (!game.IsFinished)
            {
                Assert.That(seen.Add(game.Current.Prompt), Is.True, "no repeats");
                string good = game.GoodIsLeft ? game.LeftAnswer : game.RightAnswer;
                Assert.That(good, Is.EqualTo(game.Current.Good));
                game.Answer(game.GoodIsLeft);
            }

            Assert.That(game.Correct, Is.EqualTo(3));
            Assert.That(game.Score, Is.EqualTo(0.6d).Within(1e-9));
            Assert.That(game.Answer(true), Is.False, "finished games ignore input");
        }

        [Test]
        public void PreferenceGame_ShufflesWhichSideIsGood()
        {
            int left = 0;
            for (int seed = 0; seed < 20; seed++)
            {
                var game = new PreferenceGame(PreferenceContent.CreateWritingItems(), new SystemRandomSource(seed), 5, 6);
                while (!game.IsFinished)
                {
                    left += game.GoodIsLeft ? 1 : 0;
                    game.Answer(true);
                }
            }

            Assert.That(left, Is.InRange(30, 70), "about half of 100 rounds");
        }

        [Test]
        public void PreferenceContent_AnswersFitThePhone()
        {
            foreach (PreferenceItem item in PreferenceContent.CreateWritingItems())
            {
                Assert.That(item.Good.Length, Is.LessThanOrEqualTo(80), item.Good);
                Assert.That(item.Bad.Length, Is.LessThanOrEqualTo(80), item.Bad);
                Assert.That(item.Prompt.Length, Is.LessThanOrEqualTo(70), item.Prompt);
            }
        }

        [Test]
        public void Text_ShowsShareFreshnessAndResult()
        {
            var sim = SimAtIntelligence(26);
            DomainDefinition writing = Domain(sim, "dom.writing");

            Assert.That(TrainingRowState.Create(sim, writing).Share, Is.EqualTo("33% of RL"));
            Assert.That(TrainingRowState.Create(sim, Domain(sim, "dom.maths")).IsOpen, Is.False);
            Assert.That(TrainingText.Freshness(sim, writing), Is.EqualTo("Reward ×1.0: fresh"));

            // Limit at Intelligence 26: 2 + 0.5 x 1 x 1.2 = 2.6. A 4/5 run closes 12% of it: 0.312.
            MinigameReward first = sim.ApplyMinigameResult(writing, 0.8);
            Assert.That(TrainingText.Result(4, 5, first, writing), Is.EqualTo("4/5 correct · +0.31 Writing skill\nPractice 0.31 / 2.6"));
            Assert.That(TrainingText.Freshness(sim, writing), Is.EqualTo("Reward ×0.6: fresh again in 2m 00s"));
            Assert.That(TrainingText.Practice(sim, writing), Is.EqualTo("Practice 0.31 / 2.6 (the limit rises with Intelligence)"));
            Assert.That(TrainingRowState.Create(sim, writing).RlBonus, Is.EqualTo("+0.00 skill from RL · +0.31 from practice"));

            MinigameReward second = sim.ApplyMinigameResult(writing, 1);
            Assert.That(TrainingText.Result(5, 5, second, writing), Contains.Substring("\nReward ×0.6: the model learned to game this test."));
        }
    }
}
