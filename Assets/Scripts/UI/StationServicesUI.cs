using EliteClone.Economy;
using EliteClone.Ship;
using UnityEngine;
using UnityEngine.UI;

namespace EliteClone.UI
{
    /// <summary>Wires the station menu's Refuel/Repair buttons to StationServices and shows credits, fuel and hull.</summary>
    [RequireComponent(typeof(StationMenu))]
    public class StationServicesUI : MonoBehaviour
    {
        [SerializeField] private Text statusText;
        [SerializeField] private Wallet wallet;
        [SerializeField] private Fuel fuel;
        [SerializeField] private Health health;

        private StationMenu menu;
        private Text refuelLabel;
        private Text repairLabel;

        private void Awake()
        {
            menu = GetComponent<StationMenu>();
            var player = FindAnyObjectByType<PlayerShipInput>();
            if (player != null)
            {
                if (wallet == null) wallet = player.GetComponent<Wallet>();
                if (fuel == null) fuel = player.GetComponent<Fuel>();
                if (health == null) health = player.GetComponent<Health>();
            }
            refuelLabel = menu.RefuelButton.GetComponentInChildren<Text>();
            repairLabel = menu.RepairButton.GetComponentInChildren<Text>();
            menu.RefuelButton.onClick.AddListener(Refuel);
            menu.RepairButton.onClick.AddListener(Repair);
            menu.Opened += _ => Refresh();
        }

        private void Refuel()
        {
            int cost = StationServices.Refuel(fuel, wallet, wallet.Rules, out float added);
            if (added > 0f) menu.SetInfo($"Refuelled {added:0} units for {cost} CR.");
            else menu.SetInfo(fuel.Missing <= 0f ? "Tank is already full." : "Not enough credits.");
            Refresh();
        }

        private void Repair()
        {
            int cost = StationServices.Repair(health, wallet, wallet.Rules, out float repaired);
            if (repaired > 0f) menu.SetInfo($"Repaired {repaired:0} hull for {cost} CR.");
            else menu.SetInfo(health.MissingHull <= 0f ? "Hull is already at 100%." : "Not enough credits.");
            Refresh();
        }

        private void Refresh()
        {
            var rules = wallet.Rules;
            int refuelCost = StationServices.RefuelCost(fuel, rules);
            int repairCost = StationServices.RepairCost(health, rules);
            refuelLabel.text = fuel.Missing <= 0f ? "1   REFUEL   (FULL)" : $"1   REFUEL   {refuelCost} CR";
            repairLabel.text = health.MissingHull <= 0f ? "2   REPAIR   (100%)" : $"2   REPAIR   {repairCost} CR";
            statusText.text = $"CREDITS {wallet.Credits}     FUEL {fuel.Current:0}/{fuel.Capacity:0}     HULL {health.Hull:0}/{health.MaxHull:0}";
        }
    }
}
