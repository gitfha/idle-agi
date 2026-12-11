using System;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The Lab tab's readout: just the Intelligence number. Holding it shows the next era and
    /// how much training the next point needs, keeping the resting screen clean.
    /// </summary>
    public sealed class IntelligenceView
    {
        private const string PunchClass = "intel__value--punch";
        private const long PunchMs = 90;

        private readonly VisualElement _readout;
        private readonly Label _value;

        public IntelligenceView(VisualElement root)
        {
            _readout = root.Q<VisualElement>("intelligence");
            _value = root.Q<Label>("intelligence-value");

            var longPress = new LongPressGesture(_readout);
            longPress.Pressed += anchor => DetailsRequested?.Invoke(anchor);
            longPress.Released += () => DetailsReleased?.Invoke();
        }

        public event Action<VisualElement> DetailsRequested;

        /// <summary>Briefly pops the number so each tap visibly feeds the model's Intelligence.</summary>
        public void Punch()
        {
            _value.AddToClassList(PunchClass);
            _value.schedule.Execute(() => _value.RemoveFromClassList(PunchClass)).ExecuteLater(PunchMs);
        }

        public event Action DetailsReleased;

        public void Render(GameSimulation sim, bool scientific)
        {
            IntelligenceProgress progress = IntelligenceProgress.Create(sim, scientific);
            _value.text = progress.Value;
        }
    }
}
