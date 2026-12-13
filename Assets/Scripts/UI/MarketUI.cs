using System.Collections.Generic;
using System.Globalization;
using EliteClone.Economy;
using EliteClone.Ship;
using EliteClone.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>
    /// Commodity market screen, opened from the station menu. One row per commodity with buy/sell price,
    /// tons in the hold, average paid and profit per ton if sold here. Pick a row, set a quantity, buy or sell.
    /// Mouse, or ↑/↓ row, ←/→ quantity, B buy, S sell, Esc back. Built in code on start.
    /// </summary>
    [RequireComponent(typeof(StationMenu))]
    public class MarketUI : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;
        [SerializeField] private Cargo cargo;

        // Resurrect 64
        private static readonly Color Frame = new Color32(0x0b, 0x8a, 0x8f, 0xff);
        private static readonly Color Background = new Color32(0x2e, 0x22, 0x2f, 0xff);
        private static readonly Color RowSelected = new Color32(0x0b, 0x5e, 0x65, 0xff);
        private static readonly Color TextMain = new Color32(0x8f, 0xf8, 0xe2, 0xff);
        private static readonly Color TextDim = new Color32(0x0e, 0xaf, 0x9b, 0xff);
        private static readonly Color TextHeader = new Color32(0x8f, 0xd3, 0xff, 0xff);
        private static readonly Color Good = new Color32(0x1e, 0xbc, 0x73, 0xff);
        private static readonly Color Bad = new Color32(0xe8, 0x3b, 0x3b, 0xff);
        private static readonly Color ButtonNormal = new Color32(0x0b, 0x5e, 0x65, 0xff);
        private static readonly Color ButtonHover = new Color32(0x0b, 0x8a, 0x8f, 0xff);
        private static readonly Color ButtonPress = new Color32(0x0e, 0xaf, 0x9b, 0xff);
        private static readonly Color ButtonDisabled = new Color32(0x3e, 0x35, 0x46, 0xff);

        private static readonly float[] ColumnX = { -280f, -95f, -25f, 45f, 115f, 205f };
        private static readonly string[] ColumnNames = { "COMMODITY", "BUY", "SELL", "HOLD", "PAID", "PROFIT/T" };
        private const float RowTop = 92f;
        private const float RowStep = 28f;

        private class Row
        {
            public CommodityData commodity;
            public Image background;
            public Text[] cells;
        }

        private StationMenu menu;
        private StationMarket market;
        private Font font;
        private GameObject panel;
        private Text title, subtitle, qtyText, preview, message, footer;
        private Button buyButton, sellButton;
        private Text buyLabel, sellLabel;
        private readonly List<Row> rows = new List<Row>();
        private int selected;
        private int quantity = 1;

        public bool IsOpen => panel != null && panel.activeSelf;

        private void Awake()
        {
            menu = GetComponent<StationMenu>();
            var player = FindAnyObjectByType<PlayerShipInput>();
            if (player != null)
            {
                if (wallet == null) wallet = player.GetComponent<Wallet>();
                if (cargo == null) cargo = player.GetComponent<Cargo>();
            }
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Build();
            panel.SetActive(false);
            menu.MarketRequested += Open;
        }

        private void OnDestroy()
        {
            if (menu != null) menu.MarketRequested -= Open;
        }

        // ---------- open / close ----------

        private void Open(StationMenu from)
        {
            var station = from.CurrentStation;
            market = station != null ? station.GetComponent<StationMarket>() : null;
            if (market == null)
            {
                from.SetInfo("This station has no market.");
                return;
            }
            title.text = station.DisplayName.ToUpperInvariant() + "  MARKET";
            subtitle.text = TypeName(market.Type) + " ECONOMY   ·   green = good deal here";
            BuildRows();
            message.text = "";
            Select(0);
            menu.SetSubscreen(true);
            panel.SetActive(true);
        }

        private void Close()
        {
            panel.SetActive(false);
            menu.SetSubscreen(false);
        }

        // ---------- input ----------

        private void Update()
        {
            if (!IsOpen) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame) Close();
            else if (kb.upArrowKey.wasPressedThisFrame) Select((selected + rows.Count - 1) % rows.Count);
            else if (kb.downArrowKey.wasPressedThisFrame) Select((selected + 1) % rows.Count);
            else if (kb.leftArrowKey.wasPressedThisFrame) ChangeQuantity(-1);
            else if (kb.rightArrowKey.wasPressedThisFrame) ChangeQuantity(1);
            else if (kb.bKey.wasPressedThisFrame) Buy();
            else if (kb.sKey.wasPressedThisFrame) Sell();
        }

        private void Select(int index)
        {
            if (rows.Count == 0) return;
            selected = Mathf.Clamp(index, 0, rows.Count - 1);
            var c = rows[selected].commodity;
            int held = cargo.Quantity(c);
            // Holding some: default to selling it all. Otherwise: as much as you can buy.
            quantity = Mathf.Max(1, held > 0 ? held : Trade.MaxBuy(market, cargo, wallet, c));
            Refresh();
        }

        private void ChangeQuantity(int delta)
        {
            int cap = Mathf.Max(1, cargo.Capacity);
            quantity = Mathf.Clamp(quantity + delta, 1, cap);
            Refresh();
        }

        private void SetMax()
        {
            var c = rows[selected].commodity;
            quantity = Mathf.Max(1, Mathf.Max(Trade.MaxBuy(market, cargo, wallet, c), cargo.Quantity(c)));
            Refresh();
        }

        // ---------- trading ----------

        private int BuyAmount(CommodityData c) => Mathf.Min(quantity, Trade.MaxBuy(market, cargo, wallet, c));
        private int SellAmount(CommodityData c) => Mathf.Min(quantity, cargo.Quantity(c));

        private void Buy()
        {
            var c = rows[selected].commodity;
            int amount = BuyAmount(c);
            if (amount <= 0)
            {
                message.text = cargo.Free <= 0 ? "Cargo hold is full." : "Not enough credits.";
                message.color = Bad;
                return;
            }
            if (Trade.Buy(market, cargo, wallet, c, amount, out int cost) == Trade.Result.Ok)
            {
                message.text = $"Bought {amount} t {c.displayName} for {Cr(cost)}.";
                message.color = TextMain;
            }
            Refresh();
        }

        private void Sell()
        {
            var c = rows[selected].commodity;
            int amount = SellAmount(c);
            if (amount <= 0)
            {
                message.text = $"You have no {c.displayName}.";
                message.color = Bad;
                return;
            }
            if (Trade.Sell(market, cargo, wallet, c, amount, out int income, out int profit) == Trade.Result.Ok)
            {
                message.text = $"Sold {amount} t {c.displayName} for {Cr(income)}  ({Signed(profit)} CR profit).";
                message.color = profit >= 0 ? Good : Bad;
            }
            quantity = Mathf.Max(1, quantity);
            Refresh();
        }

        // ---------- display ----------

        private void Refresh()
        {
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var c = r.commodity;
                int buy = market.BuyPrice(c), sell = market.SellPrice(c), held = cargo.Quantity(c);
                r.background.color = i == selected ? RowSelected : Background;
                r.cells[1].text = buy.ToString(CultureInfo.InvariantCulture);
                r.cells[1].color = market.Produces(c) ? Good : TextMain;
                r.cells[2].text = sell.ToString(CultureInfo.InvariantCulture);
                r.cells[2].color = market.Demands(c) ? Good : TextMain;
                r.cells[3].text = held > 0 ? held + " t" : "-";
                if (held > 0)
                {
                    float paid = cargo.AveragePaid(c);
                    int perTon = Mathf.RoundToInt(sell - paid);
                    r.cells[4].text = Mathf.RoundToInt(paid).ToString(CultureInfo.InvariantCulture);
                    r.cells[5].text = Signed(perTon);
                    r.cells[5].color = perTon >= 0 ? Good : Bad;
                }
                else
                {
                    r.cells[4].text = "-";
                    r.cells[5].text = "-";
                    r.cells[5].color = TextMain;
                }
            }

            var sel = rows[selected].commodity;
            int buyAmount = BuyAmount(sel), sellAmount = SellAmount(sel);
            qtyText.text = $"QTY  {quantity}";
            buyLabel.text = buyAmount > 0
                ? $"[B] BUY {buyAmount} t  ·  {Cr(buyAmount * market.BuyPrice(sel))}"
                : (cargo.Free <= 0 ? "[B] BUY  ·  HOLD FULL" : "[B] BUY  ·  NO CREDITS");
            buyButton.interactable = buyAmount > 0;
            sellLabel.text = sellAmount > 0
                ? $"[S] SELL {sellAmount} t  ·  {Cr(sellAmount * market.SellPrice(sel))}"
                : "[S] SELL  ·  NONE IN HOLD";
            sellButton.interactable = sellAmount > 0;

            preview.text = PreviewText(sel, sellAmount);
            footer.text = $"CREDITS {Cr(wallet.Credits)}        CARGO {cargo.Used} / {cargo.Capacity} t";
        }

        /// <summary>Selling: what those tons cost and the profit. Buying: where it sells best in this system.</summary>
        private string PreviewText(CommodityData c, int sellAmount)
        {
            if (sellAmount > 0)
            {
                int paid = Mathf.RoundToInt(cargo.AveragePaid(c) * sellAmount);
                int income = sellAmount * market.SellPrice(c);
                int profit = income - paid;
                int pct = paid > 0 ? Mathf.RoundToInt(100f * profit / paid) : 0;
                return $"Sell {sellAmount} t here: paid {Cr(paid)}, get {Cr(income)}  →  {Signed(profit)} CR ({Signed(pct)}%)";
            }

            Station best = null;
            int bestPrice = 0;
            foreach (var s in Station.Active)
            {
                if (s == menu.CurrentStation || !s.TryGetComponent<StationMarket>(out var other)) continue;
                int p = other.SellPrice(c);
                if (p > bestPrice) { bestPrice = p; best = s; }
            }
            if (best == null) return "";
            int buy = market.BuyPrice(c);
            int margin = Mathf.RoundToInt(100f * (bestPrice - buy) / buy);
            return $"Best sale in system: {best.DisplayName} pays {bestPrice} CR/t  ({Signed(margin)}% on {buy})";
        }

        private static string Cr(int credits) => credits.ToString("N0", CultureInfo.InvariantCulture) + " CR";
        private static string Signed(int v) => v >= 0 ? "+" + v : v.ToString(CultureInfo.InvariantCulture);

        private static string TypeName(StationType t) => t == StationType.HighTech ? "HIGH-TECH" : t.ToString().ToUpperInvariant();

        // ---------- building ----------

        private void Build()
        {
            var frame = NewRect("MarketPanel", transform, Vector2.zero, new Vector2(640f, 430f));
            frame.gameObject.AddComponent<Image>().color = Frame;
            panel = frame.gameObject;
            var inner = NewRect("Inner", frame, Vector2.zero, new Vector2(632f, 422f));
            inner.gameObject.AddComponent<Image>().color = Background;

            title = NewText(inner, "MARKET", 22, TextMain, TextAnchor.MiddleCenter, new Vector2(0f, 184f), new Vector2(600f, 30f));
            subtitle = NewText(inner, "", 12, TextDim, TextAnchor.MiddleCenter, new Vector2(0f, 160f), new Vector2(600f, 18f));
            for (int i = 0; i < ColumnNames.Length; i++)
                NewText(inner, ColumnNames[i], 12, TextHeader, i == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                    new Vector2(ColumnX[i] + (i == 0 ? 60f : 0f), 122f), new Vector2(i == 0 ? 130f : 70f, 18f));

            var rowRoot = NewRect("Rows", inner, Vector2.zero, Vector2.zero);
            rowRoot.gameObject.name = "Rows";

            var qtyMinus = NewButton(inner, "-", new Vector2(-200f, -78f), new Vector2(34f, 28f), () => ChangeQuantity(-1));
            qtyText = NewText(inner, "QTY 1", 16, TextMain, TextAnchor.MiddleCenter, new Vector2(-130f, -78f), new Vector2(100f, 28f));
            NewButton(inner, "+", new Vector2(-60f, -78f), new Vector2(34f, 28f), () => ChangeQuantity(1));
            NewButton(inner, "MAX", new Vector2(10f, -78f), new Vector2(70f, 28f), SetMax);
            NewText(inner, "←/→ quantity   ↑/↓ commodity", 11, TextDim, TextAnchor.MiddleLeft, new Vector2(170f, -78f), new Vector2(220f, 18f));
            qtyMinus.name = "QtyMinus";

            buyButton = NewButton(inner, "[B] BUY", new Vector2(-150f, -118f), new Vector2(280f, 32f), Buy);
            buyButton.name = "Buy";
            buyLabel = buyButton.GetComponentInChildren<Text>();
            sellButton = NewButton(inner, "[S] SELL", new Vector2(150f, -118f), new Vector2(280f, 32f), Sell);
            sellButton.name = "Sell";
            sellLabel = sellButton.GetComponentInChildren<Text>();

            preview = NewText(inner, "", 13, TextHeader, TextAnchor.MiddleCenter, new Vector2(0f, -148f), new Vector2(600f, 18f));
            message = NewText(inner, "", 13, TextMain, TextAnchor.MiddleCenter, new Vector2(0f, -168f), new Vector2(600f, 18f));
            footer = NewText(inner, "", 14, TextMain, TextAnchor.MiddleLeft, new Vector2(-80f, -194f), new Vector2(440f, 20f));
            var back = NewButton(inner, "[ESC] BACK", new Vector2(240f, -194f), new Vector2(120f, 26f), Close);
            back.name = "Back";
        }

        private void BuildRows()
        {
            foreach (var r in rows) Destroy(r.background.gameObject);
            rows.Clear();
            var root = panel.transform.Find("Inner/Rows");
            for (int i = 0; i < market.Commodities.Count; i++)
            {
                var c = market.Commodities[i];
                var rt = NewRect("Row " + c.displayName, root, new Vector2(0f, RowTop - i * RowStep), new Vector2(600f, RowStep - 2f));
                var img = rt.gameObject.AddComponent<Image>();
                img.color = Background;
                var button = rt.gameObject.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                int index = i;
                button.onClick.AddListener(() => Select(index));

                var row = new Row { commodity = c, background = img, cells = new Text[ColumnX.Length] };
                for (int col = 0; col < ColumnX.Length; col++)
                {
                    bool first = col == 0;
                    row.cells[col] = NewText(rt, first ? c.displayName.ToUpperInvariant() : "-", 15, TextMain,
                        first ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter,
                        new Vector2(ColumnX[col] + (first ? 60f : 0f), 0f), new Vector2(first ? 130f : 70f, RowStep - 2f));
                }
                rows.Add(row);
            }
        }

        private static RectTransform NewRect(string name, Transform parent, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private Text NewText(Transform parent, string text, int size, Color color, TextAnchor anchor, Vector2 pos, Vector2 box)
        {
            var rt = NewRect("Text", parent, pos, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            t.text = text;
            return t;
        }

        private Button NewButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var rt = NewRect("Button", parent, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = Color.white;
            var b = rt.gameObject.AddComponent<Button>();
            var cb = b.colors;
            cb.normalColor = ButtonNormal;
            cb.highlightedColor = ButtonHover;
            cb.selectedColor = ButtonNormal;
            cb.pressedColor = ButtonPress;
            cb.disabledColor = ButtonDisabled;
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0f;
            b.colors = cb;
            b.onClick.AddListener(onClick);
            NewText(rt, label, 14, TextMain, TextAnchor.MiddleCenter, Vector2.zero, size);
            return b;
        }
    }
}
