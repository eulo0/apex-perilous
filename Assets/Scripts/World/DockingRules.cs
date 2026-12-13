using UnityEngine;

namespace EliteClone.World
{
    /// <summary>Tunable docking numbers shared by every station.</summary>
    [CreateAssetMenu(fileName = "DockingRules", menuName = "EliteClone/Docking Rules")]
    public class DockingRules : ScriptableObject
    {
        [Tooltip("Max distance (units) from a station's centre to request docking with F.")]
        [Min(0f)] public float requestRange = 20f;
        [Tooltip("Max ship speed (u/s) when requesting docking.")]
        [Min(0f)] public float requestMaxSpeed = 6f;
        [Tooltip("How long (s) clearance lasts once granted.")]
        [Min(0f)] public float clearanceSeconds = 90f;
        [Tooltip("Max ship speed (u/s) inside the hangar for the landing to count.")]
        [Min(0f)] public float landingMaxSpeed = 3f;
        [Tooltip("Max angle (deg) between the ship's nose and the slot's inward direction.")]
        [Range(0f, 180f)] public float landingAlignment = 35f;
        [Tooltip("Station rotation speed (deg/s).")]
        public float stationSpin = 8f;
        [Tooltip("Speed (u/s) the ship is pushed out of the slot on undock.")]
        [Min(0f)] public float launchSpeed = 5f;
        [Tooltip("Seconds after undocking with Flight Assist and pilot input held off, so the ship clears the slot.")]
        [Min(0f)] public float launchSeconds = 1f;
    }
}
