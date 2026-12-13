using EliteClone.Ship;
using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>Pricing and transactions for station services (refuel, repair). No UI here.</summary>
    public static class StationServices
    {
        public static int RefuelCost(Fuel fuel, EconomyRules rules) => Mathf.CeilToInt(fuel.Missing * rules.fuelPrice);
        public static int RepairCost(Health health, EconomyRules rules) => Mathf.CeilToInt(health.MissingHull * rules.repairPrice);

        /// <summary>Fill the tank, or as much as the player can afford. Returns credits spent.</summary>
        public static int Refuel(Fuel fuel, Wallet wallet, EconomyRules rules, out float fuelAdded)
        {
            fuelAdded = 0f;
            if (fuel.Missing <= 0f || rules.fuelPrice <= 0f) return 0;
            float affordable = wallet.Credits / rules.fuelPrice;
            float amount = Mathf.Min(fuel.Missing, affordable);
            int cost = Mathf.Min(wallet.Credits, Mathf.CeilToInt(amount * rules.fuelPrice));
            if (amount <= 0f || !wallet.TrySpend(cost)) return 0;
            fuelAdded = fuel.Add(amount);
            return cost;
        }

        /// <summary>Repair the hull fully, or as much as the player can afford. Returns credits spent.</summary>
        public static int Repair(Health health, Wallet wallet, EconomyRules rules, out float hullRepaired)
        {
            hullRepaired = 0f;
            if (health.MissingHull <= 0f || rules.repairPrice <= 0f) return 0;
            float affordable = wallet.Credits / rules.repairPrice;
            float amount = Mathf.Min(health.MissingHull, affordable);
            int cost = Mathf.Min(wallet.Credits, Mathf.CeilToInt(amount * rules.repairPrice));
            if (amount <= 0f || !wallet.TrySpend(cost)) return 0;
            hullRepaired = health.Repair(amount);
            return cost;
        }
    }
}
