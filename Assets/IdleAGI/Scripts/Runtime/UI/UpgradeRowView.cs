using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One upgrade in the shop. Shown only while the upgrade is unlocked and not yet bought.</summary>
    public sealed class UpgradeRowView
    {
        private readonly Label _kicker;
        private readonly Label _title;
        private readonly Label _effect;
        private readonly Button _buy;
        private UpgradeRowState _lastState;
        private bool _hasRendered;

        public UpgradeRowView(UpgradeDefinition upgrade)
        {
            Upgrade = upgrade;

            Root = new VisualElement();
            Root.AddToClassList("row");
            Root.AddToClassList("row--upgrade");
            Root.EnableInClassList("row--breakthrough", upgrade.IsBreakthrough);

            var text = new VisualElement();
            text.AddToClassList("row__text");
            _kicker = new Label();
            _kicker.AddToClassList("row__kicker");
            _kicker.style.display = upgrade.IsBreakthrough ? DisplayStyle.Flex : DisplayStyle.None;
            _title = new Label();
            _title.AddToClassList("row__title");
            _effect = new Label();
            _effect.AddToClassList("row__detail");
            _effect.AddToClassList("row__effect");
            text.Add(_kicker);
            text.Add(_title);
            text.Add(_effect);

            _buy = new Button(() => BuyClicked?.Invoke(Upgrade));
            _buy.AddToClassList("row__buy");

            if (upgrade.IsBreakthrough) Root.Add(PixelIcon.Create(upgrade.Id));
            Root.Add(text);
            Root.Add(_buy);

            var longPress = new LongPressGesture(text);
            longPress.Pressed += anchor => LongPressed?.Invoke(this);
            longPress.Released += () => LongPressReleased?.Invoke();
        }

        public event Action<UpgradeDefinition> BuyClicked;

        public event Action<UpgradeRowView> LongPressed;

        public event Action LongPressReleased;

        public UpgradeDefinition Upgrade { get; }

        public VisualElement Root { get; }

        public void SetVisible(bool visible)
        {
            Root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void Render(UpgradeRowState state)
        {
            if (_hasRendered
                && state.BuyLabel == _lastState.BuyLabel
                && state.Title == _lastState.Title
                && state.Kicker == _lastState.Kicker
                && state.CanBuy == _lastState.CanBuy
                && state.CostLabel == _lastState.CostLabel
                && state.Effect == _lastState.Effect)
            {
                return;
            }

            _hasRendered = true;
            _lastState = state;
            _kicker.text = state.Kicker;
            _title.text = state.Title;
            _effect.text = state.Effect;
            _buy.text = state.BuyLabel;
            _buy.SetEnabled(state.CanBuy);
        }
    }
}
