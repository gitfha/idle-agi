using System;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>The Lab is a single low-resolution illustration behind the existing tap target.</summary>
    public sealed class ModelView
    {
        private readonly Label _tapValue;
        private readonly LabScene _scene = new LabScene();
        private readonly Texture2D _texture;
        private LabState _state;
        private bool _initialized;
        private double _clock, _nextFrame, _tapTime = -2, _eraTime = -2;

        public ModelView(VisualElement root)
        {
            _texture = new Texture2D(_scene.Width, _scene.Height, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var art = new Image { image = _texture, scaleMode = ScaleMode.StretchToFill, pickingMode = PickingMode.Ignore };
            art.AddToClassList("lab-art");
            root.Q<VisualElement>("page-lab").Insert(0, art);
            _tapValue = root.Q<Label>("tap-value");
            root.Q<VisualElement>("model").RegisterCallback<PointerDownEvent>(OnPointerDown);
        }

        public event Action<Vector2> Tapped;

        public void Render(GameSimulation sim, bool scientific, GameText text)
        {
            _tapValue.text = text.Pick("TAP   +", "TIPPEN   +") + CurrencyFormatter.Format(Currency.Compute, sim.ComputePerTap, scientific);
            var next = LabState.Create(sim);
            if (_initialized && (next.Era > _state.Era || next.Discoveries > _state.Discoveries))
                _eraTime = _clock;
            _state = next;
            if (!_initialized)
            {
                _initialized = true;
                Tick(0);
            }
        }

        public void Pulse()
        {
            _tapTime = _clock;
            _nextFrame = _clock;
        }

        public void Tick(float seconds)
        {
            _clock += seconds;
            if (_clock < _nextFrame) return;
            _nextFrame = _clock + 1d / 12;
            _scene.Draw(_state.Era, _state.Hardware, _state.Staff, _state.Discoveries, _state.Focus,
                _clock, _clock - _tapTime, _clock - _eraTime, _state.Equipment);
            _texture.SetPixelData(_scene.Pixels, 0);
            _texture.Apply(false, false);
            if (_tapValue.panel != null) RuntimePanelUtils.SetTextureDirty(_tapValue.panel, _texture);
        }

        public void Dispose() => UnityEngine.Object.Destroy(_texture);

        private void OnPointerDown(PointerDownEvent evt)
        {
            Tapped?.Invoke(evt.position);
            evt.StopPropagation();
        }
    }
}
