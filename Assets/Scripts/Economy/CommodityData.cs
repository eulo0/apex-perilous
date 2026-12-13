using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>A tradeable good. 1 unit = 1 ton of cargo.</summary>
    [CreateAssetMenu(fileName = "Commodity", menuName = "EliteClone/Commodity")]
    public class CommodityData : ScriptableObject
    {
        [Tooltip("Stable id used by saves. Never change it after release.")]
        public string id = "commodity";
        public string displayName = "Commodity";
        [Tooltip("Galactic average price in credits per ton; stations scale it by their type.")]
        [Min(1)] public int basePrice = 50;
    }
}
