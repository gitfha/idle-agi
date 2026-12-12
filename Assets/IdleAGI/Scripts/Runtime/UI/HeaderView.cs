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
        private Image _badge;
        private int _lastEra = -1;

        public HeaderView(VisualElement root)
        {
            _eraName = root.Q<Label>("era-name");
            root.Q<Button>("menu-button").clicked += () => MenuRequested?.Invoke();
            _inbox = root.Q<Button>("inbox-button");
            _inbox.clicked += () => InboxRequested?.Invoke();
        }

        public event Action MenuRequested;

        public event Action InboxRequested;

        public void Render(GameSimulation sim, GameText text)
        {
            int era = sim.CurrentEra;
            if (era != _lastEra)
            {
                _lastEra = era;
                _badge?.RemoveFromHierarchy();
                _badge = PixelIcon.Create(era == 0 ? "garage" : era == 1 ? "studio" : "facility");
                _badge.AddToClassList("era-icon");
                _eraName.parent.Insert(0, _badge);
            }
            _eraName.text = text.Pick("Era ", "Ära ") + era + " · " + text.Era(sim.Content.Eras[era]);

            int pending = sim.PendingStoryCount;
            _inbox.EnableInClassList("hidden", sim.State.SeenStory.Count == 0);
            string label = text.Pick(StoryText.InboxLabel(pending), pending > 0 ? "POST " + pending : "POST");
            if (_inbox.text != label)
            {
                _inbox.text = label;
            }

            _inbox.EnableInClassList("inbox-button--new", pending > 0);
        }
    }
}
