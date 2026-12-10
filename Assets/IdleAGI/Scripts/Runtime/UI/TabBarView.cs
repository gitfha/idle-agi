using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    public sealed class TabBarView
    {
        private const string SelectedClass = "tab--selected";

        private readonly Dictionary<ShopTab, Button> _buttons = new Dictionary<ShopTab, Button>();

        public TabBarView(VisualElement root)
        {
            Bind(root, "tab-hardware", ShopTab.Hardware);
            Bind(root, "tab-research", ShopTab.Research);
            Bind(root, "tab-safety", ShopTab.Safety);
            Bind(root, "tab-lab", ShopTab.Lab);
            Bind(root, "tab-archive", ShopTab.Archive);
        }

        public event Action<ShopTab> TabSelected;

        public void Select(ShopTab tab)
        {
            foreach (KeyValuePair<ShopTab, Button> pair in _buttons)
            {
                pair.Value.EnableInClassList(SelectedClass, pair.Key == tab);
            }
        }

        private void Bind(VisualElement root, string name, ShopTab tab)
        {
            Button button = root.Q<Button>(name);
            button.clicked += () => TabSelected?.Invoke(tab);
            _buttons.Add(tab, button);
        }
    }
}
