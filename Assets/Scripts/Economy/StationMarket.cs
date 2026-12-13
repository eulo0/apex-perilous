using System.Collections.Generic;
using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>A station's commodity market. Prices come from the base price × the station type's multiplier, ± half the spread.</summary>
    public class StationMarket : MonoBehaviour
    {
        [SerializeField] private MarketCatalog catalog;
        [SerializeField] private StationType type = StationType.Agricultural;

        private StationTypeProfile profile;

        public StationType Type => type;
        public IReadOnlyList<CommodityData> Commodities => catalog.commodities;

        public void Init(StationType stationType)
        {
            type = stationType;
            profile = catalog != null ? catalog.ProfileFor(type) : null;
        }

        private void Awake()
        {
            if (profile == null) Init(type);
        }

        public float Multiplier(CommodityData c) => profile != null ? profile.MultiplierFor(c) : 1f;

        /// <summary>What the player pays the station per ton.</summary>
        public int BuyPrice(CommodityData c) =>
            Mathf.Max(1, Mathf.CeilToInt(c.basePrice * Multiplier(c) * (1f + catalog.spread * 0.5f)));

        /// <summary>What the station pays the player per ton.</summary>
        public int SellPrice(CommodityData c) =>
            Mathf.Max(1, Mathf.FloorToInt(c.basePrice * Multiplier(c) * (1f - catalog.spread * 0.5f)));

        /// <summary>The station produces this (cheap here).</summary>
        public bool Produces(CommodityData c) => Multiplier(c) < 0.95f;
        /// <summary>The station wants this (pays well here).</summary>
        public bool Demands(CommodityData c) => Multiplier(c) > 1.05f;
    }
}
