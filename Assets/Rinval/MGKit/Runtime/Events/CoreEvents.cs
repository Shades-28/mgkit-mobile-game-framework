namespace Rinval.MSKit
{
    public struct CurrencyChangedEvent : IEvent
    {
        public string Tag;
        public int NewBalance;
        public int Delta;
    }

    public struct GameStateChangedEvent : IEvent
    {
        public string PreviousStateId;
        public string NewStateId;
    }

    public struct PanelShownEvent : IEvent
    {
        public string PanelId;
    }

    public struct PanelHiddenEvent : IEvent
    {
        public string PanelId;
    }

    public struct NoAdsChangedEvent : IEvent
    {
        public bool IsRemoved;
    }

    public struct ConnectivityChangedEvent : IEvent
    {
        public bool IsOnline;
    }

    public struct SceneTransitionStartedEvent : IEvent
    {
        public string FromScene;
        public string ToScene;
    }

    public struct SceneTransitionCompletedEvent : IEvent
    {
        public string FromScene;
        public string ToScene;
    }

    public struct SceneLoadProgressEvent : IEvent
    {
        public float Progress;
    }
}
