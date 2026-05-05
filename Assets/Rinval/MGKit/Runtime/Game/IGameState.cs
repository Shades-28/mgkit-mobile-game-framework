namespace Rinval.MSKit
{
    /// <summary>One state in the GameManager state machine. OnEnter/OnExit run when transitioning in or out; OnUpdate runs every frame while active. Buyers register only the states they want — an idle/arcade game with no fail condition simply doesn't register a GameOverState.</summary>
    public interface IGameState
    {
        string Id { get; }
        void OnEnter(GameManager owner);
        void OnExit(GameManager owner);
        void OnUpdate(GameManager owner);
    }
}
