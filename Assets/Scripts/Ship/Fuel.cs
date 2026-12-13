using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Fuel tank. Burns in proportion to how hard the thrusters actually fire (pilot, Flight Assist
    /// and boost all count). Empty tank = engines drop to ShipData.emptyTankThrust. Jumps spend fuel too.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class Fuel : MonoBehaviour
    {
        private ShipThrusters thrusters;
        private bool initialised;

        public float Current { get; private set; }
        public float Capacity => thrusters.Data != null ? thrusters.Data.fuelCapacity : 0f;
        public float Missing => Mathf.Max(0f, Capacity - Current);
        public bool IsEmpty => Current <= 0f;

        private void Awake() => thrusters = GetComponent<ShipThrusters>();

        private void Start()
        {
            if (!initialised) Set(Capacity);
        }

        private void FixedUpdate()
        {
            var data = thrusters.Data;
            if (data == null) return;

            Vector2 cmd = thrusters.AppliedCommand;
            float effort = Mathf.Abs(cmd.x) + Mathf.Abs(cmd.y);
            if (effort > 0f && Current > 0f)
                Current = Mathf.Max(0f, Current - effort * data.fuelPerSecond * thrusters.ThrustMultiplier * Time.fixedDeltaTime);

            thrusters.PowerLimit = IsEmpty ? data.emptyTankThrust : 1f;
        }

        /// <summary>Add fuel (refuel); returns how much actually went in.</summary>
        public float Add(float amount)
        {
            float before = Current;
            Current = Mathf.Clamp(Current + Mathf.Max(0f, amount), 0f, Capacity);
            return Current - before;
        }

        /// <summary>Spend fuel for something like a jump; false (and nothing spent) if not enough.</summary>
        public bool TrySpend(float amount)
        {
            if (amount > Current) return false;
            Current -= amount;
            return true;
        }

        /// <summary>Set the level directly (save/load).</summary>
        public void Set(float amount)
        {
            Current = Mathf.Clamp(amount, 0f, Capacity);
            initialised = true;
        }
    }
}
