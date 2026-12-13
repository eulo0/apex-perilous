using System;
using System.Collections.Generic;
using EliteClone.Economy;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Cargo hold: tons per commodity plus what was paid for them (for the average-price and profit preview).
    /// Capacity = ShipData.cargoCapacity + BonusCapacity (upgrades).
    /// </summary>
    [RequireComponent(typeof(ShipBody))]
    public class Cargo : MonoBehaviour
    {
        public class Lot
        {
            public int quantity;
            public int totalPaid;
            public float AveragePaid => quantity > 0 ? (float)totalPaid / quantity : 0f;
        }

        private ShipBody ship;
        private readonly Dictionary<CommodityData, Lot> hold = new Dictionary<CommodityData, Lot>();

        public int BonusCapacity { get; set; }
        public int Capacity => (ship.Data != null ? ship.Data.cargoCapacity : 0) + BonusCapacity;
        public int Used { get; private set; }
        public int Free => Mathf.Max(0, Capacity - Used);
        public IReadOnlyDictionary<CommodityData, Lot> Contents => hold;

        public event Action Changed;

        private void Awake() => ship = GetComponent<ShipBody>();

        public int Quantity(CommodityData c) => hold.TryGetValue(c, out var lot) ? lot.quantity : 0;
        public float AveragePaid(CommodityData c) => hold.TryGetValue(c, out var lot) ? lot.AveragePaid : 0f;

        /// <summary>Load <paramref name="quantity"/> tons that cost <paramref name="totalPaid"/>. False if they don't fit.</summary>
        public bool Add(CommodityData c, int quantity, int totalPaid)
        {
            if (c == null || quantity <= 0 || quantity > Free) return false;
            if (!hold.TryGetValue(c, out var lot)) hold[c] = lot = new Lot();
            lot.quantity += quantity;
            lot.totalPaid += Mathf.Max(0, totalPaid);
            Used += quantity;
            Changed?.Invoke();
            return true;
        }

        /// <summary>Unload tons. Returns what they had cost (proportional share of totalPaid). -1 if not enough.</summary>
        public int Remove(CommodityData c, int quantity)
        {
            if (c == null || quantity <= 0 || !hold.TryGetValue(c, out var lot) || lot.quantity < quantity) return -1;
            int costShare = Mathf.RoundToInt(lot.totalPaid * (quantity / (float)lot.quantity));
            lot.quantity -= quantity;
            lot.totalPaid -= costShare;
            if (lot.quantity == 0) hold.Remove(c);
            Used -= quantity;
            Changed?.Invoke();
            return costShare;
        }

        /// <summary>Empty the hold (death, new game).</summary>
        public void Clear()
        {
            hold.Clear();
            Used = 0;
            Changed?.Invoke();
        }
    }
}
