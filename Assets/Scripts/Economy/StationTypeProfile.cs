using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>
    /// Supply/demand for one station type: a price multiplier per commodity.
    /// Below 1 = the station produces it (cheap to buy). Above 1 = it needs it (pays well).
    /// </summary>
    [CreateAssetMenu(fileName = "StationTypeProfile", menuName = "EliteClone/Station Type Profile")]
    public class StationTypeProfile : ScriptableObject
    {
        [Serializable]
        public class Entry
        {
            public CommodityData commodity;
            [Range(0.2f, 3f)] public float priceMultiplier = 1f;
        }

        public StationType type;
        public List<Entry> entries = new List<Entry>();

        public float MultiplierFor(CommodityData commodity)
        {
            foreach (var e in entries)
                if (e.commodity == commodity) return e.priceMultiplier;
            return 1f;
        }
    }
}
