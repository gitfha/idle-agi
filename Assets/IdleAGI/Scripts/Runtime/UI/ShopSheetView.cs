using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The bottom sheet: buy-mode toggle plus the active tab's list. Upgrades sit above the
    /// generators: Compute-priced ones on the Hardware tab, Research-priced ones on the Research tab.
    /// </summary>
    public sealed class ShopSheetView
    {
        private const string ExpandedClass = "sheet--expanded";
        private const string SelectedModeClass = "buy-mode--selected";

        private readonly VisualElement _sheet;
        private readonly Label _title;
        private readonly Button _expand;
        private readonly ScrollView _list;
        private readonly Label _empty;
        private readonly Dictionary<BuyMode, Button> _modeButtons = new Dictionary<BuyMode, Button>();
        private readonly List<GeneratorRowView> _rows = new List<GeneratorRowView>();
        private readonly List<UpgradeRowView> _upgradeRows = new List<UpgradeRowView>();
        private ShopTab _tab;

        public ShopSheetView(VisualElement root, ContentCatalog content)
        {
            _sheet = root.Q<VisualElement>("sheet");
            _title = root.Q<Label>("sheet-title");
            _expand = root.Q<Button>("sheet-expand");
            _list = root.Q<ScrollView>("sheet-list");
            _expand.clicked += ToggleExpanded;

            BindMode(root, "buy-one", BuyMode.One);
            BindMode(root, "buy-ten", BuyMode.Ten);
            BindMode(root, "buy-max", BuyMode.Max);

            // Cheapest first, so the next affordable upgrade is always at the top.
            var upgrades = new List<UpgradeDefinition>(content.Upgrades);
            upgrades.Sort((a, b) => a.Cost.CompareTo(b.Cost));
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
            _empty.AddToClassList("sheet__empty");
            _list.Add(_empty);
        }

        public event Action<GeneratorDefinition> BuyRequested;

        public event Action<BuyMode> BuyModeChanged;

        public event Action<UpgradeDefinition> UpgradeRequested;

        public event Action<UpgradeRowView> UpgradeLongPressed;

        public event Action<GeneratorRowView> RowLongPressed;

        public event Action RowLongPressReleased;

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

        public void ShowTab(ShopTab tab)
        {
            _tab = tab;
            _title.text = tab.ToString();
            _list.scrollOffset = UnityEngine.Vector2.zero;

            GeneratorTrack? track = TrackFor(tab);
            foreach (GeneratorRowView row in _rows)
            {
                row.SetVisible(track.HasValue && row.Generator.Track == track.Value);
            }

            _empty.text = ComingSoonText(tab);
            _empty.style.display = track.HasValue ? DisplayStyle.None : DisplayStyle.Flex;
        }

        public void Render(GameSimulation sim, BuyMode mode, bool scientific)
        {
            foreach (KeyValuePair<BuyMode, Button> pair in _modeButtons)
            {
                pair.Value.EnableInClassList(SelectedModeClass, pair.Key == mode);
            }

            GeneratorTrack? track = TrackFor(_tab);
            Currency? upgradeCurrency = UpgradeCurrencyFor(_tab);
            foreach (UpgradeRowView row in _upgradeRows)
            {
                bool visible = upgradeCurrency.HasValue
                    && row.Upgrade.CostCurrency == upgradeCurrency.Value
                    && sim.IsUpgradeAvailable(row.Upgrade);
                row.SetVisible(visible);
                if (visible)
                {
                    row.Render(UpgradeRowState.Create(sim, row.Upgrade, scientific));
                }
            }

            if (!track.HasValue)
            {
                return;
            }

            foreach (GeneratorRowView row in _rows)
            {
                if (row.Generator.Track == track.Value)
                {
                    row.Render(GeneratorRowState.Create(sim, row.Generator, mode, scientific));
                }
            }
        }

        private static GeneratorTrack? TrackFor(ShopTab tab)
        {
            switch (tab)
            {
                case ShopTab.Hardware:
                    return GeneratorTrack.Hardware;
                case ShopTab.Research:
                    return GeneratorTrack.Researcher;
                default:
                    return null;
            }
        }

        private static Currency? UpgradeCurrencyFor(ShopTab tab)
        {
            switch (tab)
            {
                case ShopTab.Hardware:
                    return Currency.Compute;
                case ShopTab.Research:
                    return Currency.Research;
                default:
                    return null;
            }
        }

        private static string ComingSoonText(ShopTab tab)
        {
            switch (tab)
            {
                case ShopTab.Safety:
                    return "Safety research opens in the Assistant Era.";
                case ShopTab.Lab:
                    return "Lab upgrades and prestige arrive later.";
                case ShopTab.Archive:
                    return "Breakthroughs you discover will be collected here.";
                default:
                    return string.Empty;
            }
        }

        private void BindMode(VisualElement root, string name, BuyMode mode)
        {
            Button button = root.Q<Button>(name);
            button.clicked += () => BuyModeChanged?.Invoke(mode);
            _modeButtons.Add(mode, button);
        }

        private void ToggleExpanded()
        {
            _sheet.ToggleInClassList(ExpandedClass);
            _expand.text = _sheet.ClassListContains(ExpandedClass) ? "LESS" : "MORE";
        }
    }
}
