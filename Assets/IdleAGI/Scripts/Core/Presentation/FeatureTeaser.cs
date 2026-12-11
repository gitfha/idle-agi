using System.Globalization;
using IdleAGI.Core.Content;
using IdleAGI.Core.Simulation;

namespace IdleAGI.Core.Presentation
{
    /// <summary>What a teased (not yet open) feature shows: "???" and a hint about when it opens.</summary>
    public static class FeatureTeaser
    {
        public const string Label = "???";

        public static string Hint(GameSimulation sim, FeatureDefinition feature)
        {
            string amount = feature.Amount.ToString("0", CultureInfo.InvariantCulture);
            switch (feature.Kind)
            {
                case FeatureUnlockKind.TotalTaps:
                    return "Tap the model to get started.";
                case FeatureUnlockKind.Intelligence:
                    return "Opens at Intelligence " + amount + ".";
                case FeatureUnlockKind.Era:
                    return "Opens in " + sim.Content.Eras[(int)feature.Amount].DisplayName + ".";
                case FeatureUnlockKind.HardwareOwned:
                    return "Opens when you own " + amount + " hardware.";
                case FeatureUnlockKind.BreakthroughsOwned:
                    return "Opens with your first breakthrough (Research section).";
                default:
                    return string.Empty;
            }
        }
    }
}
