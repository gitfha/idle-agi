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
        public const int CurrentVersion = 5;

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

        /// <summary>Added in version 4: total compute spent on RL.</summary>
        public double RlCompute;

        /// <summary>Added in version 4: RL progress, focus and minigame freshness per domain.</summary>
        public RlEntry[] Rl = Array.Empty<RlEntry>();

        /// <summary>Added in version 5: story beats that have arrived, and those still waiting in the inbox.</summary>
        public string[] SeenStory = Array.Empty<string>();

        public string[] PendingStory = Array.Empty<string>();

        /// <summary>Added in version 5: the running rival event (zero or one entry).</summary>
        public RivalEntry[] Rival = Array.Empty<RivalEntry>();

        /// <summary>Added in version 5: play time until the next rival event; -1 = not scheduled.</summary>
        public double NextRivalInSeconds = -1;

        /// <summary>Ids of purchased upgrades. Added in version 2; null or missing in version 1 saves.</summary>
        public string[] Upgrades = Array.Empty<string>();
    }

    [Serializable]
    public sealed class RlEntry
    {
        public string Id;
        public double Capability;

        /// <summary>Capability from minigames.</summary>
        public double Practice;

        /// <summary>-1 means "not set" (default focus).</summary>
        public int Focus = -1;

        public double Freshness = 1;
    }

    [Serializable]
    public sealed class RivalEntry
    {
        public string RivalName;
        public string DomainId;
        public double TargetCapability;
        public double RemainingSeconds;
        public double FundingMultiplier = 1;
        public bool CatchUp;
    }

    [Serializable]
    public sealed class OwnedEntry
    {
        public string Id;
        public int Count;
    }
}
