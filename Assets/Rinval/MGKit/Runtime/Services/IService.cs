using System.Collections;

namespace Rinval.MSKit
{
    /// <summary>Every manager that participates in the boot sequence implements IService. ServiceManager calls Initialize in inspector-list order, awaits the coroutine, then proceeds to the next. Use IsCritical=true for services whose failure should halt the rest of boot (e.g. SaveSystem); the default is false so a non-essential service can fail without breaking the whole boot.</summary>
    public interface IService
    {
        string ServiceName { get; }
        bool IsReady { get; }
        bool IsCritical { get; }
        IEnumerator Initialize();
        void Shutdown();
    }
}
