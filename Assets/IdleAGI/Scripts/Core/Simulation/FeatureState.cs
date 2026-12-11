namespace IdleAGI.Core.Simulation
{
    /// <summary>How a feature of the unlock schedule appears to the player.</summary>
    public enum FeatureState
    {
        Hidden = 0,

        /// <summary>Shown as "???" with a hint: it is the next thing to open.</summary>
        Teased = 1,

        Unlocked = 2,
    }
}
