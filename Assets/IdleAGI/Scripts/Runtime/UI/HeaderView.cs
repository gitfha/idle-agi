using System;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The slim bar at the top: current era, the inbox (once the first message arrived) and the menu button.</summary>
    public sealed class HeaderView
    {
        private readonly Label _eraName;
        private readonly Button _inbox;
        private readonly VisualElement _inboxBadge;

        public HeaderView(VisualElement root)
        {
            _eraName = root.Q<Label>("era-name");
            root.Q<Button>("menu-button").clicked += () => MenuRequested?.Invoke();
            _inbox = root.Q<Button>("inbox-button");
            _inboxBadge = root.Q<VisualElement>("badge-inbox");
            _inbox.clicked += () => InboxRequested?.Invoke();
        }

        public event Action MenuRequested;

        public event Action InboxRequested;

        public void Render(GameSimulation sim)
        {
            int era = sim.CurrentEra;
            _eraName.text = "Era " + era + ": " + sim.Content.Eras[era].DisplayName;

            int pending = sim.PendingStoryCount;
            _inbox.EnableInClassList("hidden", sim.State.SeenStory.Count == 0);
            string label = StoryText.InboxLabel(pending);
            if (_inbox.text != label)
            {
                _inbox.text = label;
            }

            _inbox.EnableInClassList("inbox-button--new", pending > 0);
            _inboxBadge.EnableInClassList("hidden", pending == 0);
        }
    }
}
