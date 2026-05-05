using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Rinval.MSKit
{
    /// <summary>Modular state-machine runner. The kit ships zero baked-in state transitions — buyers register exactly the states their game needs. An idle-game dev registers Boot/MainMenu/Gameplay; a level-based game adds Win/Lose/Pause; an endless arcade skips Pause entirely. Reads GameConfig at boot to apply target frame rate and starting scene.</summary>
    [AddComponentMenu("MGKit/Game Manager")]
    [DefaultExecutionOrder(-700)]
    public class GameManager : MonoBehaviour, IService
    {
        public static GameManager Instance { get; private set; }
        public static bool HasInstance => Instance != null;

        [SerializeField] private GameConfig _config;
        [SerializeField] private string _defaultStateId = "";

        public string ServiceName => "GameManager";
        public bool IsReady { get; private set; }
        public bool IsCritical => true; // game can't run without it

        public GameConfig Config { get => _config; set => _config = value; }

        private readonly Dictionary<string, IGameState> _states = new Dictionary<string, IGameState>();
        public IGameState CurrentState { get; private set; }
        public string CurrentStateId => CurrentState != null ? CurrentState.Id : null;

        public event System.Action<string, string> StateChanged; // (fromId, toId)

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void OnDestroy() { if (Instance == this) Instance = null; }

        public IEnumerator Initialize()
        {
            if (_config != null)
            {
                if (_config.targetFrameRate > 0) Application.targetFrameRate = _config.targetFrameRate;
            }
            IsReady = true;
            if (!string.IsNullOrEmpty(_defaultStateId) && _states.ContainsKey(_defaultStateId))
                TransitionTo(_defaultStateId);
            yield break;
        }

        public void Shutdown()
        {
            if (CurrentState != null) CurrentState.OnExit(this);
            CurrentState = null;
            _states.Clear();
            IsReady = false;
        }

        public void RegisterState(IGameState state)
        {
            if (state == null || string.IsNullOrEmpty(state.Id)) return;
            _states[state.Id] = state;
        }

        public bool HasState(string id) => !string.IsNullOrEmpty(id) && _states.ContainsKey(id);

        public void TransitionTo(string id)
        {
            if (string.IsNullOrEmpty(id) || !_states.TryGetValue(id, out var next))
            {
                MSLogger.Warn($"GameManager: state '{id}' not registered");
                return;
            }
            string prev = CurrentStateId;
            if (CurrentState != null)
            {
                try { CurrentState.OnExit(this); }
                catch (System.Exception e) { MSLogger.Error($"GameManager: {prev}.OnExit threw: {e}"); }
            }
            CurrentState = next;
            try { CurrentState.OnEnter(this); }
            catch (System.Exception e) { MSLogger.Error($"GameManager: {id}.OnEnter threw: {e}"); }
            EventBus.Publish(new GameStateChangedEvent { PreviousStateId = prev, NewStateId = id });
            try { StateChanged?.Invoke(prev, id); }
            catch (System.Exception e) { MSLogger.Error($"GameManager.StateChanged listener threw: {e}"); }
        }

        private void Update()
        {
            if (CurrentState == null) return;
            try { CurrentState.OnUpdate(this); }
            catch (System.Exception e) { MSLogger.Error($"GameManager: {CurrentState.Id}.OnUpdate threw: {e}"); }
        }
    }
}
