using System;
using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Economy;
using IdleAGI.Core.Numbers;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>
    /// The centre panel: how smart the model is, how close the next era is, and how much
    /// training (compute) the next point of Intelligence takes.
    /// </summary>
    public readonly struct IntelligenceProgress
    {
        private IntelligenceProgress(string value, float eraProgress, string nextEraLabel, string nextPointLabel, string explainer)
        {
            Value = value;
            EraProgress = eraProgress;
            NextEraLabel = nextEraLabel;
            NextPointLabel = nextPointLabel;
            Explainer = explainer;
        }

        /// <summary>Intelligence with one decimal, truncated (e.g. "12.1").</summary>
        public string Value { get; }

        /// <summary>0..1 progress from the current era's threshold to the next one; 1 in the final era.</summary>
        public float EraProgress { get; }

        public string NextEraLabel { get; }

        public string NextPointLabel { get; }

        /// <summary>Long-press text: the scaling law in one line.</summary>
        public string Explainer { get; }

        public static IntelligenceProgress Create(GameSimulation sim, bool scientific, GameText text = null)
        {
            text ??= GameText.English;
            double intelligence = sim.Intelligence;
            string value = (Math.Floor(intelligence * 10d) / 10d).ToString("F1", CultureInfo.InvariantCulture);

            int era = sim.CurrentEra;
            float progress;
            string nextEra;
            if (era + 1 < sim.Content.Eras.Count)
            {
                EraDefinition current = sim.Content.Eras[era];
                EraDefinition next = sim.Content.Eras[era + 1];
                double span = next.IntelligenceThreshold - current.IntelligenceThreshold;
                progress = (float)Math.Max(0d, Math.Min(1d, (intelligence - current.IntelligenceThreshold) / span));
                nextEra = text.Pick("Next: ", "Bald: ") + text.Era(next) + text.Pick(" at ", " ab ")
                    + next.IntelligenceThreshold.ToString("0.#", CultureInfo.InvariantCulture);
            }
            else
            {
                progress = 1f;
                nextEra = text.Pick("Final era reached", "Letzte Ära erreicht");
            }

            double nextPoint = Math.Floor(intelligence) + 1d;
            double remaining = Math.Max(0d, sim.LifetimeComputeForIntelligence(nextPoint) - sim.State.LifetimeCompute);
            string nextPointLabel = text.Pick("Next point: ", "Nächster Punkt in ") + CurrencyFormatter.Format(Currency.Compute, remaining, scientific) + text.Pick(" more training", "");
            double factor = Math.Pow(10d, 1d / sim.Balance.IntelligenceScale);
            string explainer = text.Pick("Every point of Intelligence needs about ", "Jeder Intelligenzpunkt braucht etwa ")
                + factor.ToString("0.#", CultureInfo.InvariantCulture) + text.Pick("x more total training compute than the last.", "-mal so viel Rechenarbeit wie der letzte.");

            return new IntelligenceProgress(value, progress, nextEra, nextPointLabel, explainer);
        }
    }
}
