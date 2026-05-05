namespace Rinval.MSKit
{
    public class GameOverState : IGameState
    {
        public string Id => "GameOver";
        public virtual void OnEnter(GameManager owner) { }
        public virtual void OnExit(GameManager owner) { }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
