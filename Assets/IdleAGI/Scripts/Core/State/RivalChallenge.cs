namespace IdleAGI.Core.State
{
    /// <summary>A running rival event (saved). Data only; the rules are in GameSimulation.</summary>
    public sealed class RivalChallenge
    {
        /// <summary>"A big tech giant".</summary>
        public string RivalName { get; set; } = string.Empty;

        /// <summary>The domain the rival announced a score in.</summary>
        public string DomainId { get; set; } = string.Empty;

        /// <summary>Catch-up version: the skill needed to beat the rival's score.</summary>
        public double TargetCapability { get; set; }

        public double RemainingSeconds { get; set; }

        /// <summary>Funding multiplier while it runs (e.g. 0.75).</summary>
        public double FundingMultiplier { get; set; } = 1d;

        /// <summary>True for the catch-up version (ends early when beaten).</summary>
        public bool CatchUp { get; set; }
    }
}
