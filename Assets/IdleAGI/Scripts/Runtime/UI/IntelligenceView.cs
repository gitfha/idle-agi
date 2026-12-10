using System;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The centre readout: Intelligence and a slim bar to the next era. Holding the readout shows
    /// how much training the next point needs, keeping the resting screen clean.
    /// </summary>
    public sealed class IntelligenceView
    {
        private readonly VisualElement _readout;
        private readonly Label _value;
        private readonly VisualElement _fill;
        private readonly Label _nextEra;

        public IntelligenceView(VisualElement root)
        {
            _readout = root.Q<VisualElement>("intelligence");
            _value = root.Q<Label>("intelligence-value");
            _fill = root.Q<VisualElement>("intelligence-fill");
            _nextEra = root.Q<Label>("next-era");

            var longPress = new LongPressGesture(_readout);
            longPress.Pressed += anchor => DetailsRequested?.Invoke(anchor);
            longPress.Released += () => DetailsReleased?.Invoke();
        }

        public event Action<VisualElement> DetailsRequested;

        public event Action DetailsReleased;

        public void Render(GameSimulation sim, bool scientific)
        {
            IntelligenceProgress progress = IntelligenceProgress.Create(sim, scientific);
            _value.text = progress.Value;
            _fill.style.width = Length.Percent(progress.EraProgress * 100f);
            _nextEra.text = progress.NextEraLabel;
        }
    }
}
