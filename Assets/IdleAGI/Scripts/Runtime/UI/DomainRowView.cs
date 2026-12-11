using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>One domain on the Benchmarks tab: name, current benchmark with a bar, and its effect.</summary>
    public sealed class DomainRowView
    {
        private readonly Label _title;
        private readonly Label _benchmark;
        private readonly VisualElement _fill;
        private readonly Label _effect;
        private DomainRowState _last;
        private bool _hasRendered;

        public DomainRowView()
        {
            Root = new VisualElement();
            Root.AddToClassList("domain");

            var top = new VisualElement();
            top.AddToClassList("domain__top");
            _title = new Label();
            _title.AddToClassList("domain__title");
            _benchmark = new Label();
            _benchmark.AddToClassList("domain__benchmark");
            top.Add(_title);
            top.Add(_benchmark);

            var bar = new VisualElement();
            bar.AddToClassList("domain__bar");
            _fill = new VisualElement();
            _fill.AddToClassList("domain__bar-fill");
            bar.Add(_fill);

            _effect = new Label();
            _effect.AddToClassList("domain__effect");

            Root.Add(top);
            Root.Add(bar);
            Root.Add(_effect);
        }

        public VisualElement Root { get; }

        public void Render(DomainRowState state)
        {
            if (_hasRendered && state.Benchmark == _last.Benchmark && state.Effect == _last.Effect && state.Title == _last.Title)
            {
                return;
            }

            _hasRendered = true;
            _last = state;
            Root.EnableInClassList("domain--locked", !state.IsOpen);
            _title.text = state.Title;
            _benchmark.text = state.Benchmark;
            _fill.style.width = Length.Percent((float)(state.Score * 100d));
            _effect.text = state.Effect;
            _effect.style.display = state.IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
