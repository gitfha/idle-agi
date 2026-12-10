namespace IdleAGI.Core.Content
{
    /// <summary>One of the seven eras (GDD: Eras and breakthroughs).</summary>
    public sealed class EraDefinition
    {
        public EraDefinition(int index, string displayName, double intelligenceThreshold)
        {
            Index = index;
            DisplayName = displayName;
            IntelligenceThreshold = intelligenceThreshold;
        }

        public int Index { get; }

        public string DisplayName { get; }

        /// <summary>Intelligence needed to enter this era.</summary>
        public double IntelligenceThreshold { get; }
    }
}
