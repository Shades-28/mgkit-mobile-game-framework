---
title: "MGKit — Mobile Game Framework"
subtitle: "Complete Manual · Version 1.0.0"
author: "Rinval Games"
date: "2026"
geometry: margin=1in
fontsize: 11pt
toc: true
toc-depth: 3
numbersections: true
linkcolor: blue
---

# MGKit — Mobile Game Framework

**Version 1.0.0 · Complete Manual**

A drop-in framework for Unity that ships everything a mobile game needs on day one. Scene flow with a loading overlay, pooled audio, haptics, safe area, GDPR consent, rate-us, panel stack, popup queue, currency wallet, game state machine, no-ads entitlement. One prefab to drag, one config asset per subsystem.

`Rinval.MSKit` namespace internally (kept stable across the rebrand to "MGKit"). Unity 2020.3+. TextMeshPro and uGUI. No DOTween dependency. Reference resolution `1125 × 2436`. Mobile-optimized: zero per-frame allocations on hot paths, pooling everywhere, unscaled-time animations, library lookups O(1).

Email: `contact@rinvalai.com`

---

# Part 1 — Quick start

## 1.1 Import the package

1. Drag the `.unitypackage` into your Unity project. All assets land under `Assets/Tools/MGKit/`.
2. Wait for Unity to import. Console should show no errors.

## 1.2 Build all prefabs (one-time)

Run **Tools → MGKit → Build All Prefabs**.

This authors ~20 prefabs into `Assets/Rinval/MGKit/Prefabs/`: `MGKitBootstrap`, `ServiceManager`, `LoadingPanel`, `HudRoot`, `ConsentPopup`, `GenericPopup`, `ConfirmDialog`, `Toast` + `ToastQueue`, `PausePanel`, `SettingsPanel`, `ResultPanel`, `NoConnectionBanner`, `CoinDisplay`, `GemDisplay`, `CoinFly`, `StarRating`, `RateUsButton`, `ManagePrivacyButton`, `NoAdsButton`, `MainMenuTemplate`, `GameplayHudTemplate`.

## 1.3 Build the demo scenes

Run **Tools → MGKit → Build Demo Scenes**.

This authors:

- `MGKitBootstrap.unity` — bootstrap scene with `MGKitBootstrap` prefab + 6 global services as children + a loader that jumps to the demo scene when boot finishes.
- `MGKitDemo.unity` — gameplay-style scene with a scene-scoped `ServiceManager` + 4 scene services + 22 demo buttons covering every subsystem.

Both scenes are added to Build Settings (bootstrap at index 0).

## 1.4 Press Play

Open `MGKitBootstrap.unity` and press Play. You will see, in order:

1. The loading overlay fades in (covers the whole screen).
2. Console: `[MGKit] Boot MGKitBootstrap (6 service(s))` and one `[MGKit:BOOT] →` line per service.
3. On first launch only: the consent popup appears. Click **Accept** or **Decline**.
4. The overlay fades out, then back in as it loads `MGKitDemo.unity`.
5. The demo Canvas appears with a status header on top and a scrollable list of 22 buttons.

Tap a button. The status line at the top updates. The "last event" line below it shows the EventBus event that fired.

If anything goes wrong, see the **Troubleshooting** section near the end of this manual.

---

# Part 2 — Architecture

The mental model in three minutes.

## 2.1 Services and ordered boot

Every manager in the kit (Audio, Haptic, Consent, Rate, Connectivity, SceneFlow, UIManager, GameManager, CurrencyManager, PopupQueue) implements the `IService` interface:

```csharp
public interface IService
{
    string ServiceName { get; }
    bool IsReady { get; }
    bool IsCritical { get; }
    IEnumerator Initialize();
    void Shutdown();
}
```

A `ServiceManager` MonoBehaviour holds an inspector-ordered `MonoBehaviour[] _services` array. On Awake it iterates the array and calls each service's `Initialize` coroutine in order. On scene unload it calls `Shutdown` on each booted service.

The **boot order is the inspector array order**. Drag entries up or down to reorder. No invisible execution-order surprises, no DefaultExecutionOrder fragility.

## 2.2 Two-tier services: globals vs scene-scoped

The kit distinguishes:

**Global services** — boot once at app start, survive every scene swap. Live as children of `MGKitBootstrap` (a `ServiceManager` subclass with `DontDestroyOnLoad`):

- `ConsentService`
- `AudioManager`
- `HapticManager`
- `RateGameService`
- `ConnectivityWatcher`
- `SceneFlowManager`

**Scene-scoped services** — boot when their scene loads, shut down when their scene unloads. Live as children of a plain `ServiceManager` GameObject in each scene:

- `UIManager`
- `PopupQueue`
- `GameManager`
- `CurrencyManager`

The rule: **services that should survive scene transitions go in MGKitBootstrap; services specific to one gameplay loop go in that scene's ServiceManager.**

This means a fresh project layout looks like:

```
Bootstrap.unity (scene 0)
└── MGKitBootstrap (DontDestroyOnLoad)
     ├── ConsentService
     ├── AudioManager
     ├── HapticManager
     ├── RateGameService
     ├── ConnectivityWatcher
     ├── SceneFlowManager
     ├── ConsentPopup        (UI, also DontDestroyOnLoad via parent)
     └── LoadingPanel        (UI, also DontDestroyOnLoad via parent)

MainMenu.unity
└── ServiceManager
     ├── UIManager
     └── MainMenuController  (your code)

Gameplay.unity
└── ServiceManager
     ├── UIManager
     ├── GameManager
     ├── CurrencyManager
     ├── PopupQueue
     ├── LevelLoader         (your code)
     └── EnemySpawner        (your code)
```

## 2.3 EventBus — typed pub/sub

Cross-system communication uses typed struct events. Zero allocation per publish, snapshot-safe iteration so subscribers can subscribe/unsubscribe during dispatch.

```csharp
// Define an event (recommend struct so Publish allocates nothing).
public struct PlayerDiedEvent : IEvent { public int Lives; }

// Publish.
EventBus.Publish(new PlayerDiedEvent { Lives = 2 });

// Subscribe / unsubscribe.
EventBus.Subscribe<PlayerDiedEvent>(OnDied);
EventBus.Unsubscribe<PlayerDiedEvent>(OnDied);
```

The kit ships built-in events for currency changes, game state transitions, panel show/hide, no-ads changes, connectivity changes, and scene transitions. See **Part 4** for the full list.

## 2.4 Data-driven configs

Every service has **one ScriptableObject config** that holds everything that service needs. No "Settings + Library" split:

| Service                | Config                |
| ---------------------- | --------------------- |
| AudioManager           | `AudioConfig`         |
| HapticManager          | `HapticConfig`        |
| RateGameService        | `RateGameConfig`      |
| ConsentService         | `ConsentConfig`       |
| GameManager            | `GameConfig`          |
| CurrencyManager        | `CurrencyConfig`      |
| UIManager + PopupQueue | `UIConfig` (shared)   |
| SceneFlowManager       | `SceneFlowConfig`     |

Designers configure each service in the inspector by dragging one asset. Code calls managers with **string tags** (`AudioManager.Instance.Play("coin_pickup")`) and the config resolves the tag to the right entry.

## 2.5 Single namespace `Rinval.MSKit`

Every public type lives in `Rinval.MSKit`. The "MSKit" name in the namespace is legacy from the kit's original name (Mobile Game Starter Kit) and is kept stable so PlayerPrefs keys, asmdef references, and asset GUIDs don't shift across releases. **Buyers see "MGKit" everywhere visible** — menu paths, console output, inspector AddComponentMenu — but the namespace remains `Rinval.MSKit`.

---

# Part 3 — Subsystems

Each subsystem is independently usable. Remove a folder, the rest still works.

## 3.1 Audio — `AudioManager` + `AudioConfig`

Pooled SFX, music with crossfade, ducking, mute, spatial audio.

**Tag-driven API (recommended):**
```csharp
AudioManager.Instance.Play("coin_pickup");                    // SFX from library
AudioManager.Instance.PlayMusic("level_1_theme", crossfade: 2f);
```

**Direct-clip API (for one-off / dynamic clips):**
```csharp
AudioManager.Instance.PlaySfx(myClip, volume: 0.8f);
AudioManager.Instance.PlaySfxSpatial(myClip, worldPos);
AudioManager.Instance.PlayMusicClip(myMusicClip, crossfade: 1f);
AudioManager.Instance.DuckMusic(to: 0.3f, seconds: 0.4f);
AudioManager.Instance.StopAllSfx();
AudioManager.Instance.Mute(true);
```

**`AudioConfig` fields:**
- `sfxVolume`, `musicVolume`, `uiVolume`, `ambientVolume` (0..1 each)
- `startMuted` — initial muted state
- `entries[]` — list of `AudioClipEntry` { tag, clip, category (SFX/Music/UI/Ambient), volumeScale, pitchMin, pitchMax, loop }

`pitchMin`/`pitchMax` set both > 0 and `pitchMax >= pitchMin` to randomize pitch on each play (subtle variation prevents repeated SFX from sounding robotic).

**Pooling:** `AudioSourcePool` is the single pool of `AudioSource` components used for every play. Reused on idle, only allocated when every existing source is busy.

## 3.2 Haptics — `HapticManager` + `HapticConfig`

Light/Medium/Heavy presets with editor no-op.

```csharp
HapticManager.Instance.Light();                  // direct
HapticManager.Instance.Medium();
HapticManager.Instance.Heavy();
HapticManager.Instance.Play("tap");              // tag-driven
```

**`HapticConfig` fields:**
- `enabled` — master toggle (false = `Play`/`Light`/`Medium`/`Heavy` no-op)
- `entries[]` — list of `HapticEntry` { tag, preset (Light/Medium/Heavy) }

Default platform path uses `Handheld.Vibrate()` on iOS/Android. Replace with your preferred Taptic plugin if you need fine-grained control on iOS.

## 3.3 Consent (GDPR / ATT) — `ConsentService` + `ConsentConfig` + `ConsentPopupController`

GDPR consent flow on first launch. Uses Google UMP if available, else falls back to a built-in popup.

**`ConsentConfig` fields:**
- Title, body, button labels, privacy policy URL
- `showPopupOnFirstLaunch` — show automatically on first run
- `waitForUserResponse` — block other services from initializing until the user resolves

**Optional Google UMP integration:** install Google Mobile Ads Unity package and add `RINVAL_MGKIT_UMP` to your project's Scripting Define Symbols. Without it, the kit's default behavior assumes consent is not required (test-mode).

**Apple App Tracking Transparency:** `AttHelper` is a stub. Integrate your preferred ATT plugin and replace the helper, or extend it with your plugin's calls.

**Re-opening consent later:** drop `ManagePrivacyButton.prefab` (or any Button + `ConsentManageButton` component) into your settings menu. Required for AdMob/analytics policy compliance.

## 3.4 Rate-Us — `RateGameService` + `RateGameConfig`

iOS StoreKit prompt with 90-day cooldown and 3-per-year cap. Android falls through to a publisher-supplied Google Play in-app review hook.

```csharp
RateGameManager.RecordAppOpen();   // call once at app start (RateGameService does this for you)
RateGameManager.TryShow();         // call when player just won a level, etc.
```

**`RateGameConfig` fields:**
- `minDaysBetween` (default 90 — Apple's hint)
- `maxShownPerYear` (default 3 — Apple's cap)
- `appOpensBeforeFirst` — minimum app opens before first prompt
- `minSessionsBeforeFirst` — minimum sessions before first prompt

Use `RateUsButton.prefab` for a ready-made "Rate Us" button in your settings menu.

## 3.5 Connectivity — `ConnectivityWatcher` + `ConnectivityBanner`

Polls `Application.internetReachability` every 2 seconds (configurable). Publishes `ConnectivityChangedEvent` when the state flips.

```csharp
bool online = ConnectivityWatcher.IsOnline;
ConnectivityWatcher.SetPollInterval(5f);  // poll every 5s instead of 2
EventBus.Subscribe<ConnectivityChangedEvent>(e => Debug.Log($"online={e.IsOnline}"));
```

**`ConnectivityBanner.prefab`** — a slide-down red banner that appears when offline. Drop into a Canvas, no wiring needed.

**Test override:** `ConnectivityGuard.OverrideForTests(() => false)` simulates offline. The demo's "Toggle Offline Simulation" button uses this.

## 3.6 Scene Flow — `SceneFlowManager` + `SceneFlowConfig` + `LoadingPanel`

Single API for scene transitions with a real loading overlay.

```csharp
SceneFlowManager.Instance.GoTo("Gameplay");      // standard transition
SceneFlowManager.Instance.Reload();              // reload current scene
```

**The choreography:**
1. `LoadingPanel` (full-screen overlay, sortOrder 9000) fades in over `fadeInSeconds`.
2. `SceneManager.LoadSceneAsync` starts with `allowSceneActivation = false`.
3. Each frame, the visible bar tracks `min(realProgress, minTimeProgress)` so it fills smoothly regardless of how fast the actual load is. Bar never freezes at 100% waiting for activation.
4. Once both reach 1.0, the new scene activates.
5. If the new scene has its own `ServiceManager`, the manager waits for `ServicesReady` before fading the overlay out.
6. Hold at 100% for `postCompleteHoldSeconds`, then fade overlay out.

**Why dual-timing?** A 50ms real load with a hardcoded "show loading screen for 1 second" makes the bar jump to 100% and freeze for 950ms — feels broken. Dual-timing makes the bar take the full 1 second to fill, regardless of whether the real load took 50ms or 1.4s.

**`SceneFlowConfig` fields:**
- `fadeInSeconds`, `fadeOutSeconds`
- `minLoadSeconds` — floor on visible duration
- `fillCatchUpSpeed` — how fast the displayed bar lerps to its target
- `postCompleteHoldSeconds` — pause at 100% before fade-out
- `tips[]` + `tipRotationSeconds` — optional rotating tip text

**Events** on EventBus: `SceneTransitionStartedEvent`, `SceneTransitionCompletedEvent`, `SceneLoadProgressEvent`.

## 3.7 UI & Panels — `UIManager` + `UIPanel` + `UIConfig`

Stack-based panel manager with push/pop, layered Z-order, and Android back-button consumption.

```csharp
UIManager.Instance.Push("PausePanel");       // by id
UIManager.Instance.Pop();                    // pop top of stack
UIManager.Instance.PopAll();                 // dismiss everything
```

**`UIPanel` base class** — every panel derives from this (or just adds the component). Override `OnShow` / `OnHide` for content updates. Panels register themselves on Start via `UIPanelAutoRegister`.

**Animations** — 7 modes selectable on each panel: `None`, `Fade`, `SlideFromBottom/Top/Left/Right`, `ScalePop`. Hand-rolled coroutine tweens on `unscaledDeltaTime` so panels animate during pause.

**`UIConfig` fields:**
- `defaultShowAnimation`, `defaultHideAnimation`
- `showDuration`, `hideDuration`
- `showCurve`, `hideCurve`
- `backdropColor`
- `popups[]` — tag→prefab map (used by `PopupQueue`)

**One Canvas per panel** — every panel prefab is a self-contained Canvas. This isolates re-batching: tapping a button on the Pause panel doesn't dirty the HUD canvas. Mobile-optimization win.

**Back-button** — Android back / Escape pops the top panel if `panel.consumesBackButton` is true. Set to false on HUD/persistent panels.

## 3.8 Popups & Toasts — `PopupQueue` + `ToastQueue`

**`PopupQueue`** — chains popups one at a time, sorted by priority, deduplicated by tag.

```csharp
PopupQueue.Instance.Enqueue("daily_reward", priority: 10);
PopupQueue.Instance.Enqueue("rate_us", priority: 5);
PopupQueue.Instance.Enqueue("daily_reward", priority: 0);   // deduplicated, ignored
// daily_reward shows first (priority 10), then rate_us. Duplicate never shows.
```

Popup tag→prefab map lives in `UIConfig.popups[]`. The popup prefab needs a `UIPanel` component; if it implements `IPopupReceiver`, the queue forwards an optional payload via `OnPopupOpened(payload)`.

**`ToastQueue`** — pooled ephemeral notifications.

```csharp
ToastQueue.Instance.Show("Saved!", ToastSeverity.Success);
ToastQueue.Instance.Show("No internet", ToastSeverity.Error);
```

Severities: `Info`, `Success`, `Warning`, `Error`. Each gets a colored background. Toasts queue one at a time, fade in for ~0.25s, hold ~2.5s, fade out. Pooled, single Canvas, raycast-disabled (don't block input).

## 3.9 Game State Machine — `GameManager` + `IGameState`

Modular state machine. Buyer registers exactly the states their game needs.

```csharp
GameManager.Instance.RegisterState(new BootState());
GameManager.Instance.RegisterState(new MainMenuState());
GameManager.Instance.RegisterState(new GameplayState());
// idle game? skip GameOver entirely:
// GameManager.Instance.RegisterState(new GameOverState());
GameManager.Instance.TransitionTo("MainMenu");
```

**`IGameState` interface:**
```csharp
public interface IGameState
{
    string Id { get; }
    void OnEnter(GameManager owner);
    void OnExit(GameManager owner);
    void OnUpdate(GameManager owner);
}
```

**Optional ready-made states** (you can subclass or use as-is): `BootState`, `MainMenuState`, `GameplayState`, `PauseState` (sets `Time.timeScale = 0` on enter, `1` on exit), `GameOverState`, `WinState`.

**Why "register only what you want"?** An idle/arcade/simulation game with no fail state simply doesn't register `GameOverState`. Nothing assumes it exists. Same for Pause / Win — fully optional.

Publishes `GameStateChangedEvent` on every transition.

## 3.10 Currency — `CurrencyManager` + `CurrencyConfig` + `CoinFlySpawner`

Multi-currency wallet, PlayerPrefs-persisted.

```csharp
CurrencyManager.Instance.Add("coins", 50);
CurrencyManager.Instance.Add("coins", 100, fromWorldPos: enemyDeathPosition); // triggers CoinFly
CurrencyManager.Instance.TrySpend("gems", 10);   // returns false if insufficient
int balance = CurrencyManager.Instance.Get("coins");
```

**`CurrencyConfig` fields:**
- `entries[]` — list of `CurrencyEntry` { tag, displayName, startingBalance, icon, format }

Use `CurrencyDisplay.prefab` (TMP_Text + auto-binding) for the HUD widget that animates count-up on every `CurrencyChangedEvent`.

**Coin Fly visual** — call `Add` with `fromWorldPos` set, drop `CoinFlySpawner` on a Canvas with the `CoinFly.prefab` reference + a HUD anchor RectTransform. Spawns 6 pooled coin sprites that animate from the screen-projected world point to the HUD anchor along a Bezier curve. Mobile-optimized: pooled, single Canvas, raycasts disabled, no per-frame allocations.

## 3.11 FTUE — `FirstLaunch`, `LocaleDetector`, `TutorialFlags`

Three small static utilities.

```csharp
if (FirstLaunch.IsFirstLaunch) ShowOnboarding();
FirstLaunch.MarkLaunched();

string lang = LocaleDetector.TwoLetterCode;   // "en", "es", "ja", ...
SystemLanguage system = LocaleDetector.Language;

if (!TutorialFlags.HasShown("intro_swipe"))
{
    PlayIntroAnimation();
    TutorialFlags.MarkShown("intro_swipe");
}
TutorialFlags.Clear("intro_swipe");   // for testing
```

PlayerPrefs-backed. Keep tutorial ids short and stable — they live forever.

## 3.12 No-Ads Entitlement — `NoAdsEntitlement` + `NoAdsButton`

PlayerPrefs-backed flag. The kit does NOT include IAP wiring (Asset Store rule: no third-party SDK bundling). Buyers wire their preferred IAP plugin to call `Grant()` on successful purchase.

```csharp
if (NoAdsEntitlement.IsRemoved) HideAdButtons();
NoAdsEntitlement.Grant();      // call from your IAP success handler
NoAdsEntitlement.Revoke();     // for refunds / testing
```

Publishes `NoAdsChangedEvent` so UI hides itself reactively.

**`NoAdsButton.prefab`** — a button that auto-hides itself when entitlement is granted. Drop into your shop UI. Wire the `OnPurchaseRequested` UnityEvent in the inspector to your IAP plugin's purchase call.

## 3.13 Safe Area & Orientation

**`SafeAreaFitter`** — drop on any Canvas RectTransform. Auto-fits Screen.safeArea, rotation-aware, falls back to standard margins on Android devices that report a zero safe area.

Set `respectSafeArea = false` on backgrounds that should fill the entire screen including notch areas.

**`OrientationManager`** + **`OrientationLock`** — per-scene orientation locking.

```csharp
OrientationManager.LockPortrait();    // for menus
OrientationManager.LockLandscape();   // for gameplay
OrientationManager.Force(ScreenOrientation.Portrait);
```

Or drop `OrientationLock` on a per-scene GameObject and pick `Portrait` or `Landscape` in the inspector. Subscribes to `OrientationChanged` event.

## 3.14 Logger — `MSLogger`

Colored, tagged Debug.Log wrapper used internally throughout the kit. Use it in your own code if you like.

```csharp
MSLogger.Log("Hello");
MSLogger.Warn("Be careful");
MSLogger.Error("Bad");
MSLogger.Success("Loaded!");
MSLogger.Tag("LEVEL", "Loaded level 5");
MSLogger.SetVerbose(false);   // silences Log/Warn/Tag in shipping builds (Error always logs)
```

Console output is prefixed `[MGKit]`, `[MGKit:WARN]`, `[MGKit:ERROR]`, `[MGKit:OK]`, `[MGKit:LEVEL]` etc.

---

# Part 4 — EventBus events

13 built-in struct events. Subscribe with a typed handler; publish with `EventBus.Publish(new SomeEvent { ... })`.

| Event                          | Fields                                  | Fired by                                  |
| ------------------------------ | --------------------------------------- | ----------------------------------------- |
| `CurrencyChangedEvent`         | Tag, NewBalance, Delta                  | `CurrencyManager.Add` / `TrySpend` / `Set` |
| `GameStateChangedEvent`        | PreviousStateId, NewStateId             | `GameManager.TransitionTo`                |
| `PanelShownEvent`              | PanelId                                 | `UIPanel.Show`                            |
| `PanelHiddenEvent`             | PanelId                                 | `UIPanel.Hide`                            |
| `NoAdsChangedEvent`            | IsRemoved                               | `NoAdsEntitlement.Grant` / `Revoke`       |
| `ConnectivityChangedEvent`     | IsOnline                                | `ConnectivityWatcher` (every poll flip)   |
| `SceneTransitionStartedEvent`  | FromScene, ToScene                      | `SceneFlowManager.GoTo` (start)           |
| `SceneTransitionCompletedEvent`| FromScene, ToScene                      | `SceneFlowManager.GoTo` (end)             |
| `SceneLoadProgressEvent`       | Progress (0..1)                         | `SceneFlowManager` per frame              |

**Defining your own events:**

```csharp
public struct EnemyDefeatedEvent : IEvent
{
    public string EnemyType;
    public Vector3 Position;
}

EventBus.Publish(new EnemyDefeatedEvent { EnemyType = "boss", Position = transform.position });
```

Recommend `struct` not `class` — Publish allocates nothing for structs.

**Pattern:**
```csharp
private void OnEnable()  { EventBus.Subscribe<EnemyDefeatedEvent>(OnEnemyDefeated); }
private void OnDisable() { EventBus.Unsubscribe<EnemyDefeatedEvent>(OnEnemyDefeated); }
private void OnEnemyDefeated(EnemyDefeatedEvent e) { /* ... */ }
```

Always pair Subscribe with Unsubscribe in `OnDisable` or `OnDestroy` so you don't leak subscriptions across scene unloads.

---

# Part 5 — Prefab catalog

After running **Build All Prefabs**, you get the following in `Assets/Rinval/MGKit/Prefabs/`:

## Core (5)

| Prefab                  | Purpose                                                                               |
| ----------------------- | ------------------------------------------------------------------------------------- |
| `MGKitBootstrap.prefab` | Drop into scene 0. All global services as pre-wired children. DontDestroyOnLoad.      |
| `ServiceManager.prefab` | Drop into any other scene needing scene-scoped services. Empty list — fill it.        |
| `LoadingPanel.prefab`   | Full-screen transition overlay used by SceneFlowManager. Lives as bootstrap child.    |
| `HudRoot.prefab`        | Empty HUD Canvas with SafeAreaFitter, sortOrder 100. Drop your HUD widgets under it.  |
| `ConsentPopup.prefab`   | GDPR / ATT consent popup. Already wired to ConsentManager.                            |

## UI panels (7)

| Prefab                    | Purpose                                                                  |
| ------------------------- | ------------------------------------------------------------------------ |
| `GenericPopup.prefab`     | Title + body + OK button. Used by PopupQueue.                            |
| `ConfirmDialog.prefab`    | Are-you-sure with Yes/No. UnityEvents on each.                           |
| `Toast.prefab`            | Single toast notification (used by ToastQueue's pool).                   |
| `ToastQueue.prefab`       | Drop into any scene to enable `ToastQueue.Instance.Show(...)`.           |
| `PausePanel.prefab`       | Resume / Restart / Settings / MainMenu. Resume + Settings auto-wired.    |
| `SettingsPanel.prefab`    | SFX/Music sliders → AudioManager, haptics toggle → HapticManager, Close. |
| `ResultPanel.prefab`      | Win/Lose/RoundResult mode with stars + animated reward.                  |
| `NoConnectionBanner.prefab` | Slide-down banner driven by ConnectivityChangedEvent.                  |

## HUD widgets (4)

| Prefab                  | Purpose                                                                    |
| ----------------------- | -------------------------------------------------------------------------- |
| `CoinDisplay.prefab`    | Icon + count text bound to `"coins"` tag. Auto-updates on CurrencyChanged. |
| `GemDisplay.prefab`     | Same but `"gems"`. Demonstrates multi-currency pattern.                    |
| `CoinFly.prefab`        | Single coin sprite (used by CoinFlySpawner pool).                          |
| `StarRating.prefab`     | 3-star row, tunable colors. Used inside ResultPanel.                       |

## Buttons (3)

| Prefab                     | Purpose                                                          |
| -------------------------- | ---------------------------------------------------------------- |
| `RateUsButton.prefab`      | Drop in settings. Calls `RateGameManager.TryShow`.               |
| `ManagePrivacyButton.prefab` | Reopens consent popup. Required for analytics policy compliance. |
| `NoAdsButton.prefab`       | Hides itself when `NoAdsEntitlement.IsRemoved`.                  |

## Scene templates (2)

| Prefab                       | Purpose                                                       |
| ---------------------------- | ------------------------------------------------------------- |
| `MainMenuTemplate.prefab`    | Canvas with Play / Settings / Quit + version text.            |
| `GameplayHudTemplate.prefab` | HudRoot + Pause button + Score text + Coin display.           |

## Customizing prefabs

Two valid approaches:
1. **Edit the prefab directly.** Change colors, replace sprites, rearrange layouts. Re-running Build All Prefabs **regenerates** them so your edits will be lost — back up first or skip the rebuild.
2. **Author a Variant.** Right-click the prefab → Create → Prefab Variant. Edit the variant. Rebuilding the base prefab leaves your variant intact.

The variant approach is recommended for production projects.

---

# Part 6 — Configuration reference

Every Config SO field with defaults and notes.

## 6.1 `AudioConfig`

| Field           | Default | Notes                                                    |
| --------------- | ------- | -------------------------------------------------------- |
| `sfxVolume`     | 1.0     | Master multiplier for SFX category clips.                |
| `musicVolume`   | 1.0     | Master multiplier for Music category clips.              |
| `uiVolume`      | 1.0     | Master multiplier for UI category clips.                 |
| `ambientVolume` | 1.0     | Master multiplier for Ambient category clips.            |
| `startMuted`    | false   | If true, mute is on when AudioManager initializes.       |
| `entries[]`     | empty   | List of `AudioClipEntry` (tag, clip, category, volume, pitch range, loop). |

## 6.2 `HapticConfig`

| Field       | Default | Notes                                                    |
| ----------- | ------- | -------------------------------------------------------- |
| `enabled`   | true    | Master toggle. Player can flip via `HapticManager.Instance.Enabled`. |
| `entries[]` | empty   | List of `HapticEntry` (tag, preset).                     |

## 6.3 `ConsentConfig`

| Field                     | Default                          | Notes                                          |
| ------------------------- | -------------------------------- | ---------------------------------------------- |
| `_title`                  | "Privacy & Personalization"      | Popup title.                                   |
| `_body`                   | (long blurb)                     | Popup body.                                    |
| `_acceptLabel`            | "Accept"                         |                                                |
| `_declineLabel`           | "Decline"                        |                                                |
| `_privacyPolicyLabel`     | "Privacy Policy"                 |                                                |
| `_privacyPolicyUrl`       | "https://example.com/privacy"    | **Replace with your real URL.**                |
| `showPopupOnFirstLaunch`  | true                             | Auto-show on first run.                        |
| `waitForUserResponse`     | true                             | Block other services from booting until resolved. |

## 6.4 `RateGameConfig`

| Field                    | Default | Notes                                            |
| ------------------------ | ------- | ------------------------------------------------ |
| `_minDaysBetween`        | 90      | Apple StoreKit hint.                             |
| `_maxShownPerYear`       | 3       | Apple cap.                                       |
| `_appOpensBeforeFirst`   | 5       | Min app opens before first prompt.               |
| `_minSessionsBeforeFirst`| 3       | Min session count.                               |

## 6.5 `GameConfig`

| Field                  | Default       | Notes                                           |
| ---------------------- | ------------- | ----------------------------------------------- |
| `targetFrameRate`      | 60            | `Application.targetFrameRate`. -1 = leave unset. |
| `defaultLives`         | 3             | Buyer reads this from gameplay code.            |
| `scorePerCoin`         | 10            | Buyer reads this.                               |
| `totalLevels`          | 0             | Optional total level count.                     |
| `initialGameplayScene` | ""            | Optional first-gameplay scene name.             |

## 6.6 `CurrencyConfig`

`entries[]` — list of `CurrencyEntry`:

| Field            | Notes                                                              |
| ---------------- | ------------------------------------------------------------------ |
| `tag`            | String key. e.g. "coins", "gems", "energy".                        |
| `displayName`    | UI label.                                                          |
| `startingBalance`| Initial value (used on first launch when no PlayerPrefs entry).    |
| `icon`           | Sprite for HUD widget.                                             |
| `format`         | Optional string format. e.g. "{0} coins". Empty = "{0}".           |

## 6.7 `UIConfig`

| Field                    | Default                | Notes                                           |
| ------------------------ | ---------------------- | ----------------------------------------------- |
| `defaultShowAnimation`   | SlideFromBottom        | Used by panels that don't override.             |
| `defaultHideAnimation`   | SlideFromBottom        |                                                 |
| `showDuration`           | 0.25                   | Seconds.                                        |
| `hideDuration`           | 0.20                   |                                                 |
| `showCurve`              | EaseInOut              | AnimationCurve.                                 |
| `hideCurve`              | EaseInOut              |                                                 |
| `backdropColor`          | (0, 0, 0, 0.7)         | Color of the dim layer behind panels.           |
| `popups[]`               | empty                  | Tag→prefab map for `PopupQueue`.                |

## 6.8 `SceneFlowConfig`

| Field                     | Default | Notes                                            |
| ------------------------- | ------- | ------------------------------------------------ |
| `fadeInSeconds`           | 0.20    | Overlay fade-in time before scene loading.       |
| `fadeOutSeconds`          | 0.25    | Overlay fade-out time after new scene ready.     |
| `minLoadSeconds`          | 1.0     | Floor on visible duration. Prevents flash.       |
| `fillCatchUpSpeed`        | 1.5     | How fast the displayed bar lerps to its target.  |
| `postCompleteHoldSeconds` | 0.15    | Hold at 100% before fade-out.                    |
| `tips[]`                  | empty   | Optional tip strings rotated during transition.  |
| `tipRotationSeconds`      | 3       | Seconds between tip changes.                     |

---

# Part 7 — Recipes

Common tasks, copy-paste-ready.

## 7.1 Show a popup from gameplay code

```csharp
// One-shot ad-hoc popup using GenericPopup:
PopupQueue.Instance.Enqueue("generic_popup", priority: 0,
    payload: ("Welcome back!", "You earned 50 coins while you were away."));
```

The popup tag must exist in `UIConfig.popups[]` and the prefab must implement `IPopupReceiver` (the bundled `GenericPopup` does).

## 7.2 Show a confirm dialog before a destructive action

```csharp
if (UIManager.Instance.TryGet("ConfirmDialog", out var p) && p is ConfirmDialogController dlg)
{
    dlg.Configure(
        title: "Spend 100 gems?",
        body: "You can also wait 4 hours.",
        onYes: () => CurrencyManager.Instance.TrySpend("gems", 100),
        onNo: () => MSLogger.Log("User cancelled"));
    UIManager.Instance.Push("ConfirmDialog");
}
```

## 7.3 Award coins with the fly-to-HUD visual

```csharp
// On enemy death:
CurrencyManager.Instance.Add("coins", 25, fromWorldPos: enemy.transform.position);
// CoinFlySpawner (which lives on a Canvas in the scene) listens to CurrencyManager.CoinFlyRequested
// and spawns N pooled coin sprites that animate to the HUD anchor.
```

## 7.4 Fade music down during dialogue, restore after

```csharp
AudioManager.Instance.DuckMusic(to: 0.2f, seconds: 0.4f);
PlayDialogueLine();
StartCoroutine(RestoreAfter(dialogueLength));

IEnumerator RestoreAfter(float t) {
    yield return new WaitForSeconds(t);
    AudioManager.Instance.DuckMusic(to: AudioManager.Instance.MusicVolume, seconds: 0.6f);
}
```

## 7.5 Show "Saved!" toast after every save

```csharp
public void Save()
{
    /* ...your save code... */
    ToastQueue.Instance.Show("Saved!", ToastSeverity.Success);
}
```

## 7.6 Pause the game when player taps the pause button

```csharp
// In your HUD's pause button handler:
GameManager.Instance.RegisterState(new PauseState());   // do this once at boot
GameManager.Instance.TransitionTo("Pause");             // freezes time
UIManager.Instance.Push("PausePanel");                  // shows panel
// PausePanel's Resume button calls TransitionTo("Gameplay") + UIManager.Pop() automatically.
```

## 7.7 Subscribe to currency changes in your HUD widget

The kit ships `CurrencyDisplay` for the common case. For custom HUDs:

```csharp
private void OnEnable() { EventBus.Subscribe<CurrencyChangedEvent>(OnCoins); }
private void OnDisable() { EventBus.Unsubscribe<CurrencyChangedEvent>(OnCoins); }
private void OnCoins(CurrencyChangedEvent e)
{
    if (e.Tag != "coins") return;
    myText.text = e.NewBalance.ToString();
}
```

## 7.8 Reload current scene with the loading overlay

```csharp
SceneFlowManager.Instance.Reload();
```

That's it. Overlay fades in, scene reloads, overlay fades out. Scene services boot under the overlay.

## 7.9 Hide every ad-related UI when player buys No-Ads

```csharp
private void OnEnable() { EventBus.Subscribe<NoAdsChangedEvent>(OnNoAds); ApplyVisibility(); }
private void OnDisable() { EventBus.Unsubscribe<NoAdsChangedEvent>(OnNoAds); }
private void OnNoAds(NoAdsChangedEvent e) { ApplyVisibility(); }
private void ApplyVisibility() { gameObject.SetActive(!NoAdsEntitlement.IsRemoved); }
```

`NoAdsButton.prefab` does this for you. For other ad-related UI, copy this pattern.

## 7.10 First-time tutorial gate

```csharp
private void Start()
{
    if (!TutorialFlags.HasShown("intro_swipe"))
    {
        ShowSwipePointer();
    }
}

private void OnPlayerSwiped()
{
    HideSwipePointer();
    TutorialFlags.MarkShown("intro_swipe");
}
```

---

# Part 8 — Mobile optimization

## 8.1 Rules baked into the kit

- **Zero per-frame allocations on hot paths.** Audio play, panel animation, currency display, EventBus publish — all measured allocation-free in editor profiling.
- **Pooling everywhere.** `AudioSourcePool` for SFX, `ObjectPool<T>` generic pool used by CoinFly and Toast.
- **`Time.unscaledDeltaTime`** in every coroutine so animations work during pause and avoid TimeScale stutter.
- **One Canvas per panel.** Every panel prefab is its own Canvas. Tapping a button on the Pause panel doesn't dirty the HUD Canvas.
- **Library indexes built lazily.** Tag→entry maps in AudioConfig, HapticConfig, UIConfig, CurrencyConfig build their internal Dictionary on first lookup, not on Inspector load.
- **TextMeshPro everywhere.** Single shared font asset by default (LiberationSans SDF). Dynamic atlas off.
- **Reference resolution `1125 × 2436`** (iPhone X/11 portrait), `matchWidthOrHeight = 1` (match-height) — good baseline for tall modern phones.
- **`targetFrameRate = 60`** by default, configurable to 30 for battery mode via `MGKitBootstrap._targetFrameRate`.

## 8.2 Rules to follow in your own code

- **Cache `Component` references in `Awake`.** Never `GetComponent` in Update.
- **Avoid `FindObjectOfType` in hot paths.** OK at boot, banned in gameplay loops.
- **Reuse `StringBuilder`** for HUD text updates that change every frame.
- **Use TMP's `text.SetText(stringBuilder)` overload** to avoid string allocations.
- **Prefer `for (int i = 0; i < list.Count; i++)`** over `foreach` on `Dictionary` / `List` when you're in an Update path.
- **Mark internal types `sealed`** to help the JIT.
- **Use `Application.targetFrameRate = 30`** in your `MGKitBootstrap` settings for low-power gameplay (idle games, simulation games where 60fps is wasted).

## 8.3 Build size

Each subsystem lives in its own folder under `Runtime/`. Asmdefs aren't sliced per-feature today (single `Rinval.MSKit` runtime asmdef), but Unity's managed code stripping will remove unused public types in IL2CPP shipping builds. If you really don't need (say) the Currency system, you can delete the `Runtime/Currency/` folder and the rest of the kit still compiles.

---

# Part 9 — Integration guides

## 9.1 Firebase Analytics

The kit does not bundle an analytics SDK. To wire Firebase yourself:

1. Install the Firebase Unity SDK (Firebase Analytics specifically) per Google's instructions: https://firebase.google.com/docs/unity/setup
2. In your gameplay code, log events directly:
   ```csharp
   Firebase.Analytics.FirebaseAnalytics.LogEvent("level_complete",
       new Firebase.Analytics.Parameter("level", 5));
   ```
3. Gate analytics behind consent if you target GDPR regions:
   ```csharp
   if (ConsentManager.GdprStatus == ConsentStatus.Obtained)
       Firebase.Analytics.FirebaseAnalytics.LogEvent(...);
   ```

## 9.2 Google UMP (real GDPR consent flow)

The default consent flow is a self-contained popup (test-mode friendly). For the real Google UMP consent experience:

1. Install the Google Mobile Ads Unity package. UMP is bundled with it.
2. Add `RINVAL_MGKIT_UMP` to **Player Settings → Other Settings → Scripting Define Symbols** (per-platform).
3. Provide your privacy policy URL via `ConsentConfig.PrivacyPolicyUrl`.
4. The kit's `UmpHelper` will now hand control to UMP, which surfaces the official Google consent form on first launch when required.

## 9.3 Apple App Tracking Transparency

`AttHelper` is a stub. Two approaches:

1. **Use a Unity Asset Store ATT plugin** (e.g., the "Mobile Notifications" + companion ATT packages) and replace the body of `AttHelper.RequestAuthorization` with the plugin's call.
2. **Write a tiny native plugin** (Objective-C bridge + a C# wrapper). The kit's interface is already shaped to receive `AttStatus` callbacks.

`AttStatus` returns `Unsupported` on non-iOS platforms automatically; no buyer code change needed for cross-platform builds.

## 9.4 IAP (In-App Purchase) for No-Ads

The kit does not bundle IAP. After successful purchase, call:

```csharp
NoAdsEntitlement.Grant();
```

For testing, the demo's "Grant No-Ads" button calls this directly. Your real shop flow should:

1. Initiate the purchase via your IAP plugin (Unity IAP, RevenueCat, etc.)
2. On success callback: `NoAdsEntitlement.Grant()`
3. On restore-purchases: check the receipt validity, then `Grant()` again

The kit publishes `NoAdsChangedEvent` so any UI listening to it (banners, ad slots) hides itself reactively.

## 9.5 DOTween (optional)

The kit hand-rolls coroutine tweens for its own panel animations to stay zero-dependency. If your gameplay code uses DOTween:

- **No conflict** — DOTween and the kit's tweens coexist fine.
- The kit doesn't ship a DOTween adapter for panel animations. If you want DOTween-based panel animations, subclass `UIPanel` and override the animation routines.

## 9.6 Unity Localization

The kit doesn't ship a localization system. For TMP text in panels:

1. Install **Unity Localization** package via Package Manager.
2. Replace the TMP text in panel prefabs with TMP + `LocalizeStringEvent` component.
3. Configure your tables and let Localization resolve at runtime.

`LocaleDetector.Language` (the kit's helper) gives you the system language as a starting point if you want to auto-pick the locale.

---

# Part 10 — Stability notes

## 10.1 Why the C# namespace says `Rinval.MSKit`

The kit's product name is **MGKit**, but the C# namespace is `Rinval.MSKit`. This is intentional. "MSKit" inside the namespace is stable across the kit's history (MSKit was the original working title); the buyer-facing product is "MGKit". Touching the namespace would force every `using` statement and asmdef reference to change in 1.x updates.

You see "MGKit" everywhere visible: package name, menu paths (`Tools → MGKit → ...`), AddComponentMenu, console output (`[MGKit] BOOT → ...`). The namespace stays `Rinval.MSKit` as implementation detail.

## 10.2 PlayerPrefs keys

The kit writes the following keys, all prefixed `Rinval.MGKit.*`:

| Key                                | Owner                          |
| ---------------------------------- | ------------------------------ |
| `Rinval.MGKit.FirstLaunch`         | `FirstLaunch`                  |
| `Rinval.MGKit.Tutorial.<id>`       | `TutorialFlags`                |
| `Rinval.MGKit.RateShownCount`      | `RateGameManager`              |
| `Rinval.MGKit.RateLastShownTicks`  | `RateGameManager`              |
| `Rinval.MGKit.RateAppOpens`        | `RateGameManager`              |
| `Rinval.MGKit.RateSessions`        | `RateGameManager`              |
| `Rinval.MGKit.Currency.<tag>`      | `CurrencyManager`              |
| `Rinval.MGKit.NoAds`               | `NoAdsEntitlement`             |

These keys are stable across kit updates. Don't hand-edit them in shipping builds — use the manager APIs.

## 10.3 Forward compatibility

Public APIs (every `public` type and member of every manager, every Config SO field) are considered stable across 1.x releases. Internal types (`internal`/`private`) may change without notice.

Major version bumps (2.0, 3.0) may break public APIs. CHANGELOG will list breaking changes upfront.

---

# Part 11 — FAQ

**Q: Does MGKit work on iOS, Android, and standalone?**
A: Yes. Audio, UI, currency, scene flow are platform-agnostic. Haptics and Rate-Us are iOS+Android only (no-op elsewhere). ConsentService and AttHelper are iOS+Android only.

**Q: Can I use MGKit with the URP / HDRP / Built-in render pipelines?**
A: Yes. The kit doesn't touch shaders or render features. uGUI works in all pipelines. SafeAreaFitter, panel animations, transitions are all RP-agnostic.

**Q: Does MGKit support Unity 6 (2026.x)?**
A: The kit targets Unity 2020.3+ and uses no APIs deprecated through Unity 6. Should work without changes.

**Q: Can I delete subsystems I don't need?**
A: Yes. Delete the runtime folder (e.g., `Runtime/Currency/`) and any references in DemoController. Remaining systems compile independently.

**Q: Is the source code obfuscated?**
A: No. Full source is included, commented. Edit anything.

**Q: What's the license?**
A: The Unity Asset Store EULA. See `LICENSE.md`. You're licensed to use the kit in your own Unity projects and ship them. No redistribution of the source.

**Q: Why no DOTween?**
A: DOTween is great but has GC patterns we wanted to avoid for the kit's own UI tweens. Your gameplay code is welcome to use DOTween — there's no conflict.

**Q: Why no analytics?**
A: Analytics is too dependent on the buyer's stack (Firebase, GameAnalytics, custom backend, RevenueCat). Bundling one would be an Asset Store violation; bundling all would be bloat. We left it out so you can wire your preferred provider directly.

**Q: Can I rebrand MGKit (rename "MGKit" everywhere) for my project?**
A: Yes, all the user-facing strings are in editor menus and AddComponentMenu attributes. Sed/find-replace `MGKit` → `YourBrand`. Don't touch `Rinval.MSKit` namespace tokens; those are load-bearing.

**Q: Is there a Discord / community?**
A: Email `contact@rinvalai.com` for now.

---

# Part 12 — Troubleshooting

## 12.1 "Object at index 0 is null" when running Build Demo Scenes

This used to happen if `Build All Prefabs` hadn't been run yet — the SceneFlow demo expected the LoadingPanel prefab to exist. **Fixed in 1.0.0** — DemoSceneBuilder now auto-builds the LoadingPanel if missing. If you still see this, run **Build All Prefabs** first, then Build Demo Scenes.

## 12.2 "Character with Unicode value ★ was not found in [LiberationSans SDF]"

You added a star ★ or arrow → character to a TMP_Text. The default LiberationSans font asset doesn't have those glyphs. Two fixes:

1. Replace the character with ASCII (`*` for star, `->` for arrow).
2. Or generate a TMP font asset from a font with broader Unicode coverage (Window → TextMeshPro → Font Asset Creator).

## 12.3 PausePanel opens but Resume button does nothing

You have an old version of the prefab cached. Run **Tools → MGKit → Build All Prefabs** to regenerate. The `PausePanelController` component on the prefab wires the button on Awake.

## 12.4 SettingsPanel sliders don't change the volume

Same as above. The `SettingsPanelController` component must be on the prefab. Re-run Build All Prefabs.

## 12.5 Console: "ServiceManager: 'Foo' is not an IService and will be skipped"

You added a MonoBehaviour to a `ServiceManager._services` array that doesn't implement `IService`. Either implement the interface on Foo, or remove it from the array.

## 12.6 Demo scene doesn't auto-load from bootstrap

Check that `MGKitDemo` is in **File → Build Settings → Scenes In Build**. Build Demo Scenes adds it for you, but if you renamed or moved the scene, manually re-add it.

## 12.7 Loading screen never fades out / scene doesn't activate

Likely an exception thrown during scene service boot. Check the console for red errors *during* the loading overlay. Most common cause: a service's `Initialize` coroutine throws, leaving `IsReady = false`. The kit logs the throw — fix the underlying error.

## 12.8 Prefabs render at the wrong size on phones with different aspect ratios

The kit uses `referenceResolution = 1125 × 2436` and `matchWidthOrHeight = 1` (match-height). For tall thin phones, content scales by height. On a wide tablet, you may want a different match value — edit the `CanvasScaler` on each panel canvas, or adjust the constants in `PrefabUiHelpers.cs` and rebuild.

## 12.9 Where do PlayerPrefs go on each platform?

- **Editor / Standalone (Windows)**: registry — `HKCU\SOFTWARE\Unity\UnityEditor\<Company>\<Product>`
- **macOS**: `~/Library/Preferences/<bundle-id>.plist`
- **iOS**: NSUserDefaults
- **Android**: SharedPreferences

To wipe MGKit state during development: `PlayerPrefs.DeleteAll()` in your test code, or in Unity Editor: Edit → Clear All PlayerPrefs.

## 12.10 Still stuck

Email `contact@rinvalai.com` with:
- Unity version
- Target platform
- Console error text (copy-paste, don't screenshot)
- Steps to reproduce

---

# Appendix A — File structure

```
Assets/Tools/MGKit/
├── package.json                Unity Package Manager manifest
├── README.md                   Short overview (full manual is this file)
├── CHANGELOG.md                Version history
├── LICENSE.md                  Unity Asset Store EULA reference
├── Third Party Notices.md      Third-party attribution (currently empty)
├── Documentation/
│   ├── MGKit-Manual.md         This document
│   └── BUILD-PDF.md            How to export this manual to PDF
├── Runtime/                    All runtime source (asmdef: Rinval.MSKit)
│   ├── Audio/                  AudioManager + AudioConfig + pool
│   ├── Connectivity/           ConnectivityWatcher + Banner
│   ├── Consent/                ConsentManager, popup, UMP, ATT helpers
│   ├── Core/                   MSLogger
│   ├── Currency/               CurrencyManager + CoinFly
│   ├── Events/                 EventBus + IEvent + CoreEvents
│   ├── Ftue/                   FirstLaunch, LocaleDetector, TutorialFlags
│   ├── Game/                   GameManager + IGameState + States/
│   ├── Haptics/                HapticManager + HapticConfig
│   ├── Iap/                    NoAdsEntitlement + NoAdsButton
│   ├── Orientation/            OrientationManager + OrientationLock
│   ├── Platform/               MainThreadDispatcher, ConnectivityGuard, CoroutineRunner
│   ├── Pooling/                ObjectPool<T>
│   ├── Rate/                   RateGameManager + RateGameService + buttons
│   ├── SafeArea/               SafeAreaFitter
│   ├── SceneFlow/              SceneFlowManager + LoadingPanel + Config
│   ├── Scenes/                 SceneLoader (legacy) + SceneHistory
│   ├── Services/               IService, ServiceManager, IDataLibrary
│   ├── UI/                     UIManager, UIPanel, panel controllers, popups, toasts
│   └── MGKitBootstrap.cs       App-startup ServiceManager subclass
├── Editor/                     Editor-only code (asmdef: Rinval.MSKit.Editor)
│   ├── ConsentPopupPrefabBuilder.cs
│   ├── DemoSceneBuilder.cs
│   └── Prefabs/                One builder per prefab + BuildAllPrefabs
├── Demo/                       Demo scenes + controller (asmdef: Rinval.MSKit.Demo)
│   ├── DemoController.cs
│   ├── BootstrapToDemoLoader.cs
│   ├── MGKitBootstrap.unity    (regenerated by Build Demo Scenes)
│   ├── MGKitDemo.unity         (regenerated by Build Demo Scenes)
│   └── Configs/                Per-service config SOs used by demo
├── Prefabs/                    All prefabs (regenerated by Build All Prefabs)
└── Tests/Editor/               Edit-mode tests (asmdef: Rinval.MSKit.Tests.Editor)
```

# Appendix B — Editor menu reference

| Menu                                  | Purpose                                              |
| ------------------------------------- | ---------------------------------------------------- |
| Tools → MGKit → Build All Prefabs    | Regenerate every prefab.                             |
| Tools → MGKit → Build Demo Scenes    | Regenerate the bootstrap + demo scenes.              |
| Tools → MGKit → Create Consent Popup Prefab | Regenerate just `ConsentPopup.prefab`.        |
| Tools → MGKit → Prefabs → Build *    | Regenerate one specific prefab.                      |

---

*MGKit v1.0.0 · © Rinval Games · Unity Asset Store*
