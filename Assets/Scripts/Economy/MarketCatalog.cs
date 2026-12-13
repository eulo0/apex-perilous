using System.Collections.Generic;
using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>Every commodity in the game, the per-type profiles, and the market's buy/sell spread.</summary>
    [CreateAssetMenu(fileName = "MarketCatalog", menuName = "EliteClone/Market Catalog")]
    public class MarketCatalog : ScriptableObject
    {
        public List<CommodityData> commodities = new List<CommodityData>();
        public List<StationTypeProfile> profiles = new List<StationTypeProfile>();
        [Tooltip("Gap between what a station charges and what it pays, as a fraction of the price (0.1 = ±5%).")]
        [Range(0f, 0.5f)] public float spread = 0.1f;

        public StationTypeProfile ProfileFor(StationType type)
        {
            foreach (var p in profiles)
                if (p != null && p.type == type) return p;
            return null;
        }

        public CommodityData FindById(string id)
        {
            foreach (var c in commodities)
                if (c != null && c.id == id) return c;
            return null;
        }
    }
}
