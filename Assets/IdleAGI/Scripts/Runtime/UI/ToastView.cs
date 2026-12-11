using System.Collections.Generic;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// Banners under the header, over every page ("New era", later: compute milestones).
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
        private readonly Queue<string> _queue = new Queue<string>();
        private float _remaining;
        private float _gap;

        public ToastView(VisualElement root)
        {
            _toast = root.Q<Label>("toast");
            _toast.pickingMode = PickingMode.Ignore;
        }

        public void Enqueue(string message)
        {
            _queue.Enqueue(message);
        }

        public void Update(float deltaTime)
        {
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
