using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Floating numbers and pixel-burst particles drawn on a click-through layer over the app.
    /// Elements are pooled: nothing is allocated per tap once the pools are warm.
    /// </summary>
    public sealed class FxLayer
    {
        private const int FloaterPoolSize = 24;
        private const int ParticlePoolSize = 96;
        private const int ParticlesPerBurst = 6;
        private const float FloaterLifetime = 0.7f;
        private const float FloaterRise = 36f;
        private const float ParticleLifetime = 0.4f;
        private const float Gravity = 260f;
        private const float ParticleSize = 3f;

        private static readonly Color[] BurstColors =
        {
            new Color(1f, 0.8f, 0.3f),
            new Color(1f, 0.93f, 0.65f),
            Color.white,
        };

        private readonly VisualElement _layer;
        private readonly Floater[] _floaters = new Floater[FloaterPoolSize];
        private readonly Particle[] _particles = new Particle[ParticlePoolSize];
        private readonly List<int> _activeFloaters = new List<int>(FloaterPoolSize);
        private int _nextFloater;
        private int _nextParticle;

        public FxLayer(VisualElement layer)
        {
            _layer = layer;
            _layer.pickingMode = PickingMode.Ignore;

            for (int i = 0; i < FloaterPoolSize; i++)
            {
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList("fx-float");
                label.style.display = DisplayStyle.None;
                _layer.Add(label);
                _floaters[i] = new Floater { Label = label };
            }

            for (int i = 0; i < ParticlePoolSize; i++)
            {
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.AddToClassList("fx-particle");
                dot.style.width = ParticleSize;
                dot.style.height = ParticleSize;
                dot.style.display = DisplayStyle.None;
                _layer.Add(dot);
                _particles[i] = new Particle { Element = dot };
            }
        }

        /// <summary>Converts a panel position (e.g. from a pointer event) into this layer's space.</summary>
        public Vector2 ToLocal(Vector2 panelPosition)
        {
            return _layer.WorldToLocal(panelPosition);
        }

        public void FloatText(Vector2 position, string text)
        {
            Floater floater = _floaters[_nextFloater];
            _nextFloater = (_nextFloater + 1) % FloaterPoolSize;

            floater.Origin = position + new Vector2(Random.Range(-10f, 10f), -10f);
            floater.Age = 0f;
            floater.Active = true;
            floater.Label.text = text;
            floater.Label.style.display = DisplayStyle.Flex;
            Place(floater.Label, floater.Origin);
        }

        public void Burst(Vector2 position)
        {
            for (int i = 0; i < ParticlesPerBurst; i++)
            {
                Particle particle = _particles[_nextParticle];
                _nextParticle = (_nextParticle + 1) % ParticlePoolSize;

                float angle = Random.Range(0f, Mathf.PI * 2f);
                float speed = Random.Range(60f, 130f);
                particle.Position = position;
                particle.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) - 0.6f) * speed;
                particle.Age = 0f;
                particle.Active = true;
                particle.Element.style.backgroundColor = BurstColors[Random.Range(0, BurstColors.Length)];
                particle.Element.style.opacity = 1f;
                particle.Element.style.display = DisplayStyle.Flex;
                Place(particle.Element, particle.Position);
            }
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < FloaterPoolSize; i++)
            {
                Floater floater = _floaters[i];
                if (!floater.Active)
                {
                    continue;
                }

                floater.Age += deltaTime;
                float t = floater.Age / FloaterLifetime;
                if (t >= 1f)
                {
                    floater.Active = false;
                    floater.Label.style.display = DisplayStyle.None;
                    continue;
                }

                // Ease-out rise; fade during the second half.
                float rise = FloaterRise * (1f - (1f - t) * (1f - t));
                Place(floater.Label, floater.Origin - new Vector2(0f, rise));
                floater.Label.style.opacity = t < 0.5f ? 1f : 1f - (t - 0.5f) * 2f;
            }

            for (int i = 0; i < ParticlePoolSize; i++)
            {
                Particle particle = _particles[i];
                if (!particle.Active)
                {
                    continue;
                }

                particle.Age += deltaTime;
                if (particle.Age >= ParticleLifetime)
                {
                    particle.Active = false;
                    particle.Element.style.display = DisplayStyle.None;
                    continue;
                }

                particle.Velocity.y += Gravity * deltaTime;
                particle.Position += particle.Velocity * deltaTime;

                // Snap to whole virtual pixels so particles stay crisp.
                Place(particle.Element, new Vector2(Mathf.Round(particle.Position.x), Mathf.Round(particle.Position.y)));
                particle.Element.style.opacity = 1f - particle.Age / ParticleLifetime;
            }
        }

        private static void Place(VisualElement element, Vector2 position)
        {
            element.style.left = position.x;
            element.style.top = position.y;
        }

        private sealed class Floater
        {
            public Label Label;
            public Vector2 Origin;
            public float Age;
            public bool Active;
        }

        private sealed class Particle
        {
            public VisualElement Element;
            public Vector2 Position;
            public Vector2 Velocity;
            public float Age;
            public bool Active;
        }
    }
}
