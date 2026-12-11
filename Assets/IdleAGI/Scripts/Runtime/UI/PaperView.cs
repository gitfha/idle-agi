using System;
using IdleAGI.Core.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The floating paper of a paper drop. It drifts across the middle of the screen while its tap
    /// window runs, bobbing and pulsing so it is easy to spot, and fades out at the end.
    /// </summary>
    public sealed class PaperView
    {
        private const float MinY = 150f;
        private const float MaxY = 430f;
        private const float Margin = 30f;
        private const float BobPixels = 10f;
        private const float PulseSeconds = 0.4f;

        private readonly VisualElement _paper;
        private float _startX;
        private float _endX;
        private float _y;
        private float _pulseTimer;
        private float _bobPhase;

        public PaperView(VisualElement root)
        {
            _paper = root.Q<VisualElement>("paper");
            _paper.RegisterCallback<PointerDownEvent>(evt =>
            {
                Tapped?.Invoke(evt.position);
                evt.StopPropagation();
            });
        }

        /// <summary>Carries the panel position of the tap, for effects.</summary>
        public event Action<Vector2> Tapped;

        public VisualElement Element => _paper;

        public void Show()
        {
            bool fromLeft = UnityEngine.Random.value < 0.5f;
            _startX = fromLeft ? Margin : GameUI.VirtualWidth - Margin;
            _endX = fromLeft ? GameUI.VirtualWidth - Margin : Margin;
            _y = UnityEngine.Random.Range(MinY, MaxY);
            _bobPhase = UnityEngine.Random.value * Mathf.PI * 2f;
            _paper.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _paper.AddToClassList("hidden");
        }

        /// <summary>Called every frame with the simulation's current paper (null hides it).</summary>
        public void Update(PaperDrop paper, float deltaTime)
        {
            if (paper == null)
            {
                if (!_paper.ClassListContains("hidden"))
                {
                    Hide();
                }

                return;
            }

            float t = (float)paper.Progress;
            float x = Mathf.Lerp(_startX, _endX, t);
            float y = _y + Mathf.Sin(t * Mathf.PI * 4f + _bobPhase) * BobPixels;
            _paper.style.left = x;
            _paper.style.top = y;
            _paper.style.opacity = Mathf.Clamp01(Mathf.Min(t, 1f - t) * 8f);

            _pulseTimer += deltaTime;
            if (_pulseTimer >= PulseSeconds)
            {
                _pulseTimer = 0f;
                _paper.ToggleInClassList("paper--pulse");
            }
        }
    }
}
