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
        private const string FlashClass = "row--flash";
        private const long FlashMs = 120;

        private readonly Label _title;
        private readonly Label _detail;
        private readonly Label _preview;
        private readonly Image _icon;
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
            _preview = new Label();
            _preview.AddToClassList("purchase-preview");
            text.Add(_preview);
            _icon = PixelIcon.Create(generator.Id);
            Root.Add(_icon);

            _buy = new Button(() => BuyClicked?.Invoke(Generator));
            _buy.AddToClassList("row__buy");

            Root.Add(text);
            Root.Add(_buy);

            var longPress = new LongPressGesture(text);
            longPress.Pressed += anchor => LongPressed?.Invoke(this);
            longPress.Released += () => LongPressReleased?.Invoke();
        }

        public event Action<GeneratorDefinition> BuyClicked;

        public event Action<GeneratorRowView> LongPressed;

        public event Action LongPressReleased;

        /// <summary>True when the row currently shows "???" (not yet unlocked).</summary>
        public bool IsLocked => _hasRendered && _lastState.IsLocked;

        public GeneratorDefinition Generator { get; }

        public VisualElement Root { get; }

        public void Flash()
        {
            Root.AddToClassList(FlashClass);
            Root.schedule.Execute(() => Root.RemoveFromClassList(FlashClass)).ExecuteLater(FlashMs);
        }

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
            _icon.style.display = state.IsLocked ? DisplayStyle.None : DisplayStyle.Flex;
            _preview.text = state.Preview;
            _preview.style.display = state.IsLocked ? DisplayStyle.None : DisplayStyle.Flex;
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
                && a.Preview == b.Preview
                && a.BuyLabel == b.BuyLabel
                && a.CostLabel == b.CostLabel;
        }
    }
}
