using EliteClone.Ship;
using UnityEngine;

namespace EliteClone.World
{
    /// <summary>
    /// Trigger inside a station's hangar. A ship that is inside, cleared, slow and nose-in lands.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class DockingBay : MonoBehaviour
    {
        [SerializeField] private Station station;

        private void Reset() => station = GetComponentInParent<Station>();

        private void OnTriggerStay2D(Collider2D other)
        {
            var docking = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<ShipDocking>() : null;
            if (docking == null || docking.IsDocked) return;
            docking.ReportInHangar(station);
        }
    }
}
