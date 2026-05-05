# MGKit — Mobile Game Framework

> Drop into a fresh Unity project. Ship 40-50% faster.

A complete mobile-game framework: every day-1 system (audio, haptics, safe area, GDPR, rate-us, FTUE) plus the framework layer above it (service architecture, UI panel stack, popup queue, game state machine, currency, result panel, connectivity banner, no-ads entitlement, scene flow with loading overlay). Internal namespace `Rinval.MSKit` (kept stable across the rename). TextMeshPro, uGUI, no DOTween dependency. Analytics intentionally not bundled — buyers add their preferred SDK directly.

## Quickstart

1. Import the package.
2. Run **Tools → MGKit → Build All Prefabs** (one-time setup).
3. Run **Tools → MGKit → Build Demo Scenes**.
4. Open `MGKitBootstrap.unity`, press Play. Globals boot, then the demo scene loads, the consent popup appears (first launch), and the demo Canvas exposes every subsystem.

**Reference resolution:** all kit prefabs use `1125 × 2436` (iPhone X/11 portrait) with `matchWidthOrHeight = 1`. Override per-canvas if you need a different baseline.

## Drag-and-drop prefabs

After `Build All Prefabs`, you get these in `Assets/Rinval/MGKit/Prefabs/`:

| Prefab | Use |
|---|---|
| `MGKitBootstrap.prefab` | Drop into scene 0. All global services as pre-wired children. |
| `ServiceManager.prefab` | Drop into any scene needing scene-scoped services. |
| `LoadingPanel.prefab` | Full-screen transition overlay used by `SceneFlowManager`. Lives as child of MGKitBootstrap, persists across scene loads. |
| `HudRoot.prefab` | Empty HUD Canvas with safe-area fitter. |
| `ConsentPopup.prefab` | GDPR / ATT consent. Already wired. |
| `GenericPopup.prefab` | Title + body + OK button. |
| `ConfirmDialog.prefab` | Are-you-sure with Yes/No. |
| `Toast.prefab` + `ToastQueue.prefab` | Pooled toasts. `ToastQueue.Instance.Show("Saved", ToastSeverity.Success)`. |
| `PausePanel.prefab` | Resume / Restart / Settings / MainMenu. |
| `SettingsPanel.prefab` | SFX/music sliders + haptic toggle + privacy button. |
| `ResultPanel.prefab` | Win/Lose/RoundResult with stars + reward. |
| `NoConnectionBanner.prefab` | Slide-down banner driven by `ConnectivityChangedEvent`. |
| `CoinDisplay.prefab` / `GemDisplay.prefab` | Drop on HUD; binds to currency tag. |
| `CoinFly.prefab` | Pooled coin sprite for `CoinFlySpawner`. |
| `StarRating.prefab` | 3-star row, tunable colors. |
| `RateUsButton.prefab` | Drop in settings. Calls `RateGameManager.TryShow`. |
| `ManagePrivacyButton.prefab` | Reopens consent popup. |
| `NoAdsButton.prefab` | Hides itself when `NoAdsEntitlement.IsRemoved`. |
| `MainMenuTemplate.prefab` | Play / Settings / Quit + version text. |
| `GameplayHudTemplate.prefab` | HudRoot + Pause + Score + Coins. |

## One config per service

Every service has **one ScriptableObject** that holds everything that service needs.

```
AudioManager        ← AudioConfig    (volumes + tag→clip map)
HapticManager       ← HapticConfig   (enabled flag + tag→preset map)
RateGameService     ← RateGameConfig
ConsentService      ← ConsentConfig  (copy + URLs + behavior)
GameManager         ← GameConfig
CurrencyManager     ← CurrencyConfig (currencies + starting balances)
UIManager           ← UIConfig       (animations + tag→popup map)
PopupQueue          ← UIConfig       (same asset)
SceneFlowManager    ← SceneFlowConfig
```

Designers configure each service in the inspector by dragging one asset.

## Architecture in 60 seconds

**One ServiceManager per scene.** Every scene that needs services owns its own `ServiceManager` GameObject with an inspector-ordered `_services[]` list.

- **Bootstrap scene** has `MGKitBootstrap` (a ServiceManager subclass with `DontDestroyOnLoad`). Globals boot once and survive scene loads: `[ConsentService, AudioManager, HapticManager, RateGameService, ConnectivityWatcher, SceneFlowManager]`.
- **Other scenes** (MainMenu, Gameplay, etc.) drop in a plain `ServiceManager` with their scene-scoped services: `[UIManager, GameManager, LevelLoader, EnemySpawner, ...]`. Boot on Awake, shutdown on scene unload.

**Boot order is the inspector array order.** Drag to reorder. No invisible execution-order surprises.

**EventBus.** Cross-system communication is typed struct events (zero-alloc dispatch).

**Modular.** Idle/arcade games skip `GameOverState`. Single-currency games use one entry. Removing a folder removes a feature.

## Core API

```csharp
// Audio (tag-driven)
AudioManager.Instance.Play("coin_pickup");
AudioManager.Instance.PlayMusic("level_1_theme", crossfadeSeconds: 2f);

// Haptics
HapticManager.Instance.Play("tap");

// Currency
CurrencyManager.Instance.Add("coins", 50, fromWorldPos: enemyDeathPos);
CurrencyManager.Instance.TrySpend("gems", 100);

// Scene transitions (full-screen overlay handles fade, real load, min-time, smoothing)
SceneFlowManager.Instance.GoTo("Gameplay");
SceneFlowManager.Instance.Reload();

// UI panels
UIManager.Instance.Push("PausePanel");
UIManager.Instance.Pop();

// Popup queue
PopupQueue.Instance.Enqueue("welcome_back", priority: 10);

// Game state machine
GameManager.Instance.RegisterState(new BootState());
GameManager.Instance.RegisterState(new GameplayState());
GameManager.Instance.TransitionTo("Gameplay");

// No-ads entitlement
NoAdsEntitlement.Grant();

// EventBus
EventBus.Subscribe<CurrencyChangedEvent>(e => UpdateHud(e.NewBalance));
EventBus.Publish(new GameStateChangedEvent { NewStateId = "Win" });
```

## Per-scene services

Each scene authors its own `ServiceManager` GameObject and fills the inspector list. Globals from `MGKitBootstrap` stay alive across scene loads; scene services initialize on scene load and shut down on scene unload.

```
Bootstrap scene  MGKitBootstrap._services:  [ConsentService, AudioManager, HapticManager, RateGameService, ConnectivityWatcher, SceneFlowManager]
Main menu scene  ServiceManager._services:  [MainMenuController]
Gameplay scene   ServiceManager._services:  [UIManager, GameManager, LevelLoader, EnemySpawner, ScoreTracker]
```

The rule: **services that should survive scene transitions go in MGKitBootstrap; services specific to one gameplay loop go in that scene's ServiceManager.**

## Mobile optimization

- **Zero per-frame allocations** on hot paths.
- **Pooling** — `AudioSourcePool`, generic `ObjectPool<T>`, `CoinFlySpawner`.
- **`MGKitBootstrap.targetFrameRate`** — 60 default, set 30 for battery mode.
- **Coroutine animations on unscaledDeltaTime** — panels animate during pause.
- **Library indexes** built lazily, O(1) lookups thereafter.

## Optional integrations (not bundled)

- **Google UMP (GDPR)** — install Google Mobile Ads Unity package, define `RINVAL_MGKIT_UMP`.
- **iOS App Tracking Transparency** — `AttHelper` is a stub.
- **DOTween** — not used. Hand-rolled coroutine tweens stay zero-dependency.

## Asset Store compliance

- Self-contained under `Assets/Tools/MGKit/`.
- No third-party SDKs bundled.
- No network calls at startup.
- GDPR + Apple App Privacy ready.
- Unity Asset Store EULA governs. See `LICENSE.md`.

## Support

`contact@rinvalai.com`
