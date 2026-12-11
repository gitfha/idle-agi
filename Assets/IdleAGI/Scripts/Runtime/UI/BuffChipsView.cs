using System.Collections.Generic;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>Small chips above the tab bar for each running buff, e.g. "Compute ×3 · 24s".</summary>
    public sealed class BuffChipsView
    {
        private readonly VisualElement _container;
        private readonly List<Label> _chips = new List<Label>();

        public BuffChipsView(VisualElement root)
        {
            _container = root.Q<VisualElement>("buff-chips");
        }

        public void Render(GameSimulation sim)
        {
            IReadOnlyList<ActiveBuff> active = sim.Buffs.Active;
            while (_chips.Count < active.Count)
            {
                var chip = new Label();
                chip.AddToClassList("buff-chip");
                chip.pickingMode = PickingMode.Ignore;
                _chips.Add(chip);
                _container.Add(chip);
            }

            for (int i = 0; i < _chips.Count; i++)
            {
                bool visible = i < active.Count;
                _chips[i].style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
                if (visible)
                {
                    string text = PaperText.Chip(active[i]);
                    if (_chips[i].text != text)
                    {
                        _chips[i].text = text;
                    }

                    _chips[i].EnableInClassList("buff-chip--debuff", active[i].Definition.Multiplier < 1d);
                }
            }
        }
    }
}
