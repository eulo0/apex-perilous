using UnityEngine;

namespace EliteClone.Economy
{
    /// <summary>Global economy numbers: starting money and station service prices.</summary>
    [CreateAssetMenu(fileName = "EconomyRules", menuName = "EliteClone/Economy Rules")]
    public class EconomyRules : ScriptableObject
    {
        [Min(0)] public int startingCredits = 1000;
        [Tooltip("Credits per unit of fuel.")]
        [Min(0f)] public float fuelPrice = 3f;
        [Tooltip("Credits per point of hull repaired.")]
        [Min(0f)] public float repairPrice = 4f;
    }
}
