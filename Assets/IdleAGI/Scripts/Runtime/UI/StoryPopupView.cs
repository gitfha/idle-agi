using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.Presentation;
using IdleAGI.Core.Simulation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// One inbox message: who it is from, the text, and a button per choice with what it gives.
    /// "Later" closes it and leaves it in the inbox.
    /// </summary>
    public sealed class StoryPopupView
    {
        private readonly VisualElement _overlay;
        private readonly Label _speaker;
        private readonly Label _text;
        private readonly VisualElement _choices;
        private readonly List<Button> _buttons = new List<Button>();
        private readonly List<Label> _labels = new List<Label>();
        private readonly List<Label> _effects = new List<Label>();
        private StoryEventDefinition _story;

        public StoryPopupView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("story-popup");
            _speaker = root.Q<Label>("story-speaker");
            _text = root.Q<Label>("story-text");
            _choices = root.Q<VisualElement>("story-choices");
            root.Q<Button>("story-later").clicked += Hide;
        }

        /// <summary>The player picked a choice (story, choice index).</summary>
        public event Action<StoryEventDefinition, int> ChoicePicked;

        public bool IsOpen => _story != null;

        public void Show(GameSimulation sim, StoryEventDefinition story, bool scientific)
        {
            _story = story;
            _speaker.text = story.Speaker.ToUpperInvariant();
            _text.text = story.Text;
            for (int i = 0; i < story.Choices.Count; i++)
            {
                EnsureButton(i);
                StoryChoice choice = story.Choices[i];
                _labels[i].text = choice.Label;
                string effects = StoryText.Effects(sim, choice, scientific);
                _effects[i].text = effects;
                _effects[i].style.display = string.IsNullOrEmpty(effects) ? DisplayStyle.None : DisplayStyle.Flex;
                _buttons[i].style.display = DisplayStyle.Flex;
            }

            for (int i = story.Choices.Count; i < _buttons.Count; i++)
            {
                _buttons[i].style.display = DisplayStyle.None;
            }

            _overlay.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _story = null;
            _overlay.AddToClassList("hidden");
        }

        private void EnsureButton(int index)
        {
            while (_buttons.Count <= index)
            {
                int choiceIndex = _buttons.Count;
                var button = new Button(() =>
                {
                    if (_story != null)
                    {
                        ChoicePicked?.Invoke(_story, choiceIndex);
                    }
                });
                button.text = string.Empty;
                button.AddToClassList("story-choice");
                var label = new Label();
                label.AddToClassList("story-choice__label");
                label.pickingMode = PickingMode.Ignore;
                var effects = new Label();
                effects.AddToClassList("story-choice__effects");
                effects.pickingMode = PickingMode.Ignore;
                button.Add(label);
                button.Add(effects);
                _choices.Add(button);
                _buttons.Add(button);
                _labels.Add(label);
                _effects.Add(effects);
            }
        }
    }
}
