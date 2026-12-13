using System.Globalization;
using EliteClone.Core;
using EliteClone.Economy;
using EliteClone.Ship;
using UnityEngine;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>
    /// Flight HUD status block under the minimap (top-right): credits, cargo, fuel, hull.
    /// Text is only rebuilt when a shown value changes, so it makes no garbage while flying.
    /// </summary>
    public class StatusHud : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float topOffset = 128f;   // canvas units below the top edge (under the minimap)
        [SerializeField] private float lowFraction = 0.25f;

        private static readonly Color Normal = new Color32(0x8f, 0xf8, 0xe2, 0xff);
        private static readonly Color Warning = new Color32(0xe8, 0x3b, 0x3b, 0xff);

        private Wallet wallet;
        private Cargo cargo;
        private Fuel fuel;
        private Health health;
        private Canvas canvas;
        private Text creditsText, cargoText, fuelText, hullText;
        private int shownCredits = -1, shownCargo = -1, shownCapacity = -1, shownFuel = -1, shownHull = -1;
        private ShipDocking docking;

        private void Awake()
        {
            if (player == null) player = FindAnyObjectByType<PlayerShipInput>()?.transform;
            if (player != null)
            {
                wallet = player.GetComponent<Wallet>();
                cargo = player.GetComponent<Cargo>();
                fuel = player.GetComponent<Fuel>();
                health = player.GetComponent<Health>();
                docking = player.GetComponent<ShipDocking>();
            }
            Build();
        }

        private void LateUpdate()
        {
            bool show = player != null && ClickToStart.HasStarted && (docking == null || !docking.IsDocked);
            if (canvas.enabled != show) canvas.enabled = show;
            if (!show) return;

            if (wallet != null && wallet.Credits != shownCredits)
            {
                shownCredits = wallet.Credits;
                creditsText.text = shownCredits.ToString("N0", CultureInfo.InvariantCulture) + " CR";
            }
            if (cargo != null && (cargo.Used != shownCargo || cargo.Capacity != shownCapacity))
            {
                shownCargo = cargo.Used;
                shownCapacity = cargo.Capacity;
                cargoText.text = $"CARGO {shownCargo}/{shownCapacity} t";
            }
            if (fuel != null)
            {
                int f = Mathf.CeilToInt(fuel.Current);
                if (f != shownFuel)
                {
                    shownFuel = f;
                    fuelText.text = $"FUEL {f}/{Mathf.RoundToInt(fuel.Capacity)}";
                    fuelText.color = fuel.Current <= fuel.Capacity * lowFraction ? Warning : Normal;
                }
            }
            if (health != null)
            {
                int h = Mathf.CeilToInt(health.Hull);
                if (h != shownHull)
                {
                    shownHull = h;
                    hullText.text = $"HULL {h}/{Mathf.RoundToInt(health.MaxHull)}";
                    hullText.color = health.Hull <= health.MaxHull * lowFraction ? Warning : Normal;
                }
            }
        }

        private void Build()
        {
            var go = new GameObject("StatusHudCanvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 95;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 1f;

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text Line(string name, int index)
            {
                var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
                rt.SetParent(go.transform, false);
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-10f, -topOffset - index * 18f);
                rt.sizeDelta = new Vector2(200f, 18f);
                var t = rt.gameObject.AddComponent<Text>();
                t.font = font;
                t.fontSize = 15;
                t.color = Normal;
                t.alignment = TextAnchor.UpperRight;
                t.raycastTarget = false;
                return t;
            }
            creditsText = Line("Credits", 0);
            cargoText = Line("Cargo", 1);
            fuelText = Line("Fuel", 2);
            hullText = Line("Hull", 3);
        }
    }
}
