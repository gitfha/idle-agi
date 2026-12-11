namespace IdleAGI.Core.Simulation
{
    /// <summary>How a rival event ended.</summary>
    public enum RivalOutcome
    {
        /// <summary>Catch-up: the domain beat the rival's score (rewarded).</summary>
        Beaten = 0,

        /// <summary>Catch-up: the player paid for a counter-launch.</summary>
        CounterLaunched = 1,

        /// <summary>The event ran its course.</summary>
        Faded = 2,
    }
}
