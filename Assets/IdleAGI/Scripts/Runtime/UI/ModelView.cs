using System;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The big tap target. Taps register on pointer down, per finger, for snappy multi-touch.</summary>
    public sealed class ModelView
    {
        private const string PressedClass = "model--pressed";
        private const long PressAnimationMs = 70;

        private readonly VisualElement _model;
        private readonly Label _tapValue;

        public ModelView(VisualElement root)
        {
            _model = root.Q<VisualElement>("model");
            _tapValue = root.Q<Label>("tap-value");
            _model.RegisterCallback<PointerDownEvent>(OnPointerDown);
        }

        public event Action Tapped;

        public void Render(GameSimulation sim, bool scientific)
        {
            _tapValue.text = "+" + CurrencyFormatter.Format(Currency.Compute, sim.ComputePerTap, scientific) + " per tap";
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            _model.AddToClassList(PressedClass);
            _model.schedule.Execute(() => _model.RemoveFromClassList(PressedClass)).ExecuteLater(PressAnimationMs);
            Tapped?.Invoke();
            evt.StopPropagation();
        }
    }
}
