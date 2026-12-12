using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    public sealed class ArchiveView
    {
        private enum Page { Discoveries, Milestones, Glossary }

        private readonly Label _progress;
        private readonly ScrollView _list;
        private readonly Button[] _buttons;
        private Page _page;
        private GameSimulation _sim;
        private bool _scientific;
        private GameText _language;
        private int _version = -1;
        private int _era;
        private VisualElement _fill;

        public ArchiveView(VisualElement root)
        {
            _progress = root.Q<Label>("archive-progress");
            _list = root.Q<ScrollView>("archive-list");
            _buttons = new[] { root.Q<Button>("archive-cards"), root.Q<Button>("archive-milestones"), root.Q<Button>("archive-glossary") };
            _buttons[0].clicked += () => Select(Page.Discoveries);
            _buttons[1].clicked += () => Select(Page.Milestones);
            _buttons[2].clicked += () => Select(Page.Glossary);
            Reset();
        }

        public void Reset()
        {
            _sim = null;
            Select(Page.Discoveries);
        }

        private void Select(Page page)
        {
            _page = page;
            _version = -1;
            _list.scrollOffset = UnityEngine.Vector2.zero;
            for (int i = 0; i < _buttons.Length; i++)
                _buttons[i].EnableInClassList("section--selected", i == (int)page);
            if (_sim != null) Render(_sim, _scientific, _language);
        }

        public void Render(GameSimulation sim, bool scientific, GameText language)
        {
            double total = sim.State.LifetimeCompute;
            int version = _page == Page.Milestones ? ComputeMilestones.Count(total)
                : _page == Page.Discoveries ? sim.State.UpgradesVersion : 0;
            bool rebuild = language != _language || _sim != sim || _version != version || _era != sim.CurrentEra || scientific != _scientific;
            _language = language;
            _sim = sim;
            _scientific = scientific;
            if (rebuild)
            {
                _version = version;
                _era = sim.CurrentEra;
                _list.contentContainer.Clear();
                _fill = null;
                if (_page == Page.Discoveries)
                {
                    _progress.text = BreakthroughText.Progress(sim, language);
                    foreach (var entry in BreakthroughText.Entries(sim, language)) _list.Add(CreateCard(entry));
                }
                else if (_page == Page.Glossary)
                {
                    _progress.text = language.Pick("Lab terms and how they work", "Begriffe aus dem Labor");
                    foreach (var item in language.IsGerman ? LabGlossary.GermanEntries : LabGlossary.Entries)
                        _list.Add(CreateCard(new ArchiveEntryState(true, item.Term, item.Topic, item.Meaning, ""), false));
                }
                else BuildMilestones(version);
            }

            if (_page != Page.Milestones) return;
            _progress.text = version + language.Pick(" of ", " von ") + ComputeMilestones.All.Count + language.Pick(" reached   ·   ", " erreicht   ·   ")
                + NumberFormatter.FormatFlop(total, scientific) + language.Pick(" lifetime", " insgesamt");
            if (_fill != null)
                _fill.style.width = Length.Percent((float)(100 * total / ComputeMilestones.All[version].Threshold));
        }

        private void BuildMilestones(int reached)
        {
            for (int i = System.Math.Min(reached, ComputeMilestones.All.Count - 1); i >= 0; i--)
            {
                var item = ComputeMilestones.Localized(i, _language);
                bool next = i == reached;
                string amount = NumberFormatter.FormatFlop(item.Threshold, _scientific);
                var card = CreateCard(new ArchiveEntryState(true, item.Title, next ? _language.Pick("NEXT", "ZIEL") : _language.Pick("REACHED", "ERREICHT"),
                    item.Comparison, amount, "milestone"), true);
                if (next)
                {
                    card.AddToClassList("archive-card--next");
                    var track = new VisualElement();
                    track.AddToClassList("archive-track");
                    _fill = new VisualElement();
                    _fill.AddToClassList("archive-fill");
                    track.Add(_fill);
                    card.Add(track);
                }
                _list.Add(card);
            }
        }

        private static VisualElement CreateCard(ArchiveEntryState entry, bool icon = true)
        {
            var card = new VisualElement();
            card.AddToClassList("archive-card");
            card.EnableInClassList("archive-card--locked", !entry.Discovered);

            var top = new VisualElement();
            top.AddToClassList("archive-card__top");
            if (icon) top.Add(PixelIcon.Create(entry.IconId));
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
