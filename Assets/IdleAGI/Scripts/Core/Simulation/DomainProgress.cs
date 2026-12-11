using System;
using IdleAGI.Core.Content;

namespace IdleAGI.Core.Simulation
{
    /// <summary>Where the model stands in one domain: capability, ladder position and effect.</summary>
    public readonly struct DomainProgress
    {
        private DomainProgress(DomainDefinition domain, bool isOpen, double capability)
        {
            Domain = domain;
            IsOpen = isOpen;
            Capability = capability;

            int saturated = 0;
            double floor = 0d;
            while (saturated < domain.Benchmarks.Count && capability >= domain.Benchmarks[saturated].CapabilityToSaturate)
            {
                floor = domain.Benchmarks[saturated].CapabilityToSaturate;
                saturated++;
            }

            Saturated = saturated;
            if (saturated < domain.Benchmarks.Count)
            {
                double ceiling = domain.Benchmarks[saturated].CapabilityToSaturate;
                CurrentScore = Math.Max(0d, (capability - floor) / (ceiling - floor));
            }
            else
            {
                CurrentScore = 1d;
            }
        }

        public DomainDefinition Domain { get; }

        public bool IsOpen { get; }

        /// <summary>Raw skill: (Intelligence above the opening era's threshold) x aptitude, plus RL.</summary>
        public double Capability { get; }

        /// <summary>Number of benchmarks at 100%.</summary>
        public int Saturated { get; }

        /// <summary>Score on the current (first unsaturated) benchmark, 0..1. 1 when the ladder is complete.</summary>
        public double CurrentScore { get; }

        public bool IsComplete => Saturated >= Domain.Benchmarks.Count;

        /// <summary>The benchmark being worked on, or the last one when the ladder is complete.</summary>
        public BenchmarkDefinition CurrentBenchmark => Domain.Benchmarks[Math.Min(Saturated, Domain.Benchmarks.Count - 1)];

        /// <summary>Ladder position: saturated benchmarks plus progress on the current one (0..ladder length).</summary>
        public double Level => IsComplete ? Saturated : Saturated + CurrentScore;

        /// <summary>Level as a share of the whole ladder (0..1): the radar chart radius.</summary>
        public double LadderShare => Level / Domain.Benchmarks.Count;

        /// <summary>Effect strength, e.g. 0.67 = +67% revenue or Research.</summary>
        public double EffectBonus => IsOpen ? Level * Domain.EffectPerLevel : 0d;

        /// <summary>The ladder position a given skill would have (e.g. a rival's announced score).</summary>
        public static DomainProgress FromCapability(DomainDefinition domain, double capability)
        {
            return new DomainProgress(domain, true, Math.Max(0d, capability));
        }

        public static DomainProgress Create(DomainDefinition domain, double intelligence, double openThreshold, bool isOpen, double rlCapability = 0d)
        {
            double capability = isOpen ? Math.Max(0d, intelligence - openThreshold) * domain.Aptitude + Math.Max(0d, rlCapability) : 0d;
            return new DomainProgress(domain, isOpen, capability);
        }
    }
}
