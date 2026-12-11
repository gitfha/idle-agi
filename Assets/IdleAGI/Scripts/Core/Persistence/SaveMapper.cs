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

            var upgrades = new List<string>(state.PurchasedUpgrades);
            upgrades.Sort(string.CompareOrdinal);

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

            var state = new GameState
            {
                Compute = Sanitize(data.Compute),
                Research = Sanitize(data.Research),
                Funding = Sanitize(data.Funding),
                LifetimeCompute = Sanitize(data.LifetimeCompute),
                TotalTaps = Math.Max(0, data.TotalTaps),
                PlaySeconds = Sanitize(data.PlaySeconds),
            };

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

        private static double Sanitize(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) || value < 0d ? 0d : value;
        }
    }
}
