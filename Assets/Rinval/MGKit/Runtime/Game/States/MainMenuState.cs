namespace Rinval.MSKit
{
    public class MainMenuState : IGameState
    {
        public string Id => "MainMenu";
        public virtual void OnEnter(GameManager owner) { }
        public virtual void OnExit(GameManager owner) { }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
