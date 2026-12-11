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
        private readonly HashSet<string> _upgrades = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, double> _rlCapability = new Dictionary<string, double>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _rlFocus = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, double> _freshness = new Dictionary<string, double>(StringComparer.Ordinal);
        private readonly Dictionary<string, double> _practice = new Dictionary<string, double>(StringComparer.Ordinal);
        private readonly HashSet<string> _seenStory = new HashSet<string>(StringComparer.Ordinal);
        private readonly List<string> _pendingStory = new List<string>();

        public double Compute { get; set; }

        public double Research { get; set; }

        public double Funding { get; set; }

        /// <summary>All compute earned this run, spent or not. Drives Intelligence.</summary>
        public double LifetimeCompute { get; set; }

        public long TotalTaps { get; set; }

        public double PlaySeconds { get; set; }

        public IReadOnlyDictionary<string, int> Owned => _owned;

        public IReadOnlyCollection<string> PurchasedUpgrades => _upgrades;

        /// <summary>All compute spent on RL so far (it also counts in <see cref="LifetimeCompute"/>).</summary>
        public double RlCompute { get; set; }

        /// <summary>Capability gained from RL compute, per domain id.</summary>
        public IReadOnlyDictionary<string, double> RlCapability => _rlCapability;

        /// <summary>RL focus weights per domain id; a missing domain has the default weight.</summary>
        public IReadOnlyDictionary<string, int> RlFocus => _rlFocus;

        /// <summary>Minigame freshness per domain id (1 = full reward); missing means fresh.</summary>
        public IReadOnlyDictionary<string, double> Freshness => _freshness;

        /// <summary>Story beats that have arrived (answered or not), by id.</summary>
        public IReadOnlyCollection<string> SeenStory => _seenStory;

        /// <summary>Story beats waiting in the inbox, oldest first.</summary>
        public IReadOnlyList<string> PendingStory => _pendingStory;

        /// <summary>
        /// False for saves from before story beats existed: the simulation then marks beats whose
        /// conditions are already met as seen, so an old save is not flooded with messages.
        /// </summary>
        public bool StoryStarted { get; set; } = true;

        /// <summary>The running rival event, or null.</summary>
        public RivalChallenge Rival { get; set; }

        /// <summary>Play time until the next rival event; below 0 means "not scheduled yet".</summary>
        public double NextRivalInSeconds { get; set; } = -1d;

        public bool HasSeenStory(string id)
        {
            return _seenStory.Contains(id);
        }

        /// <summary>Marks a beat as arrived; adds it to the inbox unless <paramref name="pending"/> is false.</summary>
        public void AddStory(string id, bool pending)
        {
            if (_seenStory.Add(id) && pending)
            {
                _pendingStory.Add(id);
            }
        }

        public bool RemovePendingStory(string id)
        {
            return _pendingStory.Remove(id);
        }

        /// <summary>Capability gained from minigames ("practice"), per domain id.</summary>
        public IReadOnlyDictionary<string, double> Practice => _practice;

        public double GetPractice(string domainId)
        {
            return _practice.TryGetValue(domainId, out double value) ? value : 0d;
        }

        public void SetPractice(string domainId, double value)
        {
            _practice[domainId] = Math.Max(0d, value);
        }

        public double GetRlCapability(string domainId)
        {
            return _rlCapability.TryGetValue(domainId, out double value) ? value : 0d;
        }

        public void SetRlCapability(string domainId, double value)
        {
            _rlCapability[domainId] = Math.Max(0d, value);
        }

        public int GetRlFocus(string domainId, int defaultWeight)
        {
            return _rlFocus.TryGetValue(domainId, out int weight) ? weight : defaultWeight;
        }

        public void SetRlFocus(string domainId, int weight)
        {
            _rlFocus[domainId] = Math.Max(0, weight);
        }

        public double GetFreshness(string domainId)
        {
            return _freshness.TryGetValue(domainId, out double value) ? value : 1d;
        }

        public void SetFreshness(string domainId, double value)
        {
            double clamped = Math.Max(0d, Math.Min(1d, value));
            if (clamped >= 1d)
            {
                _freshness.Remove(domainId);
            }
            else
            {
                _freshness[domainId] = clamped;
            }
        }

        /// <summary>Increments whenever the set of upgrades changes, so derived values know to recompute.</summary>
        public int UpgradesVersion { get; private set; }

        public bool HasUpgrade(string upgradeId)
        {
            return _upgrades.Contains(upgradeId);
        }

        public void AddUpgrade(string upgradeId)
        {
            if (_upgrades.Add(upgradeId))
            {
                UpgradesVersion++;
            }
        }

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
