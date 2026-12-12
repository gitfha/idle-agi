using System;
using System.Collections.Generic;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The bottom tab bar. Shows one page at a time and a dot on Upgrades when something is affordable.
    /// Tabs that are not open yet are hidden, or shown as "???" when they are the next to open.
    /// </summary>
    public sealed class TabBarView
    {
        private const string SelectedClass = "tab--selected";
        private const string TeasedClass = "tab--teased";

        private readonly Dictionary<MainTab, Button> _buttons = new Dictionary<MainTab, Button>();
        private readonly Dictionary<MainTab, VisualElement> _pages = new Dictionary<MainTab, VisualElement>();
        private readonly Dictionary<MainTab, string> _titles = new Dictionary<MainTab, string>();
        private readonly Dictionary<MainTab, FeatureState> _states = new Dictionary<MainTab, FeatureState>();
        private readonly VisualElement _upgradesBadge;

        public TabBarView(VisualElement root)
        {
            Bind(root, MainTab.Lab, "tab-lab", "page-lab");
            Bind(root, MainTab.Upgrades, "tab-upgrades", "page-upgrades");
            Bind(root, MainTab.Benchmarks, "tab-benchmarks", "page-benchmarks");
            Bind(root, MainTab.Training, "tab-training", "page-training");
            Bind(root, MainTab.Archive, "tab-archive", "page-archive");
            _upgradesBadge = root.Q<VisualElement>("badge-upgrades");
        }

        public event Action<MainTab> TabSelected;

        /// <summary>A "???" tab was tapped: the presenter shows when it opens.</summary>
        public event Action<MainTab> TeaserTapped;

        public MainTab Current { get; private set; }

        public void Select(MainTab tab)
        {
            Current = tab;
            foreach (KeyValuePair<MainTab, Button> pair in _buttons)
            {
                pair.Value.EnableInClassList(SelectedClass, pair.Key == tab);
            }

            foreach (KeyValuePair<MainTab, VisualElement> pair in _pages)
            {
                pair.Value.EnableInClassList("hidden", pair.Key != tab);
            }
        }

        public void SetState(MainTab tab, FeatureState state)
        {
            if (_states.TryGetValue(tab, out FeatureState current) && current == state)
            {
                return;
            }

            _states[tab] = state;
            Button button = _buttons[tab];
            button.style.display = state == FeatureState.Hidden ? DisplayStyle.None : DisplayStyle.Flex;
            button.EnableInClassList(TeasedClass, state == FeatureState.Teased);
            button.text = state == FeatureState.Teased ? FeatureTeaser.Label : _language.Get(button.name, _titles[tab]);
        }

        public void SetUpgradesBadge(bool visible)
        {
            _upgradesBadge.EnableInClassList("hidden", !visible);
        }

        private GameText _language = GameText.English;

        public void UpdateTitles(GameText text)
        {
            _language = text;
            foreach (var pair in _buttons)
            {
                if (_states.TryGetValue(pair.Key, out FeatureState state) && state == FeatureState.Teased) continue;
                pair.Value.text = text.Get(pair.Value.name, _titles[pair.Key]);
            }
        }

        private void Bind(VisualElement root, MainTab tab, string buttonName, string pageName)
        {
            Button button = root.Q<Button>(buttonName);
            button.clicked += () =>
            {
                if (_states.TryGetValue(tab, out FeatureState state) && state != FeatureState.Unlocked)
                {
                    TeaserTapped?.Invoke(tab);
                }
                else
                {
                    TabSelected?.Invoke(tab);
                }
            };
            var icon = PixelIcon.Create(tab.ToString());
            icon.AddToClassList("tab-icon");
            button.Add(icon);
            _buttons.Add(tab, button);
            _titles.Add(tab, button.text);
            _pages.Add(tab, root.Q<VisualElement>(pageName));
        }
    }
}
