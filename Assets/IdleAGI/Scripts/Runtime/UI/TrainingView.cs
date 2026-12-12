using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Minigames;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The Training tab: how much compute RL gets, the minigame card, and one focus row per domain.
    /// </summary>
    public sealed class TrainingView
    {
        private readonly Label _share;
        private readonly Label _freshness;
        private readonly Label _practice;
        private readonly Button _play;
        private readonly Label _title;
        private readonly Label _instructions;
        private readonly List<Button> _tabs = new List<Button>();
        private TrainingActivity _selected = TrainingActivity.All[0];
        private readonly List<TrainingRowView> _rows = new List<TrainingRowView>();

        public TrainingView(VisualElement root, ContentCatalog content)
        {
            _share = root.Q<Label>("rl-share");
            _freshness = root.Q<Label>("minigame-freshness");
            _practice = root.Q<Label>("minigame-practice");
            _play = root.Q<Button>("minigame-play");
            _title = root.Q<Label>("activity-title");
            _instructions = root.Q<Label>("activity-instructions");
            var tabs = root.Q<VisualElement>("activity-tabs");
            foreach (var activity in TrainingActivity.All)
            {
                var button = new Button(() =>
                {
                    _selected = activity;
                    ActivityChanged?.Invoke();
                });
                button.AddToClassList("archive-tab");
                tabs.Add(button);
                _tabs.Add(button);
            }
            _play.clicked += () => PlayRequested?.Invoke(_selected);
            root.Q<Label>("rl-explainer").text = TrainingText.Explainer;

            ScrollView list = root.Q<ScrollView>("training-list");
            for (int i = 0; i < content.Domains.Count; i++)
            {
                DomainDefinition domain = content.Domains[i];
                var row = new TrainingRowView();
                row.FocusChanged += delta => FocusChanged?.Invoke(domain, delta);
                _rows.Add(row);
                list.Add(row.Root);
            }
        }

        public event Action ActivityChanged;
        public event Action<TrainingActivity> PlayRequested;

        public event Action<DomainDefinition, int> FocusChanged;

        public void Render(GameSimulation sim)
        {
            _share.text = TrainingText.ShareLine(sim);
            for (int i = 0; i < _tabs.Count; i++)
            {
                var activity = TrainingActivity.All[i];
                var domain = activity.OpenDomain(sim);
                _tabs[i].text = domain?.ShortName ?? FeatureTeaser.Label;
                _tabs[i].SetEnabled(domain != null);
                _tabs[i].EnableInClassList("section--selected", activity == _selected);
            }
            _title.text = _selected.Title;
            _instructions.text = _selected.Instructions;
            var minigameDomain = _selected.OpenDomain(sim);
            bool canPlay = minigameDomain != null;
            _freshness.text = canPlay ? TrainingText.Freshness(sim, minigameDomain) : string.Empty;
            _practice.text = canPlay ? TrainingText.Practice(sim, minigameDomain) : string.Empty;
            _play.SetEnabled(canPlay);

            for (int i = 0; i < _rows.Count; i++)
            {
                _rows[i].Render(TrainingRowState.Create(sim, sim.Content.Domains[i]));
            }
        }
    }
}
