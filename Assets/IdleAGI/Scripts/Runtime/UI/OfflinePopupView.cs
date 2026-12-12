using System;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;
using IdleAGI.Core.Presentation;
using UnityEngine.UIElements;

namespace IdleAGI.Runtime.UI
{
    /// <summary>"While you were away" summary (GDD: Session, step 1).</summary>
    public sealed class OfflinePopupView
    {
        private readonly VisualElement _overlay;
        private readonly Label _text;
        private readonly Label _funding;
        private readonly Label _compute;
        private readonly Label _research;
        private readonly Label _training;
        private readonly Label _milestone;

        public OfflinePopupView(VisualElement root)
        {
            _overlay = root.Q<VisualElement>("offline-popup");
            _text = root.Q<Label>("offline-text");
            _funding = root.Q<Label>("offline-funding");
            _compute = root.Q<Label>("offline-compute");
            _research = root.Q<Label>("offline-research");
            _training = root.Q<Label>("offline-training");
            _milestone = root.Q<Label>("offline-milestone");
            root.Q<Button>("offline-collect").clicked += () => Collected?.Invoke();
        }

        public event Action Collected;

        public void Show(OfflineReport report, bool scientific, GameText language)
        {
            _text.text = language.Pick("While you were away (", "Abwesend (") + NumberFormatter.FormatDuration(report.AwaySeconds)
                + language.Pick("), your cluster trained for ", "), davon effektiv trainiert ") + NumberFormatter.FormatDuration(report.EffectiveSeconds) + ".";
            _funding.text = "+" + CurrencyFormatter.Format(Currency.Funding, report.FundingGained, scientific);
            _funding.style.display = report.FundingGained > 0d ? DisplayStyle.Flex : DisplayStyle.None;
            _compute.text = "+" + CurrencyFormatter.Format(Currency.Compute, report.ComputeGained, scientific);
            _research.text = "+" + CurrencyFormatter.Format(Currency.Research, report.ResearchGained, scientific);
            _research.style.display = report.ResearchGained > 0d ? DisplayStyle.Flex : DisplayStyle.None;
            _training.text = NumberFormatter.FormatFlop(report.TrainingCompute, scientific) + language.Pick(" went to RL training.", " für RL-Training.");
            _training.style.display = report.TrainingCompute > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _milestone.text = ComputeMilestones.Summary(report.LifetimeBefore, report.LifetimeAfter, scientific, language);
            _milestone.style.display = _milestone.text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            _overlay.RemoveFromClassList("hidden");
        }

        public void Hide()
        {
            _overlay.AddToClassList("hidden");
        }
    }
}
