using System;
using IdleAGI.Core.Content;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>
    /// The "Eureka!" card after a breakthrough (GDD): a pulsing headline, then name, REAL/SPECULATIVE tag,
    /// the card text and its effect. The card is kept in the Archive.
    /// </summary>
    public sealed class EurekaView
    {
        private const long PulseMilliseconds = 180;
        private const int Pulses = 6;

        private readonly VisualElement _overlay;
        private readonly VisualElement _emblem;
        private readonly Label _headline;
        private readonly Label _title;
        private readonly Label _tag;
        private readonly Label _text;
        private readonly Label _effect;

        public EurekaView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("eureka-popup");
            _emblem = root.Q<VisualElement>("eureka-emblem");
            _headline = root.Q<Label>("eureka-headline");
            _title = root.Q<Label>("eureka-title");
            _tag = root.Q<Label>("eureka-tag");
            _text = root.Q<Label>("eureka-text");
            _effect = root.Q<Label>("eureka-effect");
            root.Q<Button>("eureka-close").clicked += Hide;
        }

        public void Show(ContentCatalog content, UpgradeDefinition breakthrough, GameText language)
        {
            _emblem.Clear();
            _emblem.Add(PixelIcon.Create(breakthrough.Id));
            _title.text = language.Get(breakthrough.Id, breakthrough.DisplayName);
            _tag.text = BreakthroughText.Tag(breakthrough.Breakthrough, language);
            _tag.EnableInClassList("eureka__tag--speculative", breakthrough.Breakthrough.Tag == BreakthroughTag.Speculative);
            _text.text = language.Get(breakthrough.Id + ".text", breakthrough.Breakthrough.Text);
            _effect.text = UpgradeRowState.DescribeEffects(content, breakthrough, language);
            _overlay.RemoveFromClassList("hidden");

            // A short pixel-style flash: the headline blinks between two colours a few times.
            int step = 0;
            _headline.RemoveFromClassList("eureka__headline--flash");
            _headline.schedule.Execute(() =>
            {
                step++;
                _headline.EnableInClassList("eureka__headline--flash", step % 2 == 1);
            }).Every(PulseMilliseconds).Until(() => step >= Pulses);
        }

        public void Hide()
        {
            _overlay.AddToClassList("hidden");
        }
    }
}
