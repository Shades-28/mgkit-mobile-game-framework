namespace Rinval.MSKit
{
    /// <summary>Optional default first state. Subclass for app-specific first-time setup, then transition out.</summary>
    public class BootState : IGameState
    {
        public string Id => "Boot";
        public virtual void OnEnter(GameManager owner) { }
        public virtual void OnExit(GameManager owner) { }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
