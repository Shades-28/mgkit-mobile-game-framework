using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Rinval.MSKit.Editor
{
    /// <summary>Shared UGUI/TMP construction helpers used by every MGKit prefab generator. Stops every builder from re-implementing MakeImage / MakeText / MakeButton.</summary>
    public static class PrefabUiHelpers
    {
        // -- Palette (dark mobile theme) --
        public static readonly Color BackdropColor = new Color(0f, 0f, 0f, 0.7f);
        public static readonly Color PanelColor = new Color(0.106f, 0.122f, 0.165f, 1f);   // #1B1F2A
        public static readonly Color SurfaceColor = new Color(0.06f, 0.07f, 0.09f, 1f);    // #0F1117
        public static readonly Color TextColor = Color.white;
        public static readonly Color SubTextColor = new Color(0.85f, 0.85f, 0.95f, 1f);
        public static readonly Color AccentBlue = new Color(0.239f, 0.663f, 0.988f, 1f);   // #3DA9FC
        public static readonly Color AccentGreen = new Color(0.298f, 0.686f, 0.314f, 1f);  // #4CAF50
        public static readonly Color AccentAmber = new Color(0.949f, 0.812f, 0.310f, 1f);  // #F2C94C
        public static readonly Color AccentRed = new Color(0.922f, 0.341f, 0.341f, 1f);    // #EB5757
        public static readonly Color SecondaryButton = new Color(0.27f, 0.30f, 0.36f, 1f);

        // Mobile reference resolution: iPhone X/11 portrait. Match-height (1) so UI scales by screen height — safer for tall modern phones than match-width.
        public const float ReferenceWidth = 1125f;
        public const float ReferenceHeight = 2436f;
        public const float MatchWidthOrHeight = 1f;

        // -- Constructors --

        public static GameObject MakeCanvas(string name, int sortingOrder = 0)
        {
            var go = new GameObject(name,
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            scaler.matchWidthOrHeight = MatchWidthOrHeight;
            return go;
        }

        public static GameObject MakePanelRoot(Transform parent, string name, Vector2 size, Color bg, bool fullScreen = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            var rt = (RectTransform)go.transform;
            if (fullScreen)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
            }
            else
            {
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = size;
                rt.anchoredPosition = Vector2.zero;
            }
            return go;
        }

        public static GameObject MakeImage(Transform parent, string name, Color color, bool stretch = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            if (stretch) Stretch(go);
            return go;
        }

        public static TMP_Text MakeText(Transform parent, string name, string content, int size, FontStyles style = FontStyles.Normal, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<TextMeshProUGUI>();
            t.text = content;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = TextColor;
            t.alignment = align;
            t.enableWordWrapping = true;
            return t;
        }

        public static GameObject MakeButton(Transform parent, string name, string label, Color bg, Vector2 size, int fontSize = 32)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = size;

            var lbl = MakeText(go.transform, "Label", label, fontSize, FontStyles.Bold);
            var lblRt = (RectTransform)lbl.transform;
            lblRt.anchorMin = Vector2.zero;
            lblRt.anchorMax = Vector2.one;
            lblRt.offsetMin = lblRt.offsetMax = Vector2.zero;

            var colors = go.GetComponent<Button>().colors;
            colors.highlightedColor = LerpAlpha(bg, 1.1f);
            colors.pressedColor = LerpAlpha(bg, 0.85f);
            colors.disabledColor = new Color(bg.r * 0.5f, bg.g * 0.5f, bg.b * 0.5f, 0.6f);
            go.GetComponent<Button>().colors = colors;

            return go;
        }

        public static GameObject MakeSlider(Transform parent, string name, float value)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var slider = go.GetComponent<Slider>();
            var bg = MakeImage(go.transform, "Background", new Color(0.18f, 0.20f, 0.25f, 1f), true);
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var fillRt = (RectTransform)fillArea.transform;
            fillRt.anchorMin = new Vector2(0, 0.25f);
            fillRt.anchorMax = new Vector2(1, 0.75f);
            fillRt.offsetMin = new Vector2(15, 0);
            fillRt.offsetMax = new Vector2(-15, 0);
            var fill = MakeImage(fillArea.transform, "Fill", AccentBlue, true);

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var hRt = (RectTransform)handleArea.transform;
            hRt.anchorMin = new Vector2(0, 0); hRt.anchorMax = new Vector2(1, 1);
            hRt.offsetMin = new Vector2(15, 0); hRt.offsetMax = new Vector2(-15, 0);
            var handle = MakeImage(handleArea.transform, "Handle", Color.white, false);
            var handleRt = (RectTransform)handle.transform;
            handleRt.sizeDelta = new Vector2(30, 30);

            slider.fillRect = (RectTransform)fill.transform;
            slider.handleRect = handleRt;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = value;
            return go;
        }

        public static GameObject MakeToggle(Transform parent, string name, string label, bool isOn)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            var toggle = go.GetComponent<Toggle>();

            var bg = MakeImage(go.transform, "Background", PanelColor, false);
            var bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = bgRt.anchorMax = new Vector2(0, 0.5f);
            bgRt.pivot = new Vector2(0, 0.5f);
            bgRt.sizeDelta = new Vector2(50, 50);
            bgRt.anchoredPosition = new Vector2(0, 0);

            var check = MakeImage(bg.transform, "Checkmark", AccentGreen, true);
            var checkRt = (RectTransform)check.transform;
            checkRt.offsetMin = new Vector2(8, 8);
            checkRt.offsetMax = new Vector2(-8, -8);

            var lbl = MakeText(go.transform, "Label", label, 28, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
            var lblRt = (RectTransform)lbl.transform;
            lblRt.anchorMin = lblRt.anchorMax = new Vector2(0, 0.5f);
            lblRt.pivot = new Vector2(0, 0.5f);
            lblRt.sizeDelta = new Vector2(400, 50);
            lblRt.anchoredPosition = new Vector2(70, 0);

            toggle.targetGraphic = bg.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = isOn;
            return go;
        }

        // -- Layout helpers --

        public static void Stretch(GameObject go)
        {
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public static void Anchor(GameObject go, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Vector2? pivot = null)
        {
            var rt = (RectTransform)go.transform;
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }

        // -- Asset I/O --

        public static GameObject SavePrefab(GameObject scene, string assetPath)
        {
            EnsureFolderForFile(assetPath);
            var prefab = PrefabUtility.SaveAsPrefabAsset(scene, assetPath);
            Object.DestroyImmediate(scene);
            return prefab;
        }

        public static void EnsureFolderForFile(string assetPath)
        {
            int slash = assetPath.LastIndexOf('/');
            if (slash <= 0) return;
            string folder = assetPath.Substring(0, slash);
            EnsureFolder(folder);
        }

        public static void EnsureFolder(string assetsRelativePath)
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

        // -- internals --

        private static Color LerpAlpha(Color c, float mul)
        {
            return new Color(Mathf.Clamp01(c.r * mul), Mathf.Clamp01(c.g * mul), Mathf.Clamp01(c.b * mul), c.a);
        }
    }
}
