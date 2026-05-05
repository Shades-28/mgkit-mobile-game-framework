namespace Rinval.MSKit
{
    public class WinState : IGameState
    {
        public string Id => "Win";
        public virtual void OnEnter(GameManager owner) { }
        public virtual void OnExit(GameManager owner) { }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
