using System;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The big tap target. Taps register on pointer down, per finger, for snappy multi-touch.
    /// The event carries the panel position of the finger so effects can spawn there.
    /// </summary>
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

        public event Action<Vector2> Tapped;

        public void Render(GameSimulation sim, bool scientific)
        {
            _tapValue.text = "+" + CurrencyFormatter.Format(Currency.Compute, sim.ComputePerTap, scientific) + " per tap";
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            _model.AddToClassList(PressedClass);
            _model.schedule.Execute(() => _model.RemoveFromClassList(PressedClass)).ExecuteLater(PressAnimationMs);
            Tapped?.Invoke(evt.position);
            evt.StopPropagation();
        }
    }
}
