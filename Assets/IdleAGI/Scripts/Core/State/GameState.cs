using System;
using System.Collections.Generic;

namespace IdleAGI.Core.State
{
    /// <summary>
    /// The mutable state of one run. Plain data only: all rules live in GameSimulation,
    /// so the state can be saved, loaded and inspected without side effects.
    /// </summary>
    public sealed class GameState
    {
        private readonly Dictionary<string, int> _owned = new Dictionary<string, int>(StringComparer.Ordinal);

        public double Compute { get; set; }

        public double Research { get; set; }

        public bool HasPerceptron { get; set; }

        /// <summary>All compute earned this run, spent or not. Drives Capability.</summary>
        public double LifetimeCompute { get; set; }

        public long TotalTaps { get; set; }

        public double PlaySeconds { get; set; }

        public IReadOnlyDictionary<string, int> Owned => _owned;

        public int GetOwned(string generatorId)
        {
            return _owned.TryGetValue(generatorId, out int count) ? count : 0;
        }

        public void SetOwned(string generatorId, int count)
        {
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "Owned count cannot be negative.");
            }

            if (count == 0)
            {
                _owned.Remove(generatorId);
            }
            else
            {
                _owned[generatorId] = count;
            }
        }
    }
}
