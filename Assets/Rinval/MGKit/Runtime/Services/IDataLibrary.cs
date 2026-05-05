namespace Rinval.MSKit
{
    /// <summary>Every config SO that holds a tag→entry map (AudioConfig, HapticConfig, UIConfig, CurrencyConfig, ...) implements this. Buyers learn one API and the rest become free.</summary>
    public interface IDataLibrary<TEntry>
    {
        bool TryGet(string tag, out TEntry entry);
        bool Has(string tag);
    }
}
