using System;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.State;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The announcement when a rival lab releases a model (also reopened by tapping the rival chip).
    /// Catch-up rivals offer a shortcut to Training and a paid counter-launch.
    /// </summary>
    public sealed class RivalPopupView
    {
        private readonly VisualElement _overlay;
        private readonly Label _title;
        private readonly Label _body;
        private readonly Button _training;
        private readonly Button _counter;

        public RivalPopupView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("rival-popup");
            _title = root.Q<Label>("rival-title");
            _body = root.Q<Label>("rival-body");
            _training = root.Q<Button>("rival-training");
            _training.clicked += () =>
            {
                Hide();
                TrainingRequested?.Invoke();
            };
            root.Q<Button>("rival-ok").clicked += Hide;
            _counter = root.Q<Button>("rival-counter");
            _counter.clicked += () => CounterLaunchRequested?.Invoke();
        }

        public event Action TrainingRequested;

        public event Action CounterLaunchRequested;

        public void Show(GameSimulation sim, RivalChallenge rival, bool trainingOpen, bool scientific)
        {
            _title.text = StoryText.RivalTitle(rival);
            _body.text = StoryText.RivalBody(sim, rival);
            _training.style.display = rival.CatchUp && trainingOpen ? DisplayStyle.Flex : DisplayStyle.None;
            _counter.style.display = rival.CatchUp ? DisplayStyle.Flex : DisplayStyle.None;
            _counter.text = StoryText.CounterLaunch(sim, scientific);
            _counter.SetEnabled(sim.CanCounterLaunch);
            _overlay.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _overlay.AddToClassList("hidden");
        }
    }
}
