using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// One domain on the Benchmarks tab: name, current benchmark, a bar with one segment per benchmark
    /// (filled to the same level as the radar), and its effect.
    /// </summary>
    public sealed class DomainRowView
    {
        private readonly Label _title;
        private readonly Label _benchmark;
        private readonly VisualElement _bar;
        private readonly VisualElement _fill;
        private int _ticks;
        private readonly Label _effect;
        private readonly Label _rival;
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

            _bar = new VisualElement();
            _bar.AddToClassList("domain__bar");
            _fill = new VisualElement();
            _fill.AddToClassList("domain__bar-fill");
            _bar.Add(_fill);

            _effect = new Label();
            _effect.AddToClassList("domain__effect");

            Root.Add(top);
            Root.Add(_bar);
            _rival = new Label();
            _rival.AddToClassList("domain__rival");

            Root.Add(_effect);
            Root.Add(_rival);
        }

        public bool IsRival => !string.IsNullOrEmpty(_last.Rival);

        public VisualElement Root { get; }

        public void Render(DomainRowState state)
        {
            if (_hasRendered && state.Benchmark == _last.Benchmark && state.Effect == _last.Effect && state.Title == _last.Title
                && state.Rival == _last.Rival && state.RadarValue == _last.RadarValue)
            {
                return;
            }

            _hasRendered = true;
            _last = state;
            Root.EnableInClassList("domain--locked", !state.IsOpen);
            _title.text = state.Title;
            _benchmark.text = state.Benchmark;
            _fill.style.width = Length.Percent((float)(state.RadarValue * 100d));
            EnsureTicks(state.Rungs);
            _effect.text = state.Effect;
            _effect.style.display = state.IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            Root.EnableInClassList("domain--rival", !string.IsNullOrEmpty(state.Rival));
            _rival.text = state.Rival;
            _rival.style.display = string.IsNullOrEmpty(state.Rival) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        // Thin dividers between the benchmark segments, drawn over the fill.
        private void EnsureTicks(int rungs)
        {
            if (_ticks == rungs || rungs < 2)
            {
                return;
            }

            _ticks = rungs;
            for (int i = 1; i < rungs; i++)
            {
                var tick = new VisualElement();
                tick.AddToClassList("domain__bar-tick");
                tick.style.left = Length.Percent(100f * i / rungs);
                tick.pickingMode = PickingMode.Ignore;
                _bar.Add(tick);
            }
        }
    }
}
