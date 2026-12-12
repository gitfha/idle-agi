using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>What a teased (not yet open) feature shows: "???" and a hint about when it opens.</summary>
    public static class FeatureTeaser
    {
        public const string Label = "???";

        public static string Hint(GameSimulation sim, FeatureDefinition feature, GameText text = null)
        {
            text ??= GameText.English;
            string amount = feature.Amount.ToString("0", CultureInfo.InvariantCulture);
            switch (feature.Kind)
            {
                case FeatureUnlockKind.TotalTaps:
                    return text.Pick("Tap the model to get started.", "Tippe auf das Modell, um zu starten.");
                case FeatureUnlockKind.Intelligence:
                    return text.Pick("Opens at Intelligence ", "Ab Intelligenz ") + amount + ".";
                case FeatureUnlockKind.Era:
                    return text.Pick("Opens in ", "Verfügbar ab ") + text.Era(sim.Content.Eras[(int)feature.Amount]) + ".";
                case FeatureUnlockKind.HardwareOwned:
                    return text.Pick("Opens when you own " + amount + " hardware.", "Kaufe insgesamt " + amount + " Geräte.");
                case FeatureUnlockKind.BreakthroughsOwned:
                    return text.Pick("Opens with your first breakthrough (Research section).", "Ab deinem ersten Durchbruch in der Forschung.");
                default:
                    return string.Empty;
            }
        }
    }
}
