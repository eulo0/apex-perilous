using System.Collections.Generic;
using EliteClone.Core;
using EliteClone.Ship;
using EliteClone.World;
using UnityEngine;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>
    /// Navigation HUD: for every station and planet, a name + distance label under it when on screen,
    /// or an arrow at the screen edge pointing to it when off screen. Plus a north-up minimap
    /// (top-right) with the star, planets and stations around the player; far ones sit on the rim.
    /// Built in code on start; markers are rebuilt whenever a system loads.
    /// </summary>
    [DefaultExecutionOrder(1000)] // after the camera has moved this frame
    public class NavHud : MonoBehaviour
    {
        [SerializeField] private SystemLoader loader;
        [SerializeField] private Transform player;

        [Header("Sprites (white, tinted)")]
        [SerializeField] private Sprite arrowSprite;
        [SerializeField] private Sprite discSprite;
        [SerializeField] private Sprite ringSprite;
        [SerializeField] private Sprite dotSprite;
        [SerializeField] private Sprite shipMarkerSprite;

        [Header("Layout (canvas units, 960x540 reference)")]
        [SerializeField] private float edgeMargin = 26f;
        [SerializeField] private float arrowLabelGap = 24f;
        [SerializeField] private float minimapSize = 112f;
        [Tooltip("World units from the player to the minimap's rim.")]
        [SerializeField] private float minimapRange = 160f;

        [Header("Resurrect 64 colors")]
        [SerializeField] private Color stationColor = new Color32(0x8f, 0xf8, 0xe2, 0xff);
        [SerializeField] private Color planetColor = new Color32(0x8f, 0xd3, 0xff, 0xff);
        [SerializeField] private Color starColor = new Color32(0xf9, 0xc2, 0x2b, 0xff);
        [SerializeField] private Color playerColor = new Color32(0xff, 0xff, 0xff, 0xff);
        [SerializeField] private Color minimapFill = new Color32(0x2e, 0x22, 0x2f, 0xd0);
        [SerializeField] private Color minimapRim = new Color32(0x0b, 0x8a, 0x8f, 0xff);

        private class Marker
        {
            public Transform target;
            public float labelDrop;            // world units from centre to bottom edge of the body
            public RectTransform arrow;        // null for minimap-only markers (the star)
            public RectTransform label;
            public Text distance;
            public RectTransform blip;
            public int lastDistance = -1;
            public float halfWidth;            // label half-width in canvas units, for overlap checks
        }

        private readonly List<Marker> markers = new List<Marker>();
        private readonly List<Marker> placed = new List<Marker>();
        private const float LabelHeight = 26f;
        private static readonly string[] distanceStrings = new string[10000];

        private Camera cam;
        private Canvas canvas;
        private RectTransform markerRoot;
        private RectTransform blipRoot;
        private RectTransform shipMarker;
        private ShipDocking docking;
        private Font font;

        private void Awake()
        {
            if (loader == null) loader = FindAnyObjectByType<SystemLoader>();
            if (player == null) player = FindAnyObjectByType<PlayerShipInput>()?.transform;
            if (player != null) docking = player.GetComponent<ShipDocking>();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildCanvas();
        }

        private void OnEnable()
        {
            if (loader != null) loader.SystemLoaded += OnSystemLoaded;
        }

        private void OnDisable()
        {
            if (loader != null) loader.SystemLoaded -= OnSystemLoaded;
        }

        private void Start()
        {
            cam = Camera.main;
            if (loader != null && loader.Current != null) OnSystemLoaded(loader.Current);
        }

        // ---------- building ----------

        private void BuildCanvas()
        {
            var go = new GameObject("NavHudCanvas", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 90; // under the debug HUD and menus
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 1f;

            markerRoot = NewRect("Markers", go.transform, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

            var map = NewRect("Minimap", go.transform, new Vector2(1f, 1f), new Vector2(-10f - minimapSize / 2f, -10f - minimapSize / 2f), Vector2.one * minimapSize);
            NewImage("Fill", map, discSprite, minimapFill, Vector2.zero, Vector2.one * minimapSize);
            NewImage("Rim", map, ringSprite, minimapRim, Vector2.zero, Vector2.one * minimapSize);
            blipRoot = NewRect("Blips", map, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            shipMarker = NewImage("Player", map, shipMarkerSprite, playerColor, Vector2.zero, new Vector2(7f, 7f)).rectTransform;
        }

        private void OnSystemLoaded(SystemData data)
        {
            foreach (var m in markers)
            {
                if (m.arrow != null) Destroy(m.arrow.gameObject);
                if (m.label != null) Destroy(m.label.gameObject);
                if (m.blip != null) Destroy(m.blip.gameObject);
            }
            markers.Clear();

            if (loader.Star != null) AddMarker(loader.Star, data.displayName, starColor, 5f, withLabel: false);
            foreach (var s in loader.Stations)
            {
                string name = s.TryGetComponent<Station>(out var st) ? st.DisplayName : s.name;
                AddMarker(s, name, stationColor, 3f, withLabel: true);
            }
            foreach (var p in loader.Planets) AddMarker(p, p.name, planetColor, 3f, withLabel: true);
        }

        private void AddMarker(Transform target, string displayName, Color color, float blipSize, bool withLabel)
        {
            var m = new Marker { target = target };
            if (target.TryGetComponent<SpriteRenderer>(out var sr) && sr.sprite != null)
                m.labelDrop = sr.sprite.bounds.extents.y;
            else
                m.labelDrop = 2f;

            if (withLabel)
            {
                m.arrow = NewImage("Arrow " + displayName, markerRoot, arrowSprite, color, Vector2.zero, new Vector2(9f, 9f)).rectTransform;
                m.label = NewRect("Label " + displayName, markerRoot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(160f, 28f));
                var nameText = NewText("Name", m.label, displayName.ToUpperInvariant(), 12, color, new Vector2(0f, 6f));
                m.halfWidth = nameText.preferredWidth * 0.5f + 4f;
                m.distance = NewText("Distance", m.label, "", 11, color, new Vector2(0f, -7f));
            }
            m.blip = NewImage("Blip " + displayName, blipRoot, dotSprite, color, Vector2.zero, Vector2.one * blipSize).rectTransform;
            markers.Add(m);
        }

        private static RectTransform NewRect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static Image NewImage(string name, Transform parent, Sprite sprite, Color color, Vector2 pos, Vector2 size)
        {
            var rt = NewRect(name, parent, new Vector2(0.5f, 0.5f), pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private Text NewText(string name, Transform parent, string text, int size, Color color, Vector2 pos)
        {
            var rt = NewRect(name, parent, new Vector2(0.5f, 0.5f), pos, new Vector2(160f, 14f));
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        // ---------- per frame ----------

        private void LateUpdate()
        {
            bool show = cam != null && player != null && ClickToStart.HasStarted && !GamePause.IsPaused
                        && (docking == null || !docking.IsDocked);
            if (canvas.enabled != show) canvas.enabled = show;
            if (!show) return;

            float scale = canvas.scaleFactor;
            Vector2 screenCentre = new Vector2(Screen.width, Screen.height) * 0.5f;
            Rect view = cam.pixelRect;
            Vector2 viewCentre = (view.center - screenCentre) / scale;     // canvas units
            Vector2 viewHalf = view.size * 0.5f / scale - Vector2.one * edgeMargin;
            Vector2 playerPos = player.position;
            float mapRadius = minimapSize * 0.5f - 4f;

            foreach (var m in markers)
            {
                if (m.target == null) continue;
                Vector2 targetPos = m.target.position;

                // Minimap: north-up, far targets pinned to the rim.
                Vector2 rel = (targetPos - playerPos) / minimapRange * mapRadius;
                if (rel.sqrMagnitude > mapRadius * mapRadius) rel = rel.normalized * mapRadius;
                m.blip.anchoredPosition = rel;

                if (m.arrow == null) continue;

                int dist = Mathf.RoundToInt(Vector2.Distance(playerPos, targetPos));
                if (dist != m.lastDistance)
                {
                    m.lastDistance = dist;
                    m.distance.text = DistanceString(dist);
                }

                Vector2 p = ((Vector2)cam.WorldToScreenPoint(targetPos) - screenCentre) / scale - viewCentre;
                bool onScreen = Mathf.Abs(p.x) <= viewHalf.x && Mathf.Abs(p.y) <= viewHalf.y;
                if (onScreen)
                {
                    if (m.arrow.gameObject.activeSelf) m.arrow.gameObject.SetActive(false);
                    Vector2 bottom = ((Vector2)cam.WorldToScreenPoint(targetPos - Vector2.up * m.labelDrop) - screenCentre) / scale;
                    m.label.anchoredPosition = new Vector2(p.x + viewCentre.x, bottom.y - 16f);
                }
                else
                {
                    if (!m.arrow.gameObject.activeSelf) m.arrow.gameObject.SetActive(true);
                    float t = Mathf.Min(
                        Mathf.Abs(p.x) > 0.001f ? viewHalf.x / Mathf.Abs(p.x) : float.MaxValue,
                        Mathf.Abs(p.y) > 0.001f ? viewHalf.y / Mathf.Abs(p.y) : float.MaxValue);
                    Vector2 edge = p * t;
                    Vector2 dir = p.normalized;
                    m.arrow.anchoredPosition = edge + viewCentre;
                    m.arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
                    m.label.anchoredPosition = edge - dir * arrowLabelGap + viewCentre;
                }
            }

            SeparateLabels(viewCentre, viewHalf + Vector2.one * edgeMargin);
            shipMarker.localRotation = Quaternion.Euler(0f, 0f, player.eulerAngles.z);
        }

        /// <summary>
        /// Labels of targets in the same direction (e.g. a station next to its planet) would sit on top of
        /// each other: push each later label toward the screen's vertical centre until it is clear.
        /// </summary>
        private void SeparateLabels(Vector2 viewCentre, Vector2 viewHalf)
        {
            placed.Clear();
            foreach (var m in markers)
            {
                if (m.label == null || m.target == null) continue;
                Vector2 pos = ClampToView(m.label.anchoredPosition, m.halfWidth, viewCentre, viewHalf);
                float step = pos.y > viewCentre.y ? -LabelHeight : LabelHeight;
                for (int tries = 0; tries < 6; tries++)
                {
                    bool overlap = false;
                    foreach (var o in placed)
                    {
                        Vector2 op = o.label.anchoredPosition;
                        if (Mathf.Abs(op.x - pos.x) < m.halfWidth + o.halfWidth && Mathf.Abs(op.y - pos.y) < LabelHeight)
                        {
                            overlap = true;
                            break;
                        }
                    }
                    if (!overlap) break;
                    pos.y += step;
                }
                m.label.anchoredPosition = ClampToView(pos, m.halfWidth, viewCentre, viewHalf);
                placed.Add(m);
            }
        }

        /// <summary>Keep a whole label inside the camera's view rect (canvas units).</summary>
        private static Vector2 ClampToView(Vector2 pos, float halfWidth, Vector2 viewCentre, Vector2 viewHalf)
        {
            float maxX = Mathf.Max(0f, viewHalf.x - halfWidth);
            float maxY = Mathf.Max(0f, viewHalf.y - LabelHeight * 0.5f);
            pos.x = viewCentre.x + Mathf.Clamp(pos.x - viewCentre.x, -maxX, maxX);
            pos.y = viewCentre.y + Mathf.Clamp(pos.y - viewCentre.y, -maxY, maxY);
            return pos;
        }

        /// <summary>Cached distance strings: no garbage while flying.</summary>
        private static string DistanceString(int d)
        {
            if (d < 0) d = 0;
            if (d >= distanceStrings.Length) return "9999+";
            return distanceStrings[d] ??= d.ToString();
        }
    }
}
