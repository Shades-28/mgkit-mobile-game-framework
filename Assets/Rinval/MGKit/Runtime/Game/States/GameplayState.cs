namespace Rinval.MSKit
{
    public class GameplayState : IGameState
    {
        public string Id => "Gameplay";
        public virtual void OnEnter(GameManager owner) { }
        public virtual void OnExit(GameManager owner) { }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
