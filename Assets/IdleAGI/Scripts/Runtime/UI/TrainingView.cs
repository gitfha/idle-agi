using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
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
        private readonly List<TrainingRowView> _rows = new List<TrainingRowView>();

        public TrainingView(VisualElement root, ContentCatalog content)
        {
            _share = root.Q<Label>("rl-share");
            _freshness = root.Q<Label>("minigame-freshness");
            _practice = root.Q<Label>("minigame-practice");
            _play = root.Q<Button>("minigame-play");
            _play.clicked += () => PlayRequested?.Invoke();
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

        public event Action PlayRequested;

        public event Action<DomainDefinition, int> FocusChanged;

        /// <param name="minigameDomain">The domain the minigame trains (null hides the freshness line).</param>
        public void Render(GameSimulation sim, DomainDefinition minigameDomain)
        {
            _share.text = TrainingText.ShareLine(sim);
            bool canPlay = minigameDomain != null && sim.IsDomainOpen(minigameDomain);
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
