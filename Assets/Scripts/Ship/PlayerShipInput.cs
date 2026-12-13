using EliteClone.Core;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// The player's "brain": reads Controls and drives ShipThrusters. Mouse aim turns the ship toward
    /// the cursor; a gamepad right stick takes over while it's pushed, and releasing it means no turn input.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class PlayerShipInput : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [Tooltip("Right-stick magnitude needed to count as aiming.")]
        [SerializeField, Range(0f, 1f)] private float stickDeadzone = 0.35f;

        private ShipThrusters thrusters;
        private FlightAssist flightAssist;
        private ShipBoost boost;
        private ShipDocking docking;
        private Controls controls;
        private bool stickMode;
        private Vector2 lastPointer;

        public Controls Controls => controls;

        private void Awake()
        {
            thrusters = GetComponent<ShipThrusters>();
            flightAssist = GetComponent<FlightAssist>();
            boost = GetComponent<ShipBoost>();
            docking = GetComponent<ShipDocking>();
            controls = new Controls();
            if (aimCamera == null) aimCamera = Camera.main;
        }

        private void OnEnable() => controls.Flight.Enable();
        private void OnDisable() => controls.Flight.Disable();
        private void OnDestroy() => controls.Dispose();

        private void Update()
        {
            if (!ClickToStart.HasStarted || (docking != null && (docking.IsDocked || docking.IsLaunching)))
            {
                thrusters.SetThrottle(0f, 0f);
                thrusters.ClearAim();
                return;
            }

            var flight = controls.Flight;
            if (docking != null && flight.Interact.WasPressedThisFrame()) docking.RequestDocking();
            if (flightAssist != null && flight.FlightAssist.WasPressedThisFrame()) flightAssist.Toggle();
            if (boost != null && flight.Boost.WasPressedThisFrame()) boost.TryBoost();
            thrusters.SetThrottle(flight.Thrust.ReadValue<float>(), flight.Strafe.ReadValue<float>());

            Vector2 stick = flight.AimStick.ReadValue<Vector2>();
            Vector2 pointer = flight.AimPoint.ReadValue<Vector2>();

            if (stick.magnitude >= stickDeadzone) stickMode = true;
            else if ((pointer - lastPointer).sqrMagnitude > 4f) stickMode = false;
            lastPointer = pointer;

            if (stickMode)
            {
                if (stick.magnitude >= stickDeadzone) thrusters.SetAimDirection(stick);
                else thrusters.ClearAim();
            }
            else if (aimCamera != null)
            {
                Vector3 world = aimCamera.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, -aimCamera.transform.position.z));
                thrusters.AimAt(world);
            }
        }
    }
}
