using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EliteClone.Core
{
    /// <summary>
    /// Full-screen "Click to start" gate. Browsers only allow audio after a user gesture,
    /// so audio stays paused until the first click or key press. D6.3's title screen replaces
    /// the visuals, but the gate (HasStarted / Started) stays.
    /// </summary>
    public class ClickToStart : MonoBehaviour
    {
        public static bool HasStarted { get; private set; }
        public static event Action Started;

        [SerializeField] private string message = "CLICK TO START";
        [SerializeField] private string subMessage = "Apex Perilous";
        // Resurrect 64: #2e222f (background), #8ff8e2 / #0eaf9b (cyan UI ramp).
        [SerializeField] private Color backgroundColor = new Color32(0x2e, 0x22, 0x2f, 0xff);
        [SerializeField] private Color textColor = new Color32(0x8f, 0xf8, 0xe2, 0xff);
        [SerializeField] private Color subTextColor = new Color32(0x0e, 0xaf, 0x9b, 0xff);

        private GameObject overlay;

        private void Awake()
        {
            HasStarted = false;
            AudioListener.pause = true;
            BuildOverlay();
        }

        private void Update()
        {
            if (HasStarted) return;

            bool clicked = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool keyed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
            bool touched = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
            if (clicked || keyed || touched) Begin();
        }

        private void Begin()
        {
            HasStarted = true;
            AudioListener.pause = false;
            if (overlay != null) overlay.SetActive(false);
            Started?.Invoke();
        }

        private void BuildOverlay()
        {
            overlay = new GameObject("ClickToStartOverlay", typeof(Canvas), typeof(CanvasScaler));
            overlay.transform.SetParent(transform, false);

            var canvas = overlay.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;

            var scaler = overlay.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480, 270);
            scaler.matchWidthOrHeight = 1f;

            var bg = CreateChild("Background", overlay.transform);
            bg.AddComponent<Image>().color = backgroundColor;
            Stretch(bg.GetComponent<RectTransform>(), Vector2.zero, Vector2.one);

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            CreateLabel("Title", overlay.transform, subMessage, 24, subTextColor, font, new Vector2(0f, 0.55f), new Vector2(1f, 0.75f));
            CreateLabel("Prompt", overlay.transform, message, 16, textColor, font, new Vector2(0f, 0.35f), new Vector2(1f, 0.5f));
        }

        private static GameObject CreateChild(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void CreateLabel(string name, Transform parent, string text, int size, Color color, Font font, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = CreateChild(name, parent);
            var label = go.AddComponent<Text>();
            label.text = text;
            label.font = font;
            label.fontSize = size;
            label.color = color;
            label.alignment = TextAnchor.MiddleCenter;
            label.raycastTarget = false;
            Stretch(go.GetComponent<RectTransform>(), anchorMin, anchorMax);
        }

        private static void Stretch(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
