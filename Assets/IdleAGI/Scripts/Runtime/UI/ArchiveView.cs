using System.Collections.Generic;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The Archive tab: every breakthrough card discovered so far, and "???" for the rest of the eras reached.</summary>
    public sealed class ArchiveView
    {
        private readonly Label _progress;
        private readonly ScrollView _list;
        private readonly List<VisualElement> _cards = new List<VisualElement>();
        private string _lastProgress;
        private int _lastCount = -1;

        public ArchiveView(VisualElement root)
        {
            _progress = root.Q<Label>("archive-progress");
            _list = root.Q<ScrollView>("archive-list");
        }

        public void Render(GameSimulation sim)
        {
            string progress = BreakthroughText.Progress(sim);
            List<ArchiveEntryState> entries = BreakthroughText.Entries(sim);
            if (progress == _lastProgress && entries.Count == _lastCount)
            {
                return;
            }

            _lastProgress = progress;
            _lastCount = entries.Count;
            _progress.text = progress;
            foreach (VisualElement card in _cards)
            {
                card.RemoveFromHierarchy();
            }

            _cards.Clear();
            foreach (ArchiveEntryState entry in entries)
            {
                VisualElement card = CreateCard(entry);
                _cards.Add(card);
                _list.Add(card);
            }
        }

        private static VisualElement CreateCard(ArchiveEntryState entry)
        {
            var card = new VisualElement();
            card.AddToClassList("archive-card");
            card.EnableInClassList("archive-card--locked", !entry.Discovered);

            var top = new VisualElement();
            top.AddToClassList("archive-card__top");
            top.Add(PixelIcon.Create(entry.IconId));
            top.Add(MakeLabel(entry.Title, "archive-card__title"));
            top.Add(MakeLabel(entry.Tag, "archive-card__tag"));
            card.Add(top);
            card.Add(MakeLabel(entry.Text, "archive-card__text"));
            if (!string.IsNullOrEmpty(entry.Effect))
            {
                card.Add(MakeLabel(entry.Effect, "archive-card__effect"));
            }

            return card;
        }

        private static Label MakeLabel(string text, string className)
        {
            var label = new Label(text);
            label.AddToClassList(className);
            return label;
        }
    }
}
