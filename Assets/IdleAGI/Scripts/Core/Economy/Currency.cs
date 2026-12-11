namespace IdleAGI.Core.Economy
{
    /// <summary>The spendable currencies (Design v2, section 3). Values are stored nowhere; order is free.</summary>
    public enum Currency
    {
        /// <summary>Training progress (FLOP). Pays for hardware upgrades.</summary>
        Compute = 0,

        /// <summary>Ideas (RP). Pays for technique upgrades and breakthroughs.</summary>
        Research = 1,

        /// <summary>Money ($). Pays for hardware and researchers.</summary>
        Funding = 2,
    }
}
