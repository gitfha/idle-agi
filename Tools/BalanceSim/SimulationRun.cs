using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Minigames;
using IdleAGI.Core.Simulation;

namespace IdleAGI.BalanceSim
{
    /// <summary>Plays one profile through the real GameSimulation and records what happened when.</summary>
    public sealed class SimulationRun
    {
        private const double Day = 86400d;

        private readonly PlayerProfile _profile;
        private readonly GameSimulation _sim;
        private double _wallSeconds;
        private double _activeSeconds;
        private double _tapCompute;

        public SimulationRun(PlayerProfile profile, BalanceConfig balance)
        {
            _profile = profile;
            // Fixed seed: paper drops are random, but every report run must give the same numbers.
            _sim = new GameSimulation(PrototypeContent.Create(), balance, null, new SystemRandomSource(12345));
            _sim.PaperCollected += result => PapersCaught++;
            _sim.UpgradePurchased += upgrade =>
            {
                if (upgrade.IsBreakthrough)
                {
                    Breakthroughs.Add(new Milestone(upgrade.DisplayName + " (era " + upgrade.Breakthrough.Era + ")", _wallSeconds, _activeSeconds));
                }
            };
            _sim.StoryAnswered += (story, choice) => StoryAnswered++;
            // The bot reacts like a player would: all RL focus on the rival's domain, back to even afterwards.
            _sim.RivalStarted += rival =>
            {
                RivalsStarted++;
                foreach (DomainDefinition domain in _sim.Content.Domains)
                {
                    _sim.SetFocusWeight(domain, domain.Id == rival.DomainId ? _sim.Balance.RlMaxFocus : 0);
                }
            };
            _sim.RivalEnded += (rival, outcome) =>
            {
                foreach (DomainDefinition domain in _sim.Content.Domains)
                {
                    _sim.SetFocusWeight(domain, _sim.Balance.RlDefaultFocus);
                }

                switch (outcome)
                {
                    case RivalOutcome.Beaten:
                        RivalsBeaten++;
                        break;
                    case RivalOutcome.CounterLaunched:
                        RivalsCountered++;
                        break;
                    default:
                        RivalsFaded++;
                        break;
                }
            };
            _sim.EraReached += era => EraReached.Add(new Milestone(_sim.Content.Eras[era].DisplayName + " (era " + era + ")", _wallSeconds, _activeSeconds));
            _sim.Purchased += (generator, amount) =>
            {
                if (!_firstBought.Contains(generator.Id))
                {
                    _firstBought.Add(generator.Id);
                    FirstPurchases.Add(new Milestone(generator.DisplayName, _wallSeconds, _activeSeconds));
                }
            };
        }

        private readonly HashSet<string> _firstBought = new HashSet<string>();

        public List<Milestone> EraReached { get; } = new List<Milestone>();

        public List<Milestone> FirstPurchases { get; } = new List<Milestone>();

        public List<Milestone> Breakthroughs { get; } = new List<Milestone>();

        public List<Sample> Samples { get; } = new List<Sample>();

        public PlayerProfile Profile => _profile;

        public GameSimulation Simulation => _sim;

        public void Run()
        {
            if (_profile.TapSecondsPerSession < 0)
            {
                RunContinuous();
            }
            else
            {
                RunDays();
            }
        }

        // Active sitting: one long session, sampled at fixed play-time checkpoints.
        private void RunContinuous()
        {
            double[] checkpoints = { 60, 300, 900, 1800, 3600, 7200 };
            int next = 0;
            double total = _profile.SessionMinutes * 60d;
            for (int second = 0; second < total; second++)
            {
                bool tapping = second % 900 < 600; // 10 min of every 15
                PlaySecond(tapping);
                if (next < checkpoints.Length && _activeSeconds >= checkpoints[next])
                {
                    Samples.Add(Snapshot(FormatTime.Duration(checkpoints[next]) + " played"));
                    next++;
                }
            }
        }

        // Daily schedule: sessions with offline gaps (real offline rules) in between.
        private void RunDays()
        {
            var sampleDays = new HashSet<int> { 1, 2, 3, 5, 7, 14, 21, 30 };
            for (int day = 0; day < _profile.Days; day++)
            {
                foreach (double hour in _profile.SessionStartHours)
                {
                    // The clock starts at install, i.e. the first session of day 1.
                    double start = day * Day + (hour - _profile.SessionStartHours[0]) * 3600d;
                    if (start > _wallSeconds)
                    {
                        // Offline income is credited at the moment the player returns.
                        double away = start - _wallSeconds;
                        _wallSeconds = start;
                        _sim.ApplyOfflineProgress(away);
                    }

                    double sessionSeconds = _profile.SessionMinutes * 60d;
                    for (int second = 0; second < sessionSeconds; second++)
                    {
                        PlaySecond(second < _profile.TapSecondsPerSession);
                    }
                }

                if (sampleDays.Contains(day + 1))
                {
                    Samples.Add(Snapshot("end of day " + (day + 1)));
                }
            }
        }

        /// <summary>Papers the bot tapped. It catches every paper that appears while it is playing.</summary>
        public int PapersCaught { get; private set; }

        public int StoryAnswered { get; private set; }

        public int RivalsStarted { get; private set; }

        public int RivalsBeaten { get; private set; }

        public int RivalsFaded { get; private set; }

        public int RivalsCountered { get; private set; }

        /// <summary>Play time the bot tries to beat a catch-up rival with skill before paying for a counter-launch.</summary>
        public const double CounterLaunchAfterSeconds = 300;

        /// <summary>Play seconds during which a rival event lowered Funding.</summary>
        public double RivalSeconds { get; private set; }

        /// <summary>Minigame runs the bot played.</summary>
        public int MinigamesPlayed { get; private set; }

        private double _nextMinigameAt;
        private double _rivalPlaySeconds;

        private void PlaySecond(bool tapping)
        {
            _sim.TryCollectPaper();
            PlayMinigameIfDue();
            for (var story = _sim.NextPendingStory; story != null; story = _sim.NextPendingStory)
            {
                _sim.AnswerStory(story, 0);
            }

            if (_sim.CurrentRival != null)
            {
                RivalSeconds += 1d;
                _rivalPlaySeconds += 1d;
                if (_rivalPlaySeconds >= CounterLaunchAfterSeconds)
                {
                    _sim.TryCounterLaunch();
                }
            }
            else
            {
                _rivalPlaySeconds = 0d;
            }

            int taps = tapping ? _profile.TapsPerSecond : 0;
            Bot.BuyGreedy(_sim, taps * _sim.ComputePerTap);

            for (int i = 0; i < taps; i++)
            {
                double before = _sim.State.LifetimeCompute;
                if (_sim.TryTap())
                {
                    _tapCompute += _sim.State.LifetimeCompute - before;
                }
            }

            _sim.Tick(1d);
            _wallSeconds += 1d;
            _activeSeconds += 1d;
        }

        private void PlayMinigameIfDue()
        {
            if (_profile.MinigameIntervalSeconds <= 0d || _activeSeconds < _nextMinigameAt || !_sim.IsFeatureUnlocked(Feature.TrainingTab))
            {
                return;
            }

            for (int i = 0; i < TrainingActivity.All.Count; i++)
            {
                var activity = TrainingActivity.All[(MinigamesPlayed + i) % TrainingActivity.All.Count];
                var domain = activity.OpenDomain(_sim);
                if (domain == null) continue;
                _sim.ApplyMinigameResult(domain, _profile.MinigameScore);
                MinigamesPlayed++;
                _nextMinigameAt = _activeSeconds + _profile.MinigameIntervalSeconds;
                break;
            }
        }

        private Sample Snapshot(string label)
        {
            double lifetime = Math.Max(_sim.State.LifetimeCompute, 1e-9);
            int hardware = 0;
            foreach (GeneratorDefinition generator in _sim.Content.Generators)
            {
                if (generator.Track == GeneratorTrack.Hardware)
                {
                    hardware += _sim.GetOwned(generator);
                }
            }

            return new Sample(
                label,
                _wallSeconds,
                _activeSeconds,
                _sim.Intelligence,
                _sim.CurrentEra,
                _sim.ComputePerSecond,
                _sim.State.LifetimeCompute,
                _tapCompute / lifetime,
                hardware,
                _sim.GetBalance(Currency.Research),
                _sim.State.PurchasedUpgrades.Count,
                _sim.ResearchPerSecond,
                _sim.FundingPerSecond);
        }
    }

    public readonly struct Milestone
    {
        public Milestone(string name, double wallSeconds, double activeSeconds)
        {
            Name = name;
            WallSeconds = wallSeconds;
            ActiveSeconds = activeSeconds;
        }

        public string Name { get; }

        public double WallSeconds { get; }

        public double ActiveSeconds { get; }
    }

    public readonly struct Sample
    {
        public Sample(string label, double wallSeconds, double activeSeconds, double intelligence, int era,
            double computePerSecond, double lifetimeCompute, double tapShare, int hardwareOwned, double research,
            int upgradesOwned, double researchPerSecond, double fundingPerSecond)
        {
            Label = label;
            WallSeconds = wallSeconds;
            ActiveSeconds = activeSeconds;
            Intelligence = intelligence;
            Era = era;
            ComputePerSecond = computePerSecond;
            LifetimeCompute = lifetimeCompute;
            TapShare = tapShare;
            HardwareOwned = hardwareOwned;
            Research = research;
            UpgradesOwned = upgradesOwned;
            ResearchPerSecond = researchPerSecond;
            FundingPerSecond = fundingPerSecond;
        }

        public double FundingPerSecond { get; }

        public int UpgradesOwned { get; }

        public double ResearchPerSecond { get; }

        public string Label { get; }

        public double WallSeconds { get; }

        public double ActiveSeconds { get; }

        public double Intelligence { get; }

        public int Era { get; }

        public double ComputePerSecond { get; }

        public double LifetimeCompute { get; }

        public double TapShare { get; }

        public int HardwareOwned { get; }

        public double Research { get; }
    }
}
