using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The Benchmarks tab. For now: the resources and their rates. Domain scores and the
    /// radar chart join it in roadmap step 2.7.
    /// </summary>
    public sealed class BenchmarksView
    {
        private readonly Label _fundingValue;
        private readonly Label _fundingRate;
        private readonly Label _computeValue;
        private readonly Label _computeRate;
        private readonly Label _researchValue;
        private readonly Label _researchRate;

        public BenchmarksView(VisualElement root)
        {
            _fundingValue = root.Q<Label>("funding-value");
            _fundingRate = root.Q<Label>("funding-rate");
            _computeValue = root.Q<Label>("compute-value");
            _computeRate = root.Q<Label>("compute-rate");
            _researchValue = root.Q<Label>("research-value");
            _researchRate = root.Q<Label>("research-rate");
        }

        public void Render(GameSimulation sim, bool scientific)
        {
            _fundingValue.text = CurrencyFormatter.Format(Currency.Funding, sim.State.Funding, scientific);
            _fundingRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Funding, sim.FundingPerSecond, scientific);
            _computeValue.text = CurrencyFormatter.Format(Currency.Compute, sim.State.Compute, scientific);
            _computeRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Compute, sim.ComputePerSecond, scientific);
            _researchValue.text = CurrencyFormatter.Format(Currency.Research, sim.State.Research, scientific);
            _researchRate.text = "+" + CurrencyFormatter.FormatRate(Currency.Research, sim.ResearchPerSecond, scientific);
        }
    }
}
