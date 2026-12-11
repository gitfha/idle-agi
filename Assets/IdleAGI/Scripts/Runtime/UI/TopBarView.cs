using System;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    public sealed class TopBarView
    {
        private const string PunchClass = "stat__value--punch";
        private const long PunchMs = 90;

        private readonly Label _fundingValue;
        private readonly Label _fundingRate;
        private readonly Label _computeValue;
        private readonly Label _computeRate;
        private readonly Label _researchValue;
        private readonly Label _researchRate;
        private readonly Label _eraName;

        public TopBarView(VisualElement root)
        {
            _fundingValue = root.Q<Label>("funding-value");
            _fundingRate = root.Q<Label>("funding-rate");
            _computeValue = root.Q<Label>("compute-value");
            _computeRate = root.Q<Label>("compute-rate");
            _researchValue = root.Q<Label>("research-value");
            _researchRate = root.Q<Label>("research-rate");
            _eraName = root.Q<Label>("era-name");
            root.Q<Button>("menu-button").clicked += () => MenuRequested?.Invoke();
        }

        public event Action MenuRequested;

        /// <summary>Briefly pops the Compute counter so each tap visibly lands.</summary>
        public void PunchCompute()
        {
            _computeValue.AddToClassList(PunchClass);
            _computeValue.schedule.Execute(() => _computeValue.RemoveFromClassList(PunchClass)).ExecuteLater(PunchMs);
        }

        public void Render(GameSimulation sim, bool scientific)
        {
            _fundingValue.text = CurrencyFormatter.Format(Currency.Funding, sim.State.Funding, scientific);
            _fundingRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Funding, sim.FundingPerSecond, scientific);
            _computeValue.text = CurrencyFormatter.Format(Currency.Compute, sim.State.Compute, scientific);
            _computeRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Compute, sim.ComputePerSecond, scientific);
            _researchValue.text = CurrencyFormatter.Format(Currency.Research, sim.State.Research, scientific);
            _researchRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Research, sim.ResearchPerSecond, scientific);

            int era = sim.CurrentEra;
            _eraName.text = "Era " + era + ": " + sim.Content.Eras[era].DisplayName;
        }
    }
}
