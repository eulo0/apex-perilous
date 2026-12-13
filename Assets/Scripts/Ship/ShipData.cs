using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Tunable flight numbers for one ship type. Shared by the player and pirates.
    /// Distances are world units (1 unit = 32 px), forces are Newtons on a Rigidbody2D.
    /// </summary>
    [CreateAssetMenu(fileName = "NewShipData", menuName = "EliteClone/Ship Data")]
    public class ShipData : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "Ship";
        public Sprite sprite;

        [Header("Body")]
        [Min(0.01f)] public float mass = 1f;

        [Header("Thrust (N)")]
        [Min(0f)] public float mainThrust = 12f;
        [Min(0f)] public float reverseThrust = 6f;
        [Min(0f)] public float strafeThrust = 6f;

        [Header("Rotation")]
        [Tooltip("Degrees per second.")]
        [Min(0f)] public float maxTurnRate = 270f;
        [Tooltip("Degrees per second squared.")]
        [Min(0f)] public float angularAccel = 900f;

        [Header("Speed")]
        [Tooltip("Units per second. Flight Assist caps speed here (boost raises the cap).")]
        [Min(0f)] public float maxSpeed = 10f;

        [Header("Boost")]
        [Min(1f)] public float boostMultiplier = 2f;
        [Tooltip("Seconds.")]
        [Min(0f)] public float boostDuration = 1.5f;
        [Tooltip("Seconds after boost ends before it can be used again.")]
        [Min(0f)] public float boostCooldown = 4f;
    }
}
