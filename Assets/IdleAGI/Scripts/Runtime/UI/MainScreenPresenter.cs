using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Minigames;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Runtime.Feedback;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Connects the views to the game. Views never talk to each other; they report player intent
    /// here, the presenter calls the simulation, then redraws. Feedback (effects, sound, haptics)
    /// reacts to simulation events, so it also fires for purchases the player did not make
    /// (the model's auto-buy, later).
    /// </summary>
    public sealed class MainScreenPresenter
    {
        private readonly GameBootstrap _game;
        private readonly UiPreferences _preferences;
        private readonly SfxPlayer _sfx;
        private readonly Haptics _haptics;

        private readonly HeaderView _header;
        private readonly ModelView _model;
        private readonly IntelligenceView _intelligence;
        private readonly UpgradesView _upgrades;
        private readonly BenchmarksView _benchmarks;
        private readonly TabBarView _tabs;
        private readonly OfflinePopupView _offlinePopup;
        private readonly MenuPopupView _menu;
        private readonly FxLayer _fx;
        private readonly TooltipView _tooltip;
        private readonly ToastView _toast;
        private readonly PaperView _paper;
        private readonly BuffChipsView _buffChips;
        private readonly TrainingView _training;
        private readonly MinigameView _minigame;
        private readonly StoryPopupView _storyPopup;
        private readonly RivalPopupView _rivalPopup;
        private readonly EurekaView _eureka;
        private readonly ArchiveView _archive;
        private DomainDefinition _playingDomain;
        private readonly IRandomSource _minigameRandom = new SystemRandomSource();

        private GameSimulation _attached;
        private GameText _language;
        private double _lastLifetime;
        private Vector2 _lastPaperTap;

        public MainScreenPresenter(GameBootstrap game, VisualElement root, UiPreferences preferences, SfxPlayer sfx, Haptics haptics)
        {
            _game = game;
            _preferences = preferences;
            _sfx = sfx;
            _haptics = haptics;
            _sfx.Enabled = preferences.Sound;
            _haptics.Enabled = preferences.Haptics;

            _header = new HeaderView(root);
            _model = new ModelView(root);
            _intelligence = new IntelligenceView(root);
            _upgrades = new UpgradesView(root, game.Simulation.Content);
            _benchmarks = new BenchmarksView(root, game.Simulation.Content);
            _tabs = new TabBarView(root);
            _offlinePopup = new OfflinePopupView(root);
            _menu = new MenuPopupView(root);
            _fx = new FxLayer(root.Q<VisualElement>("fx-layer"));
            _tooltip = new TooltipView(root);
            _toast = new ToastView(root);
            _paper = new PaperView(root);
            _buffChips = new BuffChipsView(root);
            _training = new TrainingView(root, game.Simulation.Content);
            _minigame = new MinigameView(root);
            _storyPopup = new StoryPopupView(root);
            _rivalPopup = new RivalPopupView(root);
            _eureka = new EurekaView(root);
            _archive = new ArchiveView(root);

            void SetLanguage()
            {
                _language = preferences.ResolveLanguage();
                InterfaceLabels.Apply(root, _language);
                _tabs.UpdateTitles(_language);
                _upgrades.UpdateTitles(_language);
                _menu.SelectLanguage(preferences.Language, _language);
                _menu.SetRivalMode(preferences.RivalMode == RivalMode.CatchUp);
            }

            SetLanguage();
            _menu.LanguageChanged += code =>
            {
                preferences.Language = code;
                SetLanguage();
                Refresh();
            };
            _model.Tapped += OnModelTapped;
            _paper.Tapped += OnPaperTapped;
            _upgrades.BuyRequested += OnBuyRequested;
            _upgrades.BuyModeChanged += OnBuyModeChanged;
            _upgrades.RowLongPressed += OnRowLongPressed;
            _upgrades.UpgradeRequested += OnUpgradeRequested;
            _upgrades.UpgradeLongPressed += OnUpgradeLongPressed;
            _upgrades.RowLongPressReleased += _tooltip.Hide;
            _upgrades.SectionChanged += OnSectionChanged;
            _upgrades.TeaserTapped += section => ShowTeaserHint(FeatureOf(section));
            _intelligence.DetailsRequested += OnIntelligenceDetails;
            _intelligence.DetailsReleased += _tooltip.Hide;
            _training.ActivityChanged += Refresh;
            _training.PlayRequested += OnPlayMinigame;
            _training.FocusChanged += OnFocusChanged;
            _minigame.Picked += OnMinigamePicked;
            _minigame.Finished += OnMinigameFinished;
            _tabs.TabSelected += OnTabSelected;
            _tabs.TeaserTapped += tab => ShowTeaserHint(FeatureOf(tab));
            _header.MenuRequested += () =>
            {
                _menu.SetRivalMode(_preferences.RivalMode == RivalMode.CatchUp);
                _menu.Show(_preferences);
            };
            _header.InboxRequested += OpenInbox;
            _storyPopup.ChoicePicked += OnStoryChoice;
            _rivalPopup.TrainingRequested += () =>
            {
                if (Sim.IsFeatureUnlocked(Feature.TrainingTab))
                {
                    OnTabSelected(MainTab.Training);
                }
            };
            _rivalPopup.CounterLaunchRequested += () =>
            {
                if (Sim.TryCounterLaunch())
                {
                    _sfx.Play(Sfx.Purchase);
                    _haptics.Play(HapticStrength.Medium);
                }
            };
            _buffChips.RivalTapped += ShowRivalPopup;
            _menu.DevStartRival += () =>
            {
                _menu.Hide();
                if (!Sim.StartRivalNow())
                {
                    _toast.Enqueue("No rival event: one is running or no domain is open.");
                }
            };
            _menu.DevToggleRivalMode += () =>
            {
                _preferences.RivalMode = _preferences.RivalMode == RivalMode.CatchUp ? RivalMode.Debuff : RivalMode.CatchUp;
                Sim.Balance.RivalMode = _preferences.RivalMode;
                _menu.SetRivalMode(_preferences.RivalMode == RivalMode.CatchUp);
            };
            _offlinePopup.Collected += OnOfflineCollected;
            _menu.ScientificChanged += OnScientificChanged;
            _menu.SoundChanged += OnSoundChanged;
            _menu.HapticsChanged += OnHapticsChanged;
            _menu.DevGrantCompute += OnDevGrantCompute;
            _menu.DevSimulateAway += OnDevSimulateAway;
            _menu.DevSpawnPaper += () =>
            {
                Sim.SpawnPaperNow();
                _menu.Hide();
            };
            _menu.DevReset += OnDevReset;
            _game.SimulationChanged += AttachToSimulation;

            AttachToSimulation();
            OnTabSelected(MainTab.Lab);
        }

        public void Dispose()
        {
            _model.Dispose();
            _intelligence.Dispose();
        }

        private GameSimulation Sim => _game.Simulation;

        /// <summary>Called every frame for animations.</summary>
        public void Tick(float deltaTime)
        {
            if (_tabs.Current == MainTab.Lab) _model.Tick(deltaTime);
            if (_tabs.Current == MainTab.Benchmarks) _benchmarks.Tick(deltaTime);
            _fx.Update(deltaTime);
            CheckMilestones();
            _toast.Update(deltaTime);
            _paper.Update(Sim.CurrentPaper, deltaTime);
            _minigame.Update(deltaTime);
        }

        /// <summary>Redraws all numbers. Called 10x per second and right after player actions.</summary>
        public void Refresh()
        {
            bool scientific = _preferences.Scientific;
            _header.Render(Sim, _language);
            _buffChips.Render(Sim);
            ApplyFeatureStates();
            _tabs.SetUpgradesBadge(Sim.IsFeatureUnlocked(Feature.UpgradesTab) && UpgradeSections.HasAnyAffordable(Sim));

            // Only the visible page is redrawn: hidden pages catch up when their tab opens.
            switch (_tabs.Current)
            {
                case MainTab.Lab:
                    _model.Render(Sim, scientific, _language);
                    _intelligence.Render(Sim, scientific, _language);
                    break;
                case MainTab.Upgrades:
                    _upgrades.Render(Sim, EffectiveBuyMode, scientific);
                    break;
                case MainTab.Benchmarks:
                    _benchmarks.Render(Sim, scientific);
                    break;
                case MainTab.Training:
                    _training.Render(Sim);
                    break;
                case MainTab.Archive:
                    _archive.Render(Sim, scientific, _language);
                    break;
            }

            if (_game.PendingOfflineReport.HasValue)
            {
                _offlinePopup.Show(_game.PendingOfflineReport.Value, scientific, _language);
            }
        }

        // Offline progress raises events that refresh the UI before the report exists.
        // Check once after the simulation has finished, outside those event handlers.
        private void CheckMilestones()
        {
            double lifetime = Sim.State.LifetimeCompute;
            // The return popup covers offline crossings. Active gains since then still count.
            double baseline = _game.PendingOfflineReport.HasValue
                ? System.Math.Max(_lastLifetime, _game.PendingOfflineReport.Value.LifetimeAfter)
                : _lastLifetime;
            if (lifetime == _lastLifetime) return;
            _lastLifetime = lifetime;
            string milestone = ComputeMilestones.Summary(baseline, lifetime, _preferences.Scientific, _language);
            if (milestone.Length > 0) _toast.Enqueue(milestone);
        }

        private void AttachToSimulation()
        {
            _lastLifetime = Sim.State.LifetimeCompute;
            if (_attached != null)
            {
                _attached.Purchased -= OnPurchased;
                _attached.EraReached -= OnEraReached;
                _attached.UpgradePurchased -= OnUpgradePurchased;
                _attached.FeatureUnlocked -= OnFeatureUnlocked;
                _attached.BenchmarkSaturated -= OnBenchmarkSaturated;
                _attached.PaperSpawned -= OnPaperSpawned;
                _attached.PaperCollected -= OnPaperCollected;
                _attached.StoryArrived -= OnStoryArrived;
                _attached.RivalStarted -= OnRivalStarted;
                _attached.RivalEnded -= OnRivalEnded;
                _paper.Hide();
                _minigame.Hide();
                _storyPopup.Hide();
                _rivalPopup.Hide();
                _eureka.Hide();

                // A different simulation (e.g. after a reset) may have fewer features open.
                _upgrades.ShowSection(UpgradeSection.Compute);
                OnTabSelected(MainTab.Lab);
                _benchmarks.ResetHistory();
                _toast.Clear();
                _archive.Reset();
            }

            _attached = Sim;
            _attached.Purchased += OnPurchased;
            _attached.EraReached += OnEraReached;
            _attached.UpgradePurchased += OnUpgradePurchased;
            _attached.FeatureUnlocked += OnFeatureUnlocked;
            _attached.BenchmarkSaturated += OnBenchmarkSaturated;
            _attached.PaperSpawned += OnPaperSpawned;
            _attached.PaperCollected += OnPaperCollected;
            _attached.StoryArrived += OnStoryArrived;
            _attached.RivalStarted += OnRivalStarted;
            _attached.RivalEnded += OnRivalEnded;
            _attached.Balance.RivalMode = _preferences.RivalMode;
        }

        private void OnModelTapped(Vector2 panelPosition)
        {
            if (!Sim.TryTap())
            {
                return;
            }

            Vector2 local = _fx.ToLocal(panelPosition);
            _fx.Burst(local);
            _fx.FloatText(local, "+" + CurrencyFormatter.Format(Currency.Compute, Sim.ComputePerTap, _preferences.Scientific));
            _model.Pulse();
            _intelligence.Punch();
            _sfx.Play(Sfx.Tap);
            _haptics.Play(HapticStrength.Light);
            Refresh();
        }

        private void OnBuyRequested(GeneratorDefinition generator)
        {
            int amount = Sim.ResolveBuyAmount(generator, EffectiveBuyMode);
            Sim.TryBuy(generator, amount);
        }

        private void OnPurchased(GeneratorDefinition generator, int amount)
        {
            _upgrades.Flash(generator);
            _sfx.Play(Sfx.Purchase);
            _haptics.Play(HapticStrength.Medium);
            Refresh();
        }

        /// <summary>x10 and Max only once bulk buying has opened.</summary>
        private BuyMode EffectiveBuyMode => Sim.IsFeatureUnlocked(Feature.BulkBuy) ? _preferences.BuyMode : BuyMode.One;

        private static Feature? FeatureOf(MainTab tab)
        {
            switch (tab)
            {
                case MainTab.Upgrades:
                    return Feature.UpgradesTab;
                case MainTab.Benchmarks:
                    return Feature.BenchmarksTab;
                case MainTab.Training:
                    return Feature.TrainingTab;
                case MainTab.Archive:
                    return Feature.ArchiveTab;
                default:
                    return null;
            }
        }

        private static Feature? FeatureOf(UpgradeSection section)
        {
            return UpgradeSections.FeatureOf(section);
        }

        private FeatureState StateOf(Feature? feature)
        {
            return feature.HasValue ? Sim.GetFeatureState(feature.Value) : FeatureState.Unlocked;
        }

        private void ApplyFeatureStates()
        {
            foreach (MainTab tab in new[] { MainTab.Upgrades, MainTab.Benchmarks, MainTab.Training, MainTab.Archive })
            {
                _tabs.SetState(tab, StateOf(FeatureOf(tab)));
            }

            _upgrades.SetSectionState(UpgradeSection.Research, StateOf(FeatureOf(UpgradeSection.Research)));
            _upgrades.SetSectionState(UpgradeSection.Safety, StateOf(FeatureOf(UpgradeSection.Safety)));
            _upgrades.SetBulkBuyVisible(Sim.IsFeatureUnlocked(Feature.BulkBuy));
        }

        private void ShowTeaserHint(Feature? feature)
        {
            FeatureDefinition definition = feature.HasValue ? Sim.GetFeatureDefinition(feature.Value) : null;
            if (definition != null)
            {
                _toast.Enqueue(FeatureTeaser.Hint(Sim, definition, _language));
            }
        }

        private void OnPlayMinigame(TrainingActivity activity)
        {
            if (_minigame.IsOpen) return;
            _playingDomain = activity.OpenDomain(Sim);
            if (_playingDomain == null) return;

            var game = new PreferenceGame(activity.Items, _minigameRandom, Sim.Balance.MinigameRounds, Sim.Balance.MinigameSecondsPerRound);
            _minigame.Show(game, activity.Title);
            _sfx.Play(Sfx.Purchase);
        }

        private void OnMinigamePicked(bool correct)
        {
            _sfx.Play(correct ? Sfx.Purchase : Sfx.Tap);
            _haptics.Play(correct ? HapticStrength.Light : HapticStrength.Medium);
        }

        private void OnMinigameFinished(PreferenceGame game)
        {
            DomainDefinition domain = _playingDomain;
            MinigameReward reward = Sim.ApplyMinigameResult(domain, game.Score);
            _minigame.ShowResult(TrainingText.Result(game.Correct, game.Rounds, reward, domain));
            _sfx.Play(Sfx.Upgrade);
            _haptics.Play(HapticStrength.Heavy);
            Refresh();
        }

        private void OnFocusChanged(DomainDefinition domain, int delta)
        {
            Sim.SetFocusWeight(domain, Sim.GetFocusWeight(domain) + delta);
            _sfx.Play(Sfx.Tap);
            Refresh();
        }

        private void OnStoryArrived(StoryEventDefinition story)
        {
            _toast.Enqueue(StoryText.Arrived(story) + ". Open the inbox at the top.");
            _sfx.Play(Sfx.Purchase);
            _haptics.Play(HapticStrength.Light);
        }

        private void OpenInbox()
        {
            StoryEventDefinition next = Sim.NextPendingStory;
            if (next != null)
            {
                _storyPopup.Show(Sim, next, _preferences.Scientific);
            }
        }

        private void OnStoryChoice(StoryEventDefinition story, int choiceIndex)
        {
            // Describe the effects before they apply: income rates can change with them.
            string effects = StoryText.Effects(Sim, story.Choices[choiceIndex], _preferences.Scientific);
            if (!Sim.AnswerStory(story, choiceIndex))
            {
                _storyPopup.Hide();
                return;
            }

            string reply = story.Choices[choiceIndex].Reply;
            _toast.Enqueue(string.IsNullOrEmpty(effects) ? reply : reply + " " + effects);
            _sfx.Play(Sfx.Upgrade);
            _haptics.Play(HapticStrength.Medium);

            StoryEventDefinition next = Sim.NextPendingStory;
            if (next != null)
            {
                _storyPopup.Show(Sim, next, _preferences.Scientific);
            }
            else
            {
                _storyPopup.Hide();
            }

            Refresh();
        }

        private void OnRivalStarted(Core.State.RivalChallenge rival)
        {
            _sfx.Play(Sfx.Purchase);
            _haptics.Play(HapticStrength.Medium);

            // Never cover a running minigame: its clock keeps going.
            if (_minigame.IsOpen)
            {
                _toast.Enqueue(StoryText.RivalTitle(rival) + ". " + StoryText.RivalBody(Sim, rival));
            }
            else
            {
                ShowRivalPopup();
            }

            Refresh();
        }

        private void ShowRivalPopup()
        {
            if (Sim.CurrentRival != null)
            {
                _rivalPopup.Show(Sim, Sim.CurrentRival, Sim.IsFeatureUnlocked(Feature.TrainingTab), _preferences.Scientific);
            }
        }

        private void OnRivalEnded(Core.State.RivalChallenge rival, RivalOutcome outcome)
        {
            _rivalPopup.Hide();
            _toast.Enqueue(StoryText.RivalEnded(Sim, rival, outcome));
            if (outcome == RivalOutcome.Beaten)
            {
                _sfx.Play(Sfx.Upgrade);
                _haptics.Play(HapticStrength.Heavy);
            }

            Refresh();
        }

        private void OnPaperSpawned()
        {
            _paper.Show();
            _sfx.Play(Sfx.Purchase);
            _haptics.Play(HapticStrength.Light);
        }

        private void OnPaperTapped(Vector2 panelPosition)
        {
            _lastPaperTap = panelPosition;
            Sim.TryCollectPaper();
        }

        private void OnPaperCollected(PaperResult result)
        {
            _paper.Hide();
            _fx.Burst(_fx.ToLocal(_lastPaperTap));
            _toast.Enqueue(PaperText.Describe(result, _preferences.Scientific));
            _sfx.Play(Sfx.Upgrade);
            _haptics.Play(HapticStrength.Heavy);
            Refresh();
        }

        private void OnBenchmarkSaturated(DomainDefinition domain, BenchmarkDefinition benchmark)
        {
            _toast.Enqueue("Benchmark saturated: " + benchmark.DisplayName + " (" + domain.DisplayName + ")");
            _sfx.Play(Sfx.Upgrade);
            _haptics.Play(HapticStrength.Medium);
        }

        private void OnFeatureUnlocked(FeatureDefinition feature)
        {
            // The era banner and Eureka card already introduce these unlocks.
            if (feature.Feature == Feature.BenchmarksTab || feature.Feature == Feature.PaperDrops ||
                feature.Feature == Feature.ArchiveTab || feature.Feature == Feature.TrainingTab)
            {
                Refresh();
                return;
            }
            _toast.Enqueue(_language.Get("intro." + feature.Feature, feature.Intro));
            _sfx.Play(Sfx.Upgrade);
            _haptics.Play(HapticStrength.Medium);
            Refresh();
        }

        private void OnUpgradeRequested(UpgradeDefinition upgrade)
        {
            Sim.TryBuyUpgrade(upgrade);
        }

        private void OnUpgradePurchased(UpgradeDefinition upgrade)
        {
            _tooltip.Hide();
            if (upgrade.IsBreakthrough)
            {
                _eureka.Show(Sim.Content, upgrade, _language);
                _sfx.Play(Sfx.EraReached);
                _haptics.Play(HapticStrength.Heavy);
            }
            else
            {
                _toast.Enqueue(_language.Get(upgrade.Id, upgrade.DisplayName) + " · " + UpgradeRowState.DescribeEffects(Sim.Content, upgrade, _language));
                _sfx.Play(Sfx.Upgrade);
                _haptics.Play(HapticStrength.Medium);
            }

            Refresh();
        }

        private void OnUpgradeLongPressed(UpgradeRowView row)
        {
            UpgradeDefinition upgrade = row.Upgrade;
            string body = _language.Get(upgrade.Id + ".text", upgrade.Concept) + "\n" + UpgradeRowState.DescribeEffects(Sim.Content, upgrade, _language);
            double gain = Sim.ComputePerSecondWith(upgrade) - Sim.ComputePerSecond;
            if (gain > 0d)
            {
                body += " (+" + CurrencyFormatter.FormatRate(Currency.Compute, gain, _preferences.Scientific) + ")";
            }

            _tooltip.Show(row.Root, _language.Get(upgrade.Id, upgrade.DisplayName), body);
        }

        private void OnEraReached(int era)
        {
            string hint = era == 1 ? _language.Pick(" · Benchmarks open. Tap floating papers for boosts.", " · Tests verfügbar. Tippe auf schwebende Studien für Boni.")
                : era == 2 ? _language.Pick(" · Training open. Choose a focus or play a minigame.", " · Training verfügbar. Wähle einen Fokus oder spiele ein Minispiel.") : "";
            _toast.Enqueue(_language.Pick("New era: ", "Neue Ära: ") + _language.Era(Sim.Content.Eras[era]) + hint);
            _sfx.Play(Sfx.EraReached);
            _haptics.Play(HapticStrength.Heavy);
            Refresh();
        }

        private void OnRowLongPressed(GeneratorRowView row)
        {
            if (row.IsLocked)
            {
                return;
            }

            GeneratorDefinition generator = row.Generator;
            double each = generator.BaseOutputPerSecond * Sim.Modifiers.ForGenerator(generator);
            string output = CurrencyFormatter.FormatRate(generator.Produces, each, _preferences.Scientific);
            _tooltip.Show(row.Root, _language.Get(generator.Id, generator.DisplayName), _language.Get(generator.Id + ".flavor", generator.Flavor) + "\n" + output + _language.Pick(" each", " pro Stück"));
        }

        private void OnIntelligenceDetails(VisualElement anchor)
        {
            IntelligenceProgress progress = IntelligenceProgress.Create(Sim, _preferences.Scientific, _language);
            _tooltip.Show(anchor, _language.Pick("Intelligence ", "Intelligenz ") + progress.Value, progress.NextEraLabel + "\n" + progress.NextPointLabel + "\n" + progress.Explainer);
        }

        private void OnBuyModeChanged(BuyMode mode)
        {
            _preferences.BuyMode = mode;
            Refresh();
        }

        private void OnTabSelected(MainTab tab)
        {
            _tooltip.Hide();
            if (_tabs.Current == MainTab.Benchmarks && tab != MainTab.Benchmarks) _benchmarks.Remember();
            _tabs.Select(tab);
            Refresh();
        }

        private void OnSectionChanged()
        {
            _tooltip.Hide();
            Refresh();
        }

        private void OnOfflineCollected()
        {
            CheckMilestones();
            _game.PendingOfflineReport = null;
            _offlinePopup.Hide();
        }

        private void OnScientificChanged(bool scientific)
        {
            _preferences.Scientific = scientific;
            Refresh();
        }

        private void OnSoundChanged(bool enabled)
        {
            _preferences.Sound = enabled;
            _sfx.Enabled = enabled;
        }

        private void OnHapticsChanged(bool enabled)
        {
            _preferences.Haptics = enabled;
            _haptics.Enabled = enabled;
        }

        private void OnDevGrantCompute()
        {
            Sim.Grant(Currency.Compute, Sim.State.Compute * 9d + 1000d);
            Sim.Grant(Currency.Funding, Sim.State.Funding * 9d + 1000d);
            Refresh();
        }

        private void OnDevSimulateAway()
        {
            _game.PendingOfflineReport = Sim.ApplyOfflineProgress(3600d);
            _menu.Hide();
            Refresh();
        }

        private void OnDevReset()
        {
            _game.ResetProgress();
            _menu.Hide();
            _offlinePopup.Hide();
            Refresh();
        }
    }
}
