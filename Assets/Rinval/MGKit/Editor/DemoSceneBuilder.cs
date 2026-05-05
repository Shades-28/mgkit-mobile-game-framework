using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Rinval.MSKit.Demo;

namespace Rinval.MSKit.Editor
{
    /// <summary>One-click demo generator. Tools → MGKit → Build Demo Scenes. Authors:
    /// 1) Configs/ folder with one SO per service.
    /// 2) MGKitBootstrap.unity scene with the global ServiceManager + global services + a loader that jumps to the demo scene when boot finishes.
    /// 3) MGKitDemo.unity scene with a scene-scoped ServiceManager + scene services + the demo Canvas.
    /// Both scenes added to Build Settings (bootstrap first).</summary>
    public static class DemoSceneBuilder
    {
        private const string Root = "Assets/Rinval/MGKit";
        private const string DemoFolder = Root + "/Demo";
        private const string PrefabsFolder = Root + "/Prefabs";
        private const string ConfigsFolder = DemoFolder + "/Configs";
        private const string BootstrapScenePath = DemoFolder + "/MGKitBootstrap.unity";
        private const string DemoScenePath = DemoFolder + "/MGKitDemo.unity";

        private const string AudioConfigPath = ConfigsFolder + "/AudioConfig.asset";
        private const string HapticConfigPath = ConfigsFolder + "/HapticConfig.asset";
        private const string RateConfigPath = ConfigsFolder + "/RateGameConfig.asset";
        private const string ConsentConfigPath = ConfigsFolder + "/ConsentConfig.asset";
        private const string GameConfigPath = ConfigsFolder + "/GameConfig.asset";
        private const string CurrencyConfigPath = ConfigsFolder + "/CurrencyConfig.asset";
        private const string UIConfigPath = ConfigsFolder + "/UIConfig.asset";
        private const string SceneFlowConfigPath = ConfigsFolder + "/SceneFlowConfig.asset";
        private const string ConsentPrefabPath = PrefabsFolder + "/ConsentPopup.prefab";
        private const string LoadingPanelPrefabPath = PrefabsFolder + "/LoadingPanel.prefab";

        [MenuItem("Tools/MGKit/Build Demo Scenes", priority = 20)]
        public static void Build()
        {
            EnsureFolder(DemoFolder);
            EnsureFolder(PrefabsFolder);
            EnsureFolder(ConfigsFolder);

            // 1. Configs (idempotent).
            var audioCfg = LoadOrCreate<AudioConfig>(AudioConfigPath);
            var hapticCfg = LoadOrCreate<HapticConfig>(HapticConfigPath);
            var rateCfg = LoadOrCreate<RateGameConfig>(RateConfigPath);
            var consentCfg = LoadOrCreate<ConsentConfig>(ConsentConfigPath);
            var gameCfg = LoadOrCreate<GameConfig>(GameConfigPath);
            var currencyCfg = LoadOrCreate<CurrencyConfig>(CurrencyConfigPath);
            var uiCfg = LoadOrCreate<UIConfig>(UIConfigPath);
            var sceneFlowCfg = LoadOrCreate<SceneFlowConfig>(SceneFlowConfigPath);

            // 2. Consent popup prefab (used by both scenes implicitly — instantiated in bootstrap).
            var consentPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ConsentPrefabPath);
            if (consentPrefab == null)
            {
                ConsentPopupPrefabBuilder.Create();
                consentPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ConsentPrefabPath);
            }

            // 2.5 Loading panel prefab (used in bootstrap as child).
            var loadingPanelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPanelPrefabPath);
            if (loadingPanelPrefab == null)
            {
                LoadingPanelPrefabBuilder.Build();
                loadingPanelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(LoadingPanelPrefabPath);
            }

            // 2.6 Wire UIConfig.popups BEFORE creating the new scene. NewScene(Single) reloads the asset
            // database and can invalidate freshly-created SO references that haven't been persisted to disk yet.
            WireDemoPopupLibrary(uiCfg);
            // Force-save so the SO is fully persisted before any scene-creation churn.
            AssetDatabase.SaveAssets();

            BuildBootstrapScene(audioCfg, hapticCfg, rateCfg, consentCfg, sceneFlowCfg, consentPrefab, loadingPanelPrefab);
            BuildDemoScene(uiCfg, gameCfg, currencyCfg);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AddToBuildSettings(BootstrapScenePath, 0);
            AddToBuildSettings(DemoScenePath, 1);

            EditorUtility.DisplayDialog("MGKit Demo Built",
                "Two scenes created:\n" +
                $"• {BootstrapScenePath}  (boots globals → loads demo)\n" +
                $"• {DemoScenePath}  (UI + currency + daily + game state)\n\n" +
                "Configs in:\n" +
                $"{ConfigsFolder}\n\n" +
                "Open MGKitBootstrap and press Play.",
                "OK");
            EditorSceneManager.OpenScene(BootstrapScenePath);
        }

        // -------- Bootstrap scene --------

        private static void BuildBootstrapScene(AudioConfig audioCfg, HapticConfig hapticCfg, RateGameConfig rateCfg,
            ConsentConfig consentCfg, SceneFlowConfig sceneFlowCfg,
            GameObject consentPrefab, GameObject loadingPanelPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Bootstrap parent first so we can attach every service as a child.
            var bootstrapGo = new GameObject("MGKitBootstrap");
            var bootstrap = bootstrapGo.AddComponent<MGKitBootstrap>();
            SetField(bootstrap, "_targetFrameRate", 60);
            SetField(bootstrap, "_verboseLogging", true);

            var consentInstance = (GameObject)PrefabUtility.InstantiatePrefab(consentPrefab, scene);
            consentInstance.name = "ConsentPopup";
            consentInstance.transform.SetParent(bootstrapGo.transform, false);
            var consentController = consentInstance.GetComponent<ConsentPopupController>();
            consentController.SetConfig(consentCfg);

            var audioMgr = AddServiceUnder<AudioManager>("AudioManager", bootstrapGo.transform);
            SetField(audioMgr, "_config", audioCfg);

            var hapticMgr = AddServiceUnder<HapticManager>("HapticManager", bootstrapGo.transform);
            SetField(hapticMgr, "_config", hapticCfg);

            var consentSvc = AddServiceUnder<ConsentService>("ConsentService", bootstrapGo.transform);
            SetField(consentSvc, "_config", consentCfg);
            SetField(consentSvc, "_popup", consentController);

            var rateSvc = AddServiceUnder<RateGameService>("RateGameService", bootstrapGo.transform);
            SetField(rateSvc, "_config", rateCfg);

            var connectivityGo = new GameObject("ConnectivityWatcher");
            connectivityGo.transform.SetParent(bootstrapGo.transform, false);
            var connectivity = connectivityGo.AddComponent<ConnectivityWatcher>();

            // SceneFlowManager + LoadingPanel as children of bootstrap so they survive scene loads.
            var flowSvc = AddServiceUnder<SceneFlowManager>("SceneFlowManager", bootstrapGo.transform);
            SetField(flowSvc, "_config", sceneFlowCfg);

            LoadingPanel loadingPanel = null;
            if (loadingPanelPrefab != null)
            {
                var lpInstance = (GameObject)PrefabUtility.InstantiatePrefab(loadingPanelPrefab, scene);
                lpInstance.name = "LoadingPanel";
                lpInstance.transform.SetParent(bootstrapGo.transform, false);
                loadingPanel = lpInstance.GetComponent<LoadingPanel>();
            }
            if (loadingPanel != null)
            {
                SetField(flowSvc, "_loadingPanel", loadingPanel);
                SetField(bootstrap, "_loadingPanel", loadingPanel);
            }

            SetField(bootstrap, "_services", new MonoBehaviour[]
            {
                consentSvc, audioMgr, hapticMgr, rateSvc, connectivity, flowSvc
            });

            // Loader that jumps to the demo scene once globals are ready.
            var loaderGo = new GameObject("BootstrapToDemoLoader");
            loaderGo.transform.SetParent(bootstrapGo.transform, false);
            loaderGo.AddComponent<BootstrapToDemoLoader>();

            EnsureEventSystem();
            EditorSceneManager.SaveScene(scene, BootstrapScenePath);
        }

        // -------- Demo scene --------

        private static void BuildDemoScene(UIConfig uiCfg, GameConfig gameCfg, CurrencyConfig currencyCfg)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // (UIConfig.popups was wired before scene creation in Build())

            // -- 2. Scene-scoped ServiceManager + scene services as children.
            var smGo = new GameObject("ServiceManager");
            var sm = smGo.AddComponent<ServiceManager>();

            var uiMgr = AddServiceUnder<UIManager>("UIManager", smGo.transform);
            SetField(uiMgr, "_config", uiCfg);

            var popupQueue = AddServiceUnder<PopupQueue>("PopupQueue", smGo.transform);
            SetField(popupQueue, "_config", uiCfg);

            var gameMgr = AddServiceUnder<GameManager>("GameManager", smGo.transform);
            SetField(gameMgr, "_config", gameCfg);

            var currencyMgr = AddServiceUnder<CurrencyManager>("CurrencyManager", smGo.transform);
            SetField(currencyMgr, "_config", currencyCfg);

            SetField(sm, "_services", new MonoBehaviour[] { uiMgr, popupQueue, gameMgr, currencyMgr });

            // -- 3. Persistent panels in the scene (each auto-registers with UIManager via UIPanelAutoRegister).
            InstantiatePanelInScene("Pause", PrefabsFolder + "/PausePanel.prefab", scene, "PausePanel");
            InstantiatePanelInScene("Settings", PrefabsFolder + "/SettingsPanel.prefab", scene, "SettingsPanel");
            InstantiatePanelInScene("Result", PrefabsFolder + "/ResultPanel.prefab", scene, "ResultPanel");

            // -- 4. ToastQueue + NoConnectionBanner (ambient UI, not panel-stack-managed).
            InstantiateAtSceneRoot(PrefabsFolder + "/ToastQueue.prefab", scene, "ToastQueue");
            InstantiateAtSceneRoot(PrefabsFolder + "/NoConnectionBanner.prefab", scene, "NoConnectionBanner");

            // -- 5. Demo Canvas with status area + scroll list of buttons.
            var canvasGo = new GameObject("DemoCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(SafeAreaFitter), typeof(DemoController));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1125, 2436);
            scaler.matchWidthOrHeight = 1f;

            var bg = MakeImage(canvasGo.transform, "Background", new Color(0.08f, 0.09f, 0.12f, 1f));
            Stretch(bg);

            // Title.
            var title = MakeText(canvasGo.transform, "Title", "MGKit - Mobile Game Framework", 54, FontStyles.Bold);
            PlaceTopAnchored(title.gameObject, new Vector2(0, -50), new Vector2(1080, 80));

            // Status area: 2 lines (status + last event).
            var statusBox = new GameObject("StatusBox", typeof(RectTransform), typeof(Image));
            statusBox.transform.SetParent(canvasGo.transform, false);
            statusBox.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.20f, 0.85f);
            PlaceTopAnchored(statusBox, new Vector2(0, -150), new Vector2(1080, 220));

            var statusLine = MakeText(statusBox.transform, "StatusLine", "...", 24, FontStyles.Normal);
            statusLine.color = new Color(0.85f, 0.90f, 1f);
            statusLine.alignment = TextAlignmentOptions.MidlineLeft;
            statusLine.enableWordWrapping = true;
            var slRt = (RectTransform)statusLine.transform;
            slRt.anchorMin = new Vector2(0, 0.5f); slRt.anchorMax = new Vector2(1, 1f);
            slRt.offsetMin = new Vector2(20, 0); slRt.offsetMax = new Vector2(-20, -10);

            var eventLine = MakeText(statusBox.transform, "EventLine", "Ready.", 24, FontStyles.Italic);
            eventLine.color = new Color(0.75f, 1f, 0.75f);
            eventLine.alignment = TextAlignmentOptions.MidlineLeft;
            eventLine.enableWordWrapping = true;
            var elRt = (RectTransform)eventLine.transform;
            elRt.anchorMin = new Vector2(0, 0); elRt.anchorMax = new Vector2(1, 0.5f);
            elRt.offsetMin = new Vector2(20, 10); elRt.offsetMax = new Vector2(-20, 0);

            // Scrollable button list.
            var (scrollRect, content) = MakeScrollList(canvasGo.transform, new Vector2(0, -440), new Vector2(1080, 2200));
            _ = scrollRect;

            // -- 6. Buttons.
            var c = PrefabUiHelpers.AccentBlue;
            var c2 = PrefabUiHelpers.AccentGreen;
            var c3 = PrefabUiHelpers.AccentAmber;
            var c4 = PrefabUiHelpers.AccentRed;
            var cP = new Color(0.55f, 0.45f, 0.85f); // purple
            var cT = PrefabUiHelpers.SecondaryButton;

            // Section header helper.
            MakeSectionHeader(content, "Audio · Haptics · Rate · Consent");
            var sfxBtn = MakeListButton(content, "PlaySfx", "Play SFX", c);
            var musicBtn = MakeListButton(content, "PlayMusic", "Play Music (crossfade)", c2);
            var hapticLightBtn = MakeListButton(content, "HapticLight", "Haptic Light", cP);
            var hapticHeavyBtn = MakeListButton(content, "HapticHeavy", "Haptic Heavy", c4);
            var rateBtn = MakeListButton(content, "RateBtn", "Try Rate Prompt", c3);
            var consentBtn = MakeListButton(content, "ManageConsent", "Manage Privacy", cT);

            MakeSectionHeader(content, "Currency");
            var addCoinsBtn = MakeListButton(content, "AddCoins", "+25 Coins", c2);
            var spendCoinsBtn = MakeListButton(content, "SpendCoins", "Spend 10 Coins", c4);
            var addGemsBtn = MakeListButton(content, "AddGems", "+5 Gems", c);
            var coinFlyBtn = MakeListButton(content, "CoinFly", "Coin Fly (+50, animated)", c3);

            MakeSectionHeader(content, "UI · Popups · Toasts");
            var pauseBtn = MakeListButton(content, "OpenPause", "Open PausePanel", cT);
            var settingsBtn = MakeListButton(content, "OpenSettings", "Open SettingsPanel", cT);
            var resultBtn = MakeListButton(content, "OpenResult", "Show ResultPanel (Win, 3 stars, +100)", c2);
            var enqueuePopupsBtn = MakeListButton(content, "EnqueuePopups", "Enqueue 3 Popups (priority + dedupe)", c);
            var toastInfoBtn = MakeListButton(content, "ToastInfo", "Toast (Info)", c);
            var toastSuccessBtn = MakeListButton(content, "ToastSuccess", "Toast (Success)", c2);
            var toastErrorBtn = MakeListButton(content, "ToastError", "Toast (Error)", c4);

            MakeSectionHeader(content, "Game State · Scene · Connectivity · No-Ads");
            var cycleStateBtn = MakeListButton(content, "CycleGameState", "Cycle Game State", cP);
            var reloadBtn = MakeListButton(content, "ReloadScene", "Reload Scene (loading overlay)", c);
            var offlineBtn = MakeListButton(content, "ToggleOffline", "Toggle Offline Simulation", c4);
            var grantNoAdsBtn = MakeListButton(content, "GrantNoAds", "Grant No-Ads Entitlement", c2);
            var revokeNoAdsBtn = MakeListButton(content, "RevokeNoAds", "Revoke No-Ads", cT);

            // Resize content to fit children.
            ResizeScrollContent(content);

            // -- 7. Wire DemoController references.
            var demo = canvasGo.GetComponent<DemoController>();
            demo.statusLine = statusLine;
            demo.eventLogLine = eventLine;
            demo.playSfxBtn = sfxBtn.GetComponent<Button>();
            demo.playMusicBtn = musicBtn.GetComponent<Button>();
            demo.hapticLightBtn = hapticLightBtn.GetComponent<Button>();
            demo.hapticHeavyBtn = hapticHeavyBtn.GetComponent<Button>();
            demo.rateBtn = rateBtn.GetComponent<Button>();
            demo.manageConsentBtn = consentBtn.GetComponent<Button>();
            demo.addCoinsBtn = addCoinsBtn.GetComponent<Button>();
            demo.spendCoinsBtn = spendCoinsBtn.GetComponent<Button>();
            demo.addGemsBtn = addGemsBtn.GetComponent<Button>();
            demo.coinFlyBtn = coinFlyBtn.GetComponent<Button>();
            demo.openPausePanelBtn = pauseBtn.GetComponent<Button>();
            demo.openSettingsPanelBtn = settingsBtn.GetComponent<Button>();
            demo.openResultPanelBtn = resultBtn.GetComponent<Button>();
            demo.enqueuePopupsBtn = enqueuePopupsBtn.GetComponent<Button>();
            demo.toastInfoBtn = toastInfoBtn.GetComponent<Button>();
            demo.toastSuccessBtn = toastSuccessBtn.GetComponent<Button>();
            demo.toastErrorBtn = toastErrorBtn.GetComponent<Button>();
            demo.cycleGameStateBtn = cycleStateBtn.GetComponent<Button>();
            demo.reloadSceneBtn = reloadBtn.GetComponent<Button>();
            demo.toggleOfflineBtn = offlineBtn.GetComponent<Button>();
            demo.grantNoAdsBtn = grantNoAdsBtn.GetComponent<Button>();
            demo.revokeNoAdsBtn = revokeNoAdsBtn.GetComponent<Button>();
            demo.consentPopup = null; // resolved at runtime via FindObjectOfType
            demo.coinFlyOriginRect = (RectTransform)coinFlyBtn.transform;

            EnsureEventSystem();
            EditorSceneManager.SaveScene(scene, DemoScenePath);
        }

        // --- Helpers used by the demo scene builder ---

        private static void WireDemoPopupLibrary(UIConfig uiCfg)
        {
            // Defensive re-load: NewScene(Single) calls earlier in the pipeline can invalidate
            // freshly-created SO references. Re-fetch from the asset database by path.
            if (uiCfg == null) uiCfg = AssetDatabase.LoadAssetAtPath<UIConfig>(UIConfigPath);
            if (uiCfg == null) { Debug.LogWarning($"DemoSceneBuilder.WireDemoPopupLibrary: UIConfig not found at {UIConfigPath}"); return; }

            var generic = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabsFolder + "/GenericPopup.prefab");
            if (generic == null)
            {
                Debug.LogWarning("DemoSceneBuilder.WireDemoPopupLibrary: GenericPopup.prefab not found — popup-queue demo button will warn at click. Run 'Build All Prefabs' to create it.");
                return;
            }

            var so = new SerializedObject(uiCfg);
            var prop = so.FindProperty("_popups");
            if (prop == null) return;

            // Build a simple list — preserve any pre-existing entries the user added.
            var entries = new System.Collections.Generic.List<(string tag, GameObject prefab, int priority)>();
            for (int i = 0; i < prop.arraySize; i++)
            {
                var el = prop.GetArrayElementAtIndex(i);
                var tag = el.FindPropertyRelative("tag").stringValue;
                var pf = el.FindPropertyRelative("prefab").objectReferenceValue as GameObject;
                var pr = el.FindPropertyRelative("defaultPriority").intValue;
                if (string.IsNullOrEmpty(tag)) continue;
                if (tag == "info_popup" || tag == "urgent_popup") continue;
                entries.Add((tag, pf, pr));
            }
            entries.Add(("info_popup", generic, 0));
            entries.Add(("urgent_popup", generic, 10));

            prop.arraySize = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                var el = prop.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("tag").stringValue = entries[i].tag;
                el.FindPropertyRelative("prefab").objectReferenceValue = entries[i].prefab;
                el.FindPropertyRelative("defaultPriority").intValue = entries[i].priority;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(uiCfg);
        }

        private static void InstantiatePanelInScene(string label, string prefabPath, UnityEngine.SceneManagement.Scene scene, string panelId)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) { Debug.LogWarning($"DemoSceneBuilder: panel prefab not found: {prefabPath}"); return; }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = panelId;
            // Ensure UIPanelAutoRegister is present so it registers with UIManager on Start.
            var panel = instance.GetComponent<UIPanel>();
            if (panel != null && instance.GetComponent<UIPanelAutoRegister>() == null)
                instance.AddComponent<UIPanelAutoRegister>();
            // Force the panel id to match what DemoController.Push(id) will request.
            if (panel != null)
            {
                var so = new SerializedObject(panel);
                var p = so.FindProperty("_panelId");
                if (p != null) { p.stringValue = panelId; so.ApplyModifiedPropertiesWithoutUndo(); }
            }
            // Keep active — UIPanelAutoRegister fires on Start, then UIManager.Register flips alpha=0 and deactivates the GO. Setting inactive here would prevent Start from running.
            _ = label;
        }

        private static GameObject InstantiateAtSceneRoot(string prefabPath, UnityEngine.SceneManagement.Scene scene, string newName)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) { Debug.LogWarning($"DemoSceneBuilder: prefab not found: {prefabPath}"); return null; }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.name = newName;
            return instance;
        }

        private static (UnityEngine.UI.ScrollRect, RectTransform) MakeScrollList(Transform parent, Vector2 anchoredPos, Vector2 size)
        {
            var scrollGo = new GameObject("ButtonScroll", typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.ScrollRect));
            scrollGo.transform.SetParent(parent, false);
            scrollGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.15f);
            var srRt = (RectTransform)scrollGo.transform;
            srRt.anchorMin = new Vector2(0.5f, 1f);
            srRt.anchorMax = new Vector2(0.5f, 1f);
            srRt.pivot = new Vector2(0.5f, 1f);
            srRt.sizeDelta = size;
            srRt.anchoredPosition = anchoredPos;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(UnityEngine.UI.Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            // Mask requires a Graphic. Keep the Image fully opaque white (the standard Unity convention)
            // and rely on Mask.showMaskGraphic=false to hide it at runtime — the rendered result is the
            // same as a near-zero alpha but the inspector reads cleanly.
            viewport.GetComponent<Image>().color = Color.white;
            viewport.GetComponent<UnityEngine.UI.Mask>().showMaskGraphic = false;
            var vRt = (RectTransform)viewport.transform;
            vRt.anchorMin = Vector2.zero; vRt.anchorMax = Vector2.one;
            vRt.offsetMin = vRt.offsetMax = Vector2.zero;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var contentRt = (RectTransform)content.transform;
            contentRt.anchorMin = new Vector2(0, 1); contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1f);
            contentRt.anchoredPosition = Vector2.zero;
            contentRt.sizeDelta = new Vector2(0, 0);
            var vlg = content.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 16;
            vlg.padding = new RectOffset(40, 40, 20, 40);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            var fitter = content.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var sr = scrollGo.GetComponent<UnityEngine.UI.ScrollRect>();
            sr.content = contentRt;
            sr.viewport = vRt;
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = UnityEngine.UI.ScrollRect.MovementType.Elastic;

            return (sr, contentRt);
        }

        private static void ResizeScrollContent(RectTransform content)
        {
            // ContentSizeFitter handles this at runtime; no manual sizing needed.
            _ = content;
        }

        private static void MakeSectionHeader(Transform parent, string text)
        {
            var t = MakeText(parent, "Section_" + text, text, 26, FontStyles.Bold);
            t.color = new Color(0.65f, 0.85f, 1f);
            t.alignment = TextAlignmentOptions.MidlineLeft;
            var le = t.gameObject.AddComponent<LayoutElement>();
            le.minHeight = 50;
            le.preferredHeight = 50;
        }

        private static GameObject MakeListButton(Transform parent, string name, string label, Color color)
        {
            var go = new GameObject(name, typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            var le = go.GetComponent<LayoutElement>();
            le.preferredHeight = 100;
            le.minHeight = 100;
            var lbl = MakeText(go.transform, "Label", label, 30, FontStyles.Bold);
            lbl.alignment = TextAlignmentOptions.Center;
            var lblRt = (RectTransform)lbl.transform;
            lblRt.anchorMin = Vector2.zero; lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = lblRt.offsetMax = Vector2.zero;
            return go;
        }

        // -------- helpers --------

        private static T AddService<T>(string name) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            return go.AddComponent<T>();
        }

        private static T AddServiceUnder<T>(string name, Transform parent) where T : MonoBehaviour
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.AddComponent<T>();
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null) return;
            var es = new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
            _ = es;
        }

        private static void SetField(Object target, string fieldName, object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null) { Debug.LogWarning($"DemoSceneBuilder: field '{fieldName}' not found on {target.GetType().Name}"); return; }
            switch (prop.propertyType)
            {
                case SerializedPropertyType.ObjectReference: prop.objectReferenceValue = value as Object; break;
                case SerializedPropertyType.Boolean: prop.boolValue = (bool)value; break;
                case SerializedPropertyType.Integer: prop.intValue = (int)value; break;
                case SerializedPropertyType.Float: prop.floatValue = (float)value; break;
                case SerializedPropertyType.String: prop.stringValue = (string)value; break;
                case SerializedPropertyType.Generic:
                    if (value is Object[] objArr)
                    {
                        prop.arraySize = objArr.Length;
                        for (int i = 0; i < objArr.Length; i++)
                            prop.GetArrayElementAtIndex(i).objectReferenceValue = objArr[i];
                    }
                    else if (value is MonoBehaviour[] mbArr)
                    {
                        prop.arraySize = mbArr.Length;
                        for (int i = 0; i < mbArr.Length; i++)
                            prop.GetArrayElementAtIndex(i).objectReferenceValue = mbArr[i];
                    }
                    break;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            var so = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(so, path);
            return so;
        }

        private static void EnsureFolder(string assetsRelativePath)
        {
            if (AssetDatabase.IsValidFolder(assetsRelativePath)) return;
            var parts = assetsRelativePath.Split('/');
            string cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }

        private static void AddToBuildSettings(string scenePath, int desiredIndex)
        {
            var existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
                if (existing[i].path == scenePath) return;
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(existing);
            list.Insert(System.Math.Min(desiredIndex, list.Count), new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static GameObject MakeImage(Transform parent, string name, Color c)
        {
            var go = new GameObject(name, typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = c;
            return go;
        }

        private static TMP_Text MakeText(Transform parent, string name, string content, int size, FontStyles style)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = content;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = Color.white;
            t.alignment = TextAlignmentOptions.Center;
            t.enableWordWrapping = true;
            return t;
        }

        private static GameObject MakeButton(Transform parent, string name, string label, Color bg, int row, int rowCount)
        {
            var go = new GameObject(name, typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(700, 110);
            float spacing = 130f;
            float total = rowCount * spacing;
            float startY = total * 0.5f - spacing * 0.5f;
            rt.anchoredPosition = new Vector2(0, startY - row * spacing - 100);
            var lbl = MakeText(go.transform, "Label", label, 32, FontStyles.Bold);
            var lblRt = lbl.GetComponent<RectTransform>();
            lblRt.anchorMin = Vector2.zero;
            lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = lblRt.offsetMax = Vector2.zero;
            return go;
        }

        private static void PlaceTopAnchored(GameObject go, Vector2 anchoredPos, Vector2 size)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }

        private static void Stretch(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
