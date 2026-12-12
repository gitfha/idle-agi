using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Banners under the header, over every page ("New era", compute milestones).
    /// Messages queue so none is lost when several arrive at once.
    /// </summary>
    public sealed class ToastView
    {
        private const float ShowSeconds = 2.6f;

        // Longer messages (feature intros) stay up long enough to read.
        private const float SecondsPerCharacter = 0.05f;
        private const float GapSeconds = 0.35f;
        private const string VisibleClass = "toast--visible";

        private readonly Label _toast;
        private readonly List<VisualElement> _overlays;
        private readonly Queue<string> _queue = new Queue<string>();
        private float _remaining;
        private float _gap;

        public ToastView(VisualElement root)
        {
            _overlays = root.Query<VisualElement>(className: "overlay").ToList();
            _toast = root.Q<Label>("toast");
            _toast.pickingMode = PickingMode.Ignore;
        }

        public void Enqueue(string message)
        {
            _queue.Enqueue(message);
        }

        public void Clear()
        {
            _queue.Clear();
            _remaining = _gap = 0;
            _toast.RemoveFromClassList(VisibleClass);
        }

        public void Update(float deltaTime)
        {
            if (_queue.Count == 0 && _remaining <= 0f && _gap <= 0f) return;
            foreach (var overlay in _overlays)
                if (!overlay.ClassListContains("hidden")) return;

            if (_remaining > 0f)
            {
                _remaining -= deltaTime;
                if (_remaining <= 0f)
                {
                    _toast.RemoveFromClassList(VisibleClass);
                    _gap = GapSeconds;
                }

                return;
            }

            if (_gap > 0f)
            {
                _gap -= deltaTime;
                return;
            }

            if (_queue.Count > 0)
            {
                _toast.text = _queue.Dequeue();
                _toast.AddToClassList(VisibleClass);
                _remaining = System.Math.Max(ShowSeconds, _toast.text.Length * SecondsPerCharacter);
            }
        }
    }
}
