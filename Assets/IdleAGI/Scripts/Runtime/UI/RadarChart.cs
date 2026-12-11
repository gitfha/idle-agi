using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The model's skill profile as a radar chart: one axis per domain, radius = ladder progress.
    /// Drawn as a raw mesh (works on every Unity version this project targets); axis labels are Labels.
    /// </summary>
    public sealed class RadarChart : VisualElement
    {
        private const float LabelSpace = 22f;
        private const float LineWidth = 1f;
        private const float MinimumVisible = 0.03f;

        private static readonly Color32 GridColor = new Color32(0x39, 0x43, 0x7a, 0xff);
        private static readonly Color32 FillColor = new Color32(0xc5, 0x9b, 0xff, 0x55);
        private static readonly Color32 OutlineColor = new Color32(0xc5, 0x9b, 0xff, 0xff);

        private readonly List<Label> _labels = new List<Label>();
        private readonly List<Vertex> _vertices = new List<Vertex>();
        private readonly List<ushort> _indices = new List<ushort>();
        private readonly int _rings;
        private float[] _values = Array.Empty<float>();

        /// <param name="rings">Grid rings: one per benchmark of the ladder, so each ring is one saturated benchmark.</param>
        public RadarChart(int rings)
        {
            _rings = Math.Max(1, rings);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += OnGenerateVisualContent;
            RegisterCallback<GeometryChangedEvent>(evt => PlaceLabels());
        }

        /// <summary>Sets one value (0..1) and label per axis. Redraws only when something changed.</summary>
        public void SetAxes(IReadOnlyList<string> labels, IReadOnlyList<float> values, IReadOnlyList<bool> open)
        {
            bool changed = _values.Length != values.Count;
            if (changed)
            {
                _values = new float[values.Count];
            }

            for (int i = 0; i < values.Count; i++)
            {
                float value = Mathf.Clamp01(values[i]);
                if (Mathf.Abs(_values[i] - value) > 0.001f)
                {
                    _values[i] = value;
                    changed = true;
                }
            }

            while (_labels.Count < labels.Count)
            {
                var label = new Label();
                label.AddToClassList("radar__label");
                label.pickingMode = PickingMode.Ignore;
                _labels.Add(label);
                Add(label);
            }

            for (int i = 0; i < labels.Count; i++)
            {
                if (_labels[i].text != labels[i])
                {
                    _labels[i].text = labels[i];
                }

                _labels[i].EnableInClassList("radar__label--locked", !open[i]);
            }

            if (changed)
            {
                PlaceLabels();
                MarkDirtyRepaint();
            }
        }

        private float Radius => Mathf.Max(0f, Mathf.Min(contentRect.width, contentRect.height) * 0.5f - LabelSpace);

        private Vector2 Center => contentRect.center;

        // Axis i points up for i = 0 and goes clockwise.
        private Vector2 Point(int axis, float share)
        {
            float angle = -Mathf.PI / 2f + axis * 2f * Mathf.PI / _values.Length;
            return Center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (Radius * share);
        }

        private void PlaceLabels()
        {
            if (_values.Length == 0)
            {
                return;
            }

            float labelShare = (Radius + LabelSpace * 0.55f) / Mathf.Max(Radius, 1f);
            for (int i = 0; i < _labels.Count && i < _values.Length; i++)
            {
                Vector2 position = Point(i, labelShare);
                _labels[i].style.left = position.x;
                _labels[i].style.top = position.y;
            }
        }

        private void OnGenerateVisualContent(MeshGenerationContext context)
        {
            int axes = _values.Length;
            if (axes < 3 || Radius <= 0f)
            {
                return;
            }

            _vertices.Clear();
            _indices.Clear();

            for (int ring = 1; ring <= _rings; ring++)
            {
                float share = ring / (float)_rings;
                for (int i = 0; i < axes; i++)
                {
                    AddLine(Point(i, share), Point((i + 1) % axes, share), GridColor);
                }
            }

            for (int i = 0; i < axes; i++)
            {
                AddLine(Center, Point(i, 1f), GridColor);
            }

            for (int i = 0; i < axes; i++)
            {
                int next = (i + 1) % axes;
                AddTriangle(Center, Point(i, Shown(i)), Point(next, Shown(next)), FillColor);
            }

            for (int i = 0; i < axes; i++)
            {
                int next = (i + 1) % axes;
                AddLine(Point(i, Shown(i)), Point(next, Shown(next)), OutlineColor);
            }

            MeshWriteData mesh = context.Allocate(_vertices.Count, _indices.Count);
            foreach (Vertex vertex in _vertices)
            {
                mesh.SetNextVertex(vertex);
            }

            foreach (ushort index in _indices)
            {
                mesh.SetNextIndex(index);
            }
        }

        private float Shown(int axis)
        {
            return Mathf.Max(MinimumVisible, _values[axis]);
        }

        private void AddLine(Vector2 from, Vector2 to, Color32 color)
        {
            Vector2 direction = to - from;
            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            Vector2 normal = new Vector2(-direction.y, direction.x).normalized * (LineWidth * 0.5f);
            AddTriangle(from + normal, to + normal, to - normal, color);
            AddTriangle(from + normal, to - normal, from - normal, color);
        }

        // UI Toolkit draws only clockwise triangles; in panel space (y down) that means a positive cross product.
        private void AddTriangle(Vector2 a, Vector2 b, Vector2 c, Color32 color)
        {
            float cross = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(cross) < 0.0001f)
            {
                return;
            }

            if (cross < 0f)
            {
                Vector2 swap = b;
                b = c;
                c = swap;
            }

            ushort start = (ushort)_vertices.Count;
            _vertices.Add(MakeVertex(a, color));
            _vertices.Add(MakeVertex(b, color));
            _vertices.Add(MakeVertex(c, color));
            _indices.Add(start);
            _indices.Add((ushort)(start + 1));
            _indices.Add((ushort)(start + 2));
        }

        private static Vertex MakeVertex(Vector2 position, Color32 color)
        {
            return new Vertex { position = new Vector3(position.x, position.y, Vertex.nearZ), tint = color };
        }
    }
}
