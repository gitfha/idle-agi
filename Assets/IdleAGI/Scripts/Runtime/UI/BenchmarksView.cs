using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The Benchmarks tab: resources and rates, the radar of the model's skills (the jagged frontier)
    /// and one row per domain with its current benchmark and effect.
    /// </summary>
    public sealed class BenchmarksView
    {
        private readonly Label _fundingValue;
        private readonly Label _fundingRate;
        private readonly Label _computeValue;
        private readonly Label _computeRate;
        private readonly Label _researchValue;
        private readonly Label _researchRate;
        private readonly Label _fundingSplit;
        private readonly RadarChart _radar;
        private readonly List<DomainRowView> _rows = new List<DomainRowView>();
        private readonly List<string> _radarLabels = new List<string>();
        private readonly List<float> _radarValues = new List<float>();
        private readonly List<bool> _radarOpen = new List<bool>();

        public BenchmarksView(VisualElement root, ContentCatalog content)
        {
            _fundingSplit = root.Q<Label>("funding-split");
            int rungs = 1;
            foreach (DomainDefinition domain in content.Domains)
            {
                rungs = System.Math.Max(rungs, domain.Benchmarks.Count);
            }

            _radar = new RadarChart(rungs);
            _radar.style.flexGrow = 1;
            root.Q<VisualElement>("radar").Add(_radar);

            ScrollView list = root.Q<ScrollView>("domain-list");
            for (int i = 0; i < content.Domains.Count; i++)
            {
                var row = new DomainRowView();
                _rows.Add(row);
                list.Add(row.Root);
            }

            _fundingValue = root.Q<Label>("funding-value");
            _fundingRate = root.Q<Label>("funding-rate");
            _computeValue = root.Q<Label>("compute-value");
            _computeRate = root.Q<Label>("compute-rate");
            _researchValue = root.Q<Label>("research-value");
            _researchRate = root.Q<Label>("research-rate");
        }

        public void Tick(float seconds) => _radar.Tick(seconds);

        public void ResetHistory() => _radar.ResetHistory();

        public void Remember() => _radar.Remember();

        public void Render(GameSimulation sim, bool scientific)
        {
            _fundingValue.text = CurrencyFormatter.Format(Currency.Funding, sim.State.Funding, scientific);
            _fundingRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Funding, sim.FundingPerSecond, scientific);
            _computeValue.text = CurrencyFormatter.Format(Currency.Compute, sim.State.Compute, scientific);
            _computeRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Compute, sim.BankedComputePerSecond, scientific);
            _researchValue.text = CurrencyFormatter.Format(Currency.Research, sim.State.Research, scientific);
            _researchRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Research, sim.ResearchPerSecond, scientific);
            _fundingSplit.text = "Investors " + CurrencyFormatter.FormatRate(Currency.Funding, sim.InvestorFundingPerSecond, scientific)
                + " · Products " + CurrencyFormatter.FormatRate(Currency.Funding, sim.ProductFundingPerSecond, scientific);

            _radarLabels.Clear();
            _radarValues.Clear();
            _radarOpen.Clear();
            for (int i = 0; i < _rows.Count; i++)
            {
                DomainRowState state = DomainRowState.Create(sim, sim.Content.Domains[i]);
                _rows[i].Render(state);
                _radarLabels.Add(state.RadarLabel);
                _radarValues.Add((float)state.RadarValue);
                _radarOpen.Add(state.IsOpen);
            }

            int rival = sim.CurrentRival != null && sim.CurrentRival.CatchUp
                ? _rows.FindIndex(row => row.IsRival) : -1;
            float target = rival >= 0 ? (float)sim.RivalTarget(sim.CurrentRival).LadderShare : 0f;
            _radar.SetAxes(_radarLabels, _radarValues, _radarOpen, rival, target);
        }
    }
}
