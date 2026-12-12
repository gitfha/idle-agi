using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The Upgrades tab: Compute / Research / Safety sections, buy modes, a wallet line and the list.
    /// One-time upgrades sit above the generators, cheapest first.
    /// </summary>
    public sealed class UpgradesView
    {
        private const string SelectedSectionClass = "section--selected";
        private const string SelectedModeClass = "buy-mode--selected";

        private readonly ScrollView _list;
        private readonly Label _empty;
        private readonly Label _walletFunding;
        private readonly Label _walletCompute;
        private readonly Label _walletResearch;
        private readonly Dictionary<BuyMode, Button> _modeButtons = new Dictionary<BuyMode, Button>();
        private readonly Dictionary<UpgradeSection, Button> _sectionButtons = new Dictionary<UpgradeSection, Button>();
        private readonly Dictionary<UpgradeSection, VisualElement> _sectionBadges = new Dictionary<UpgradeSection, VisualElement>();
        private readonly Dictionary<UpgradeSection, string> _sectionTitles = new Dictionary<UpgradeSection, string>();
        private readonly Dictionary<UpgradeSection, FeatureState> _sectionStates = new Dictionary<UpgradeSection, FeatureState>();
        private readonly VisualElement _buyModes;
        private readonly List<GeneratorRowView> _rows = new List<GeneratorRowView>();
        private readonly List<UpgradeRowView> _upgradeRows = new List<UpgradeRowView>();
        private UpgradeSection _section;

        public UpgradesView(VisualElement root, ContentCatalog content)
        {
            _list = root.Q<ScrollView>("upgrades-list");
            _buyModes = root.Q<VisualElement>(className: "buy-modes");
            _walletFunding = root.Q<Label>("wallet-funding");
            _walletCompute = root.Q<Label>("wallet-compute");
            _walletResearch = root.Q<Label>("wallet-research");

            BindMode(root, "buy-one", BuyMode.One);
            BindMode(root, "buy-ten", BuyMode.Ten);
            BindMode(root, "buy-max", BuyMode.Max);
            BindSection(root, "section-compute", UpgradeSection.Compute);
            BindSection(root, "section-research", UpgradeSection.Research);
            BindSection(root, "section-safety", UpgradeSection.Safety);

            // The next breakthrough on top, then cheapest first, so the next affordable upgrade is near the top.
            var upgrades = new List<UpgradeDefinition>(content.Upgrades);
            upgrades.Sort((a, b) => a.IsBreakthrough != b.IsBreakthrough ? (a.IsBreakthrough ? -1 : 1) : a.Cost.CompareTo(b.Cost));
            foreach (UpgradeDefinition upgrade in upgrades)
            {
                var row = new UpgradeRowView(upgrade);
                row.BuyClicked += u => UpgradeRequested?.Invoke(u);
                row.LongPressed += r => UpgradeLongPressed?.Invoke(r);
                row.LongPressReleased += () => RowLongPressReleased?.Invoke();
                row.SetVisible(false);
                _upgradeRows.Add(row);
                _list.Add(row.Root);
            }

            foreach (GeneratorDefinition generator in content.Generators)
            {
                var row = new GeneratorRowView(generator);
                row.BuyClicked += g => BuyRequested?.Invoke(g);
                row.LongPressed += r => RowLongPressed?.Invoke(r);
                row.LongPressReleased += () => RowLongPressReleased?.Invoke();
                _rows.Add(row);
                _list.Add(row.Root);
            }

            _empty = new Label();
            _empty.AddToClassList("list__empty");
            _list.Add(_empty);

            ShowSection(UpgradeSection.Compute);
        }

        public event Action<GeneratorDefinition> BuyRequested;

        public event Action<BuyMode> BuyModeChanged;

        public event Action<UpgradeDefinition> UpgradeRequested;

        public event Action<UpgradeRowView> UpgradeLongPressed;

        public event Action<GeneratorRowView> RowLongPressed;

        public event Action RowLongPressReleased;

        /// <summary>Raised when the player switches section, so the presenter can hide tooltips.</summary>
        public event Action SectionChanged;

        /// <summary>A "???" section was tapped: the presenter shows when it opens.</summary>
        public event Action<UpgradeSection> TeaserTapped;

        public UpgradeSection Section => _section;

        /// <summary>Hides, teases or opens a section button.</summary>
        public void SetSectionState(UpgradeSection section, FeatureState state)
        {
            if (_sectionStates.TryGetValue(section, out FeatureState current) && current == state)
            {
                return;
            }

            _sectionStates[section] = state;
            Button button = _sectionButtons[section];
            button.style.display = state == FeatureState.Hidden ? DisplayStyle.None : DisplayStyle.Flex;
            button.EnableInClassList("section--teased", state == FeatureState.Teased);
            button.text = state == FeatureState.Teased ? FeatureTeaser.Label : _language.Get(button.name, _sectionTitles[section]);
        }

        public void SetBulkBuyVisible(bool visible)
        {
            _buyModes.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Flash(GeneratorDefinition generator)
        {
            foreach (GeneratorRowView row in _rows)
            {
                if (row.Generator == generator)
                {
                    row.Flash();
                }
            }
        }

        public void ShowSection(UpgradeSection section)
        {
            _section = section;
            _list.scrollOffset = UnityEngine.Vector2.zero;

            foreach (KeyValuePair<UpgradeSection, Button> pair in _sectionButtons)
            {
                pair.Value.EnableInClassList(SelectedSectionClass, pair.Key == section);
            }

            foreach (GeneratorRowView row in _rows)
            {
                row.SetVisible(UpgradeSections.SectionOf(row.Generator) == section);
            }

            bool comingSoon = section == UpgradeSection.Safety;
            _empty.text = comingSoon ? "Safety research opens in the Assistant Era." : string.Empty;
            _empty.style.display = comingSoon ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Render(GameSimulation sim, BuyMode mode, bool scientific)
        {
            foreach (KeyValuePair<BuyMode, Button> pair in _modeButtons)
            {
                pair.Value.EnableInClassList(SelectedModeClass, pair.Key == mode);
            }

            foreach (KeyValuePair<UpgradeSection, VisualElement> pair in _sectionBadges)
            {
                pair.Value.EnableInClassList("hidden", !UpgradeSections.HasAffordable(sim, pair.Key));
            }

            _walletFunding.text = CurrencyFormatter.Format(Currency.Funding, sim.State.Funding, scientific);
            _walletCompute.text = CurrencyFormatter.Format(Currency.Compute, sim.State.Compute, scientific);
            _walletResearch.text = CurrencyFormatter.Format(Currency.Research, sim.State.Research, scientific);

            foreach (UpgradeRowView row in _upgradeRows)
            {
                bool visible = UpgradeSections.SectionOf(row.Upgrade) == _section && sim.IsUpgradeAvailable(row.Upgrade);
                row.SetVisible(visible);
                if (visible)
                {
                    row.Render(UpgradeRowState.Create(sim, row.Upgrade, scientific, _language));
                }
            }

            foreach (GeneratorRowView row in _rows)
            {
                if (UpgradeSections.SectionOf(row.Generator) == _section)
                {
                    row.Render(GeneratorRowState.Create(sim, row.Generator, mode, scientific, _language));
                }
            }
        }

        private GameText _language = GameText.English;

        public void UpdateTitles(GameText text)
        {
            _language = text;
            foreach (var pair in _sectionButtons)
            {
                if (_sectionStates.TryGetValue(pair.Key, out FeatureState state) && state == FeatureState.Teased) continue;
                pair.Value.text = text.Get(pair.Value.name, _sectionTitles[pair.Key]);
            }
        }

        private void BindMode(VisualElement root, string name, BuyMode mode)
        {
            Button button = root.Q<Button>(name);
            button.clicked += () => BuyModeChanged?.Invoke(mode);
            _modeButtons.Add(mode, button);
        }

        private void BindSection(VisualElement root, string name, UpgradeSection section)
        {
            Button button = root.Q<Button>(name);
            button.clicked += () =>
            {
                if (_sectionStates.TryGetValue(section, out FeatureState state) && state != FeatureState.Unlocked)
                {
                    TeaserTapped?.Invoke(section);
                    return;
                }

                ShowSection(section);
                SectionChanged?.Invoke();
            };
            _sectionButtons.Add(section, button);
            _sectionTitles.Add(section, button.text);
            _sectionBadges.Add(section, root.Q<VisualElement>("badge-" + name));
        }
    }
}
