namespace IdleAGI.Core.Simulation
{
    /// <summary>What a finished minigame gave.</summary>
    public readonly struct MinigameReward
    {
        public MinigameReward(double score, double freshness, double capability, double practice, double limit)
        {
            Score = score;
            Freshness = freshness;
            Capability = capability;
            Practice = practice;
            Limit = limit;
        }

        /// <summary>The run's score, 0..1.</summary>
        public double Score { get; }

        /// <summary>Freshness the reward was multiplied by (below 1 = reward hacking).</summary>
        public double Freshness { get; }

        /// <summary>Capability added to the domain.</summary>
        public double Capability { get; }

        /// <summary>The domain's practice skill after the run.</summary>
        public double Practice { get; }

        /// <summary>The practice limit at the time of the run.</summary>
        public double Limit { get; }
    }
}
