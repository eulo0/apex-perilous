using EliteClone.Core;
using EliteClone.Ship;
using EliteClone.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>
    /// Station services panel shown while docked (game paused behind it):
    /// Refuel, Repair, Market, Upgrades, Undock. Mouse, or keys 1-5, or F to undock.
    /// </summary>
    public class StationMenu : MonoBehaviour
    {
        [SerializeField] private ShipDocking docking;
        [SerializeField] private GameObject panel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text infoText;
        [SerializeField] private Button refuelButton;
        [SerializeField] private Button repairButton;
        [SerializeField] private Button marketButton;
        [SerializeField] private Button upgradesButton;
        [SerializeField] private Button undockButton;

        private PlayerShipInput playerInput;
        private Station station;

        private bool open;
        private bool subscreenOpen;

        /// <summary>True from docking until undock, including while a sub-screen (market) is up.</summary>
        public bool IsOpen => open;
        public Station CurrentStation => station;

        /// <summary>Market button pressed. A market screen subscribes; without one a placeholder shows.</summary>
        public event System.Action<StationMenu> MarketRequested;

        /// <summary>Raised when the menu opens; services (refuel, repair) hook their buttons here.</summary>
        public event System.Action<StationMenu> Opened;

        public Button RefuelButton => refuelButton;
        public Button RepairButton => repairButton;

        private void Awake()
        {
            if (docking == null) docking = FindAnyObjectByType<PlayerShipInput>()?.GetComponent<ShipDocking>();
            if (docking != null) playerInput = docking.GetComponent<PlayerShipInput>();

            marketButton.onClick.AddListener(() =>
            {
                if (MarketRequested != null) MarketRequested(this);
                else SetInfo("MARKET: not available.");
            });
            upgradesButton.onClick.AddListener(() => SetInfo("UPGRADES: the shipyard opens on Day 6."));
            undockButton.onClick.AddListener(Undock);
            panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (docking == null) return;
            docking.Docked += Open;
        }

        private void OnDisable()
        {
            if (docking == null) return;
            docking.Docked -= Open;
        }

        private void Open(Station at)
        {
            station = at;
            titleText.text = at.DisplayName.ToUpperInvariant();
            SetInfo("Docked. Choose a service.");
            open = true;
            subscreenOpen = false;
            panel.SetActive(true);
            GamePause.Request(this);
            Opened?.Invoke(this);
        }

        public void SetInfo(string text) => infoText.text = text;

        /// <summary>Hide the services panel while a sub-screen (market, upgrades) is shown, and show it again after.</summary>
        public void SetSubscreen(bool shown)
        {
            if (!open) return;
            subscreenOpen = shown;
            panel.SetActive(!shown);
            if (!shown) Opened?.Invoke(this); // refresh prices/status after trading
        }

        private void Undock()
        {
            if (!open) return;
            open = false;
            subscreenOpen = false;
            panel.SetActive(false);
            GamePause.Release(this);
            docking.Undock();
            station = null;
        }

        private void Update()
        {
            if (!open || subscreenOpen) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.digit1Key.wasPressedThisFrame) Press(refuelButton);
            else if (kb.digit2Key.wasPressedThisFrame) Press(repairButton);
            else if (kb.digit3Key.wasPressedThisFrame) Press(marketButton);
            else if (kb.digit4Key.wasPressedThisFrame) Press(upgradesButton);
            else if (kb.digit5Key.wasPressedThisFrame) Press(undockButton);
            else if (playerInput != null && playerInput.Controls.Flight.Interact.WasPressedThisFrame()) Press(undockButton);
        }

        private static void Press(Button b)
        {
            if (b != null && b.interactable) b.onClick.Invoke();
        }

        private void OnDestroy() => GamePause.Release(this);
    }
}
