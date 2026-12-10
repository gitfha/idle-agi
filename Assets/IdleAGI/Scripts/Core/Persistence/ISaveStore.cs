namespace IdleAGI.Core.Persistence
{
    /// <summary>Where saves live (local file now; Game Center / Play Games cloud saves later).</summary>
    public interface ISaveStore
    {
        bool TryLoad(out SaveData data);

        void Save(SaveData data);

        void Delete();
    }
}
