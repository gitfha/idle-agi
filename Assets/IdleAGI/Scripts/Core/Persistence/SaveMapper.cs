using System;
using System.Collections.Generic;
using IdleAGI.Core.Content;
using IdleAGI.Core.State;

namespace IdleAGI.Core.Persistence
{
    /// <summary>Converts between live state and save snapshots, defending against bad or old data.</summary>
    public static class SaveMapper
    {
        public static SaveData ToSaveData(GameState state, DateTime utcNow)
        {
            var owned = new List<OwnedEntry>(state.Owned.Count);
            foreach (KeyValuePair<string, int> pair in state.Owned)
            {
                owned.Add(new OwnedEntry { Id = pair.Key, Count = pair.Value });
            }

            owned.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

            var rlIds = new SortedSet<string>(StringComparer.Ordinal);
            rlIds.UnionWith(state.RlCapability.Keys);
            rlIds.UnionWith(state.RlFocus.Keys);
            rlIds.UnionWith(state.Freshness.Keys);
            rlIds.UnionWith(state.Practice.Keys);
            var rl = new List<RlEntry>(rlIds.Count);
            foreach (string id in rlIds)
            {
                rl.Add(new RlEntry
                {
                    Id = id,
                    Capability = state.GetRlCapability(id),
                    Practice = state.GetPractice(id),
                    Focus = state.RlFocus.TryGetValue(id, out int focus) ? focus : -1,
                    Freshness = state.GetFreshness(id),
                });
            }

            var upgrades = new List<string>(state.PurchasedUpgrades);
            upgrades.Sort(string.CompareOrdinal);

            var seenStory = new List<string>(state.SeenStory);
            seenStory.Sort(string.CompareOrdinal);
            RivalChallenge rival = state.Rival;
            RivalEntry[] rivals = rival == null
                ? Array.Empty<RivalEntry>()
                : new[]
                {
                    new RivalEntry
                    {
                        RivalName = rival.RivalName,
                        DomainId = rival.DomainId,
                        TargetCapability = rival.TargetCapability,
                        RemainingSeconds = rival.RemainingSeconds,
                        FundingMultiplier = rival.FundingMultiplier,
                        CatchUp = rival.CatchUp,
                    },
                };

            return new SaveData
            {
                Version = SaveData.CurrentVersion,
                SavedAtUtcTicks = utcNow.ToUniversalTime().Ticks,
                Compute = state.Compute,
                Research = state.Research,
                Funding = state.Funding,
                LifetimeCompute = state.LifetimeCompute,
                TotalTaps = state.TotalTaps,
                PlaySeconds = state.PlaySeconds,
                Owned = owned.ToArray(),
                Upgrades = upgrades.ToArray(),
                RlCompute = state.RlCompute,
                Rl = rl.ToArray(),
                SeenStory = seenStory.ToArray(),
                PendingStory = new List<string>(state.PendingStory).ToArray(),
                Rival = rivals,
                NextRivalInSeconds = state.NextRivalInSeconds,
            };
        }

        /// <summary>
        /// Builds a GameState from a save. Unknown generator ids (removed content) are dropped and
        /// corrupt numbers are clamped, so a bad save never crashes the game.
        /// </summary>
        public static GameState FromSaveData(SaveData data, ContentCatalog content)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Version > SaveData.CurrentVersion)
            {
                throw new NotSupportedException("Save version " + data.Version + " is newer than this build supports.");
            }

            // Version 1 had no upgrades: its Upgrades field is null or empty, which reads as "none bought".
            // Versions 1-2 had no Funding: it reads as 0, and investor income starts on the next tick.
            // Versions 1-3 had no RL: RlCompute reads as 0 and Rl as null, i.e. no RL progress yet.
            // Versions 1-4 had no story: StoryStarted is false, so beats already due are marked seen quietly.

            var state = new GameState
            {
                Compute = Sanitize(data.Compute),
                Research = Sanitize(data.Research),
                Funding = Sanitize(data.Funding),
                LifetimeCompute = Sanitize(data.LifetimeCompute),
                TotalTaps = Math.Max(0, data.TotalTaps),
                PlaySeconds = Sanitize(data.PlaySeconds),
            };

            state.StoryStarted = data.Version >= 5;
            ReadStory(data, content, state);
            state.Rival = ReadRival(data, content);
            state.NextRivalInSeconds = double.IsNaN(data.NextRivalInSeconds) || double.IsInfinity(data.NextRivalInSeconds)
                ? -1d
                : data.NextRivalInSeconds;

            state.RlCompute = Sanitize(data.RlCompute);
            if (data.Rl != null)
            {
                foreach (RlEntry entry in data.Rl)
                {
                    if (entry == null || entry.Id == null || !IsDomain(content, entry.Id))
                    {
                        continue;
                    }

                    state.SetRlCapability(entry.Id, Sanitize(entry.Capability));
                    state.SetPractice(entry.Id, Sanitize(entry.Practice));
                    if (entry.Focus >= 0)
                    {
                        state.SetRlFocus(entry.Id, entry.Focus);
                    }

                    state.SetFreshness(entry.Id, double.IsNaN(entry.Freshness) ? 1d : entry.Freshness);
                }
            }

            // Lifetime can never be below what the player currently holds.
            state.LifetimeCompute = Math.Max(state.LifetimeCompute, state.Compute);

            if (data.Owned != null)
            {
                foreach (OwnedEntry entry in data.Owned)
                {
                    if (entry != null && entry.Id != null && entry.Count > 0 && content.TryGetGenerator(entry.Id, out _))
                    {
                        state.SetOwned(entry.Id, entry.Count);
                    }
                }
            }

            if (data.Upgrades != null)
            {
                foreach (string id in data.Upgrades)
                {
                    if (id != null && content.TryGetUpgrade(id, out _))
                    {
                        state.AddUpgrade(id);
                    }
                }
            }

            return state;
        }

        /// <summary>Seconds between the save timestamp and now; zero if the clock moved backwards.</summary>
        public static double SecondsSinceSave(SaveData data, DateTime utcNow)
        {
            if (data.SavedAtUtcTicks <= 0)
            {
                return 0d;
            }

            double seconds = (utcNow.ToUniversalTime().Ticks - data.SavedAtUtcTicks) / (double)TimeSpan.TicksPerSecond;
            return Math.Max(0d, seconds);
        }

        private static bool IsDomain(ContentCatalog content, string id)
        {
            foreach (DomainDefinition domain in content.Domains)
            {
                if (domain.Id == id)
                {
                    return true;
                }
            }

            return false;
        }

        private static void ReadStory(SaveData data, ContentCatalog content, GameState state)
        {
            // Pending first: AddStory only queues a beat the first time it is seen.
            if (data.PendingStory != null)
            {
                foreach (string id in data.PendingStory)
                {
                    if (id != null && content.TryGetStory(id, out _))
                    {
                        state.AddStory(id, true);
                    }
                }
            }

            if (data.SeenStory != null)
            {
                foreach (string id in data.SeenStory)
                {
                    if (id != null)
                    {
                        state.AddStory(id, false);
                    }
                }
            }
        }

        private static RivalChallenge ReadRival(SaveData data, ContentCatalog content)
        {
            if (data.Rival == null || data.Rival.Length == 0)
            {
                return null;
            }

            RivalEntry entry = data.Rival[0];
            if (entry == null || entry.DomainId == null || !IsDomain(content, entry.DomainId) || !(entry.RemainingSeconds > 0d))
            {
                return null;
            }

            return new RivalChallenge
            {
                RivalName = entry.RivalName ?? string.Empty,
                DomainId = entry.DomainId,
                TargetCapability = Sanitize(entry.TargetCapability),
                RemainingSeconds = Sanitize(entry.RemainingSeconds),
                FundingMultiplier = Math.Max(0d, Math.Min(1d, double.IsNaN(entry.FundingMultiplier) ? 1d : entry.FundingMultiplier)),
                CatchUp = entry.CatchUp,
            };
        }

        private static double Sanitize(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) || value < 0d ? 0d : value;
        }
    }
}
