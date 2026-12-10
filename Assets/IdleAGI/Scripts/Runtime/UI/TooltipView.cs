using UnityEngine;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>A small explainer bubble shown next to a long-pressed element.</summary>
    public sealed class TooltipView
    {
        private const float Gap = 4f;
        private const float MinSpaceAbove = 90f;

        private readonly VisualElement _app;
        private readonly VisualElement _tooltip;
        private readonly Label _title;
        private readonly Label _body;

        public TooltipView(VisualElement root)
        {
            _app = root.Q<VisualElement>("app");
            _tooltip = root.Q<VisualElement>("tooltip");
            _title = root.Q<Label>("tooltip-title");
            _body = root.Q<Label>("tooltip-body");
            _tooltip.pickingMode = PickingMode.Ignore;
        }

        /// <summary>Shows the tooltip above the anchor, or below it when there is no room above.</summary>
        public void Show(VisualElement anchor, string title, string body)
        {
            _title.text = title;
            _body.text = body;

            Rect bounds = anchor.worldBound;
            Vector2 topLeft = _app.WorldToLocal(bounds.min);
            Vector2 bottomRight = _app.WorldToLocal(bounds.max);

            if (topLeft.y >= MinSpaceAbove)
            {
                _tooltip.style.top = StyleKeyword.Auto;
                _tooltip.style.bottom = GameUI.VirtualHeight - topLeft.y + Gap;
            }
            else
            {
                _tooltip.style.bottom = StyleKeyword.Auto;
                _tooltip.style.top = bottomRight.y + Gap;
            }

            _tooltip.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _tooltip.AddToClassList("hidden");
        }
    }
}
