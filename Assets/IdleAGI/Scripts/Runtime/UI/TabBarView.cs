using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The bottom tab bar. Shows one page at a time and a dot on Upgrades when something is affordable.</summary>
    public sealed class TabBarView
    {
        private const string SelectedClass = "tab--selected";

        private readonly Dictionary<MainTab, Button> _buttons = new Dictionary<MainTab, Button>();
        private readonly Dictionary<MainTab, VisualElement> _pages = new Dictionary<MainTab, VisualElement>();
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

        public void SetUpgradesBadge(bool visible)
        {
            _upgradesBadge.EnableInClassList("hidden", !visible);
        }

        private void Bind(VisualElement root, MainTab tab, string buttonName, string pageName)
        {
            Button button = root.Q<Button>(buttonName);
            button.clicked += () => TabSelected?.Invoke(tab);
            _buttons.Add(tab, button);
            _pages.Add(tab, root.Q<VisualElement>(pageName));
        }
    }
}
