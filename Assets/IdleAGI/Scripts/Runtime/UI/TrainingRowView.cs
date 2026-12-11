using System;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One domain on the Training tab: name, its share of RL with - and + focus buttons, and what RL gave it.</summary>
    public sealed class TrainingRowView
    {
        private readonly Label _title;
        private readonly Label _share;
        private readonly Label _benefit;
        private readonly Label _bonus;
        private readonly Button _less;
        private readonly Button _more;

        public TrainingRowView()
        {
            Root = new VisualElement();
            Root.AddToClassList("training-row");

            var text = new VisualElement();
            text.AddToClassList("training-row__text");
            _title = new Label();
            _title.AddToClassList("training-row__title");
            _bonus = new Label();
            _bonus.AddToClassList("training-row__bonus");
            text.Add(_title);
            _benefit = new Label();
            _benefit.AddToClassList("training-benefit");
            text.Add(_benefit);
            text.Add(_bonus);

            _less = new Button(() => FocusChanged?.Invoke(-1)) { text = "-" };
            _less.AddToClassList("training-row__button");
            _share = new Label();
            _share.AddToClassList("training-row__share");
            _more = new Button(() => FocusChanged?.Invoke(1)) { text = "+" };
            _more.AddToClassList("training-row__button");

            Root.Add(text);
            Root.Add(_less);
            Root.Add(_share);
            Root.Add(_more);
        }

        /// <summary>-1 or +1 focus.</summary>
        public event Action<int> FocusChanged;

        public VisualElement Root { get; }

        public void Render(TrainingRowState state)
        {
            Root.EnableInClassList("training-row--locked", !state.IsOpen);
            _title.text = state.Title;
            _benefit.text = state.Benefit;
            _benefit.style.display = state.IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            _bonus.text = state.RlBonus;
            _share.text = state.Share;
            DisplayStyle controls = state.IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            _less.style.display = controls;
            _share.style.display = controls;
            _more.style.display = controls;
            _less.SetEnabled(state.CanDecrease);
            _more.SetEnabled(state.CanIncrease);
        }
    }
}
