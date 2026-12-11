using System;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The slim bar at the top: current era and the menu button.</summary>
    public sealed class HeaderView
    {
        private readonly Label _eraName;

        public HeaderView(VisualElement root)
        {
            _eraName = root.Q<Label>("era-name");
            root.Q<Button>("menu-button").clicked += () => MenuRequested?.Invoke();
        }

        public event Action MenuRequested;

        public void Render(GameSimulation sim)
        {
            int era = sim.CurrentEra;
            _eraName.text = "Era " + era + ": " + sim.Content.Eras[era].DisplayName;
        }
    }
}
