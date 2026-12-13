using EliteClone.Ship;
using UnityEngine;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>One-line status message near the bottom of the screen (docking replies etc.).</summary>
    public class HudMessage : MonoBehaviour
    {
        [SerializeField] private ShipDocking docking;
        [SerializeField] private float holdSeconds = 3.5f;
        // Resurrect 64 cyan UI ramp.
        [SerializeField] private Color textColor = new Color32(0x8f, 0xf8, 0xe2, 0xff);

        private Text label;
        private float shownAt = -100f;

        private void Start()
        {
            BuildLabel();
            if (docking == null) docking = FindAnyObjectByType<PlayerShipInput>()?.GetComponent<ShipDocking>();
            if (docking != null) docking.Message += Show;
        }

        private void OnDestroy()
        {
            if (docking != null) docking.Message -= Show;
        }

        public void Show(string text)
        {
            label.text = text;
            shownAt = Time.unscaledTime;
        }

        private void Update()
        {
            // Shown or hidden, no alpha fade: partial alpha would blend into off-palette colors.
            label.enabled = Time.unscaledTime - shownAt < holdSeconds;
        }

        private void BuildLabel()
        {
            var canvasGo = new GameObject("HudMessageCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 110;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 1f;

            var go = new GameObject("Message", typeof(RectTransform));
            go.transform.SetParent(canvasGo.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 60f);
            rt.sizeDelta = new Vector2(-40f, 30f);

            label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 18;
            label.color = textColor;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            label.enabled = false;
        }
    }
}
