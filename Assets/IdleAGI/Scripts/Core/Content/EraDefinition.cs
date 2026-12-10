namespace IdleAGI.Core.Content
{
    /// <summary>One of the seven eras (GDD: Eras and breakthroughs).</summary>
    public sealed class EraDefinition
    {
        public EraDefinition(int index, string displayName, double capabilityThreshold)
        {
            Index = index;
            DisplayName = displayName;
            CapabilityThreshold = capabilityThreshold;
        }

        public int Index { get; }

        public string DisplayName { get; }

        /// <summary>Capability needed to enter this era.</summary>
        public double CapabilityThreshold { get; }
    }
}
