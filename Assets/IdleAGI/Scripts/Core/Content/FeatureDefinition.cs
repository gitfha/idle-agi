namespace IdleAGI.Core.Content
{
    /// <summary>Systems that open gradually (Design v2, section 9). Not stored in saves.</summary>
    public enum Feature
    {
        UpgradesTab = 0,
        ResearchSection = 1,
        BulkBuy = 2,
        BenchmarksTab = 3,
        TrainingTab = 4,
        ArchiveTab = 5,
        SafetySection = 6,
        PaperDrops = 7,
    }

    public enum FeatureUnlockKind
    {
        TotalTaps = 0,
        Intelligence = 1,
        Era = 2,
        HardwareOwned = 3,

        /// <summary>Amount = breakthroughs bought.</summary>
        BreakthroughsOwned = 4,
    }

    /// <summary>
    /// One entry of the unlock schedule. Every condition only ever grows, so whether a feature is open
    /// can always be worked out from the state: nothing extra needs saving.
    /// </summary>
    public sealed class FeatureDefinition
    {
        public FeatureDefinition(Feature feature, FeatureUnlockKind kind, double amount, string intro)
        {
            Feature = feature;
            Kind = kind;
            Amount = amount;
            Intro = intro;
        }

        public Feature Feature { get; }

        public FeatureUnlockKind Kind { get; }

        public double Amount { get; }

        /// <summary>One-time message shown when the feature opens.</summary>
        public string Intro { get; }
    }
}
