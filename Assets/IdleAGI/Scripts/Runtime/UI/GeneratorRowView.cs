using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One shop row, built in code because the list is driven by content.</summary>
    public sealed class GeneratorRowView
    {
        private const string LockedClass = "row--locked";

        private readonly Label _title;
        private readonly Label _detail;
        private readonly Button _buy;
        private GeneratorRowState _lastState;
        private bool _hasRendered;

        public GeneratorRowView(GeneratorDefinition generator)
        {
            Generator = generator;

            Root = new VisualElement();
            Root.AddToClassList("row");

            var text = new VisualElement();
            text.AddToClassList("row__text");
            _title = new Label();
            _title.AddToClassList("row__title");
            _detail = new Label();
            _detail.AddToClassList("row__detail");
            text.Add(_title);
            text.Add(_detail);

            _buy = new Button(() => BuyClicked?.Invoke(Generator));
            _buy.AddToClassList("row__buy");

            Root.Add(text);
            Root.Add(_buy);
        }

        public event Action<GeneratorDefinition> BuyClicked;

        public GeneratorDefinition Generator { get; }

        public VisualElement Root { get; }

        public void SetVisible(bool visible)
        {
            Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Render(GeneratorRowState state)
        {
            // Skip identical frames: avoids re-layout work 10x per second for rows that did not change.
            if (_hasRendered && Same(state, _lastState))
            {
                return;
            }

            _hasRendered = true;
            _lastState = state;

            Root.EnableInClassList(LockedClass, state.IsLocked);
            _title.text = state.Title;
            _detail.text = state.Detail;
            _buy.text = state.BuyLabel + "\n" + state.CostLabel;
            _buy.SetEnabled(state.CanBuy);
        }

        private static bool Same(GeneratorRowState a, GeneratorRowState b)
        {
            return a.IsLocked == b.IsLocked
                && a.CanBuy == b.CanBuy
                && a.Title == b.Title
                && a.Detail == b.Detail
                && a.BuyLabel == b.BuyLabel
                && a.CostLabel == b.CostLabel;
        }
    }
}
