namespace Rinval.MSKit
{
    public class PauseState : IGameState
    {
        public string Id => "Pause";
        public virtual void OnEnter(GameManager owner) { UnityEngine.Time.timeScale = 0f; }
        public virtual void OnExit(GameManager owner) { UnityEngine.Time.timeScale = 1f; }
        public virtual void OnUpdate(GameManager owner) { }
    }
}
