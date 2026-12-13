using System.Text;
using EliteClone.Ship;
using UnityEngine;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>
    /// Top-left debug readout: speed, Flight Assist state, boost status. Refreshes a few times a
    /// second to keep allocations low on web. Replaced by the real flight HUD later.
    /// </summary>
    public class DebugHud : MonoBehaviour
    {
        [SerializeField] private ShipThrusters ship;
        [SerializeField] private float refreshInterval = 0.1f;
        // Resurrect 64 cyan UI ramp.
        [SerializeField] private Color textColor = new Color32(0x8f, 0xf8, 0xe2, 0xff);

        private Text label;
        private FlightAssist flightAssist;
        private ShipBoost boost;
        private float nextRefresh;
        private readonly StringBuilder sb = new StringBuilder(128);

        private void Start()
        {
            if (ship == null) ship = FindAnyObjectByType<PlayerShipInput>()?.GetComponent<ShipThrusters>();
            if (ship != null)
            {
                flightAssist = ship.GetComponent<FlightAssist>();
                boost = ship.GetComponent<ShipBoost>();
            }
            BuildLabel();
        }

        private void Update()
        {
            if (ship == null || Time.unscaledTime < nextRefresh) return;
            nextRefresh = Time.unscaledTime + refreshInterval;

            sb.Clear();
            sb.Append("SPEED ").Append(ship.Body.linearVelocity.magnitude.ToString("0.0"))
              .Append(" / ").Append(ship.MaxSpeed.ToString("0")).Append('\n');
            sb.Append("FA ").Append(flightAssist != null && flightAssist.IsOn ? "ON" : "OFF").Append("  [Z]\n");
            sb.Append("BOOST ");
            if (boost == null) sb.Append("-");
            else if (boost.Current == ShipBoost.State.Ready) sb.Append("READY  [SHIFT]");
            else if (boost.IsBoosting) sb.Append("ACTIVE ").Append(boost.TimeRemaining.ToString("0.0")).Append('s');
            else sb.Append("COOLDOWN ").Append(boost.TimeRemaining.ToString("0.0")).Append('s');
            label.text = sb.ToString();
        }

        private void BuildLabel()
        {
            var canvasGo = new GameObject("DebugHudCanvas", typeof(Canvas), typeof(CanvasScaler));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 1f;

            var go = new GameObject("Label", typeof(RectTransform));
            go.transform.SetParent(canvasGo.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(10f, -8f);
            rt.sizeDelta = new Vector2(400f, 80f);

            label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = 16;
            label.color = textColor;
            label.raycastTarget = false;
            label.alignment = TextAnchor.UpperLeft;
        }
    }
}
