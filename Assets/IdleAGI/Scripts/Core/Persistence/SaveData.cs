using System;

namespace IdleAGI.Core.Persistence
{
    /// <summary>
    /// Serializable snapshot of a GameState. Public fields and arrays only, so Unity's
    /// JsonUtility (and any other serializer) can handle it without custom converters.
    /// Bump <see cref="CurrentVersion"/> and add a migration in SaveMapper when the shape changes.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 3;

        public int Version = CurrentVersion;
        public long SavedAtUtcTicks;
        public double Compute;
        public double Research;

        /// <summary>Added in version 3 (Design v2). Older saves read as 0.</summary>
        public double Funding;
        public double LifetimeCompute;
        public long TotalTaps;
        public double PlaySeconds;
        public OwnedEntry[] Owned = Array.Empty<OwnedEntry>();

        /// <summary>Ids of purchased upgrades. Added in version 2; null or missing in version 1 saves.</summary>
        public string[] Upgrades = Array.Empty<string>();
    }

    [Serializable]
    public sealed class OwnedEntry
    {
        public string Id;
        public int Count;
    }
}
