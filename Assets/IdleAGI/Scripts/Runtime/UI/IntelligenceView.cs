using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The centre readout: Intelligence, the bar to the next era, and the cost of the next point.</summary>
    public sealed class IntelligenceView
    {
        private readonly Label _value;
        private readonly VisualElement _fill;
        private readonly Label _nextEra;
        private readonly Label _nextPoint;

        public IntelligenceView(VisualElement root)
        {
            _value = root.Q<Label>("intelligence-value");
            _fill = root.Q<VisualElement>("intelligence-fill");
            _nextEra = root.Q<Label>("next-era");
            _nextPoint = root.Q<Label>("next-point");
        }

        public void Render(GameSimulation sim, bool scientific)
        {
            IntelligenceProgress progress = IntelligenceProgress.Create(sim, scientific);
            _value.text = progress.Value;
            _fill.style.width = Length.Percent(progress.EraProgress * 100f);
            _nextEra.text = progress.NextEraLabel;
            _nextPoint.text = progress.NextPointLabel;
        }
    }
}
