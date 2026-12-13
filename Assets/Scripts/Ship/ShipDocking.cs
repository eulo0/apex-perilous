using System;
using EliteClone.World;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Ship side of docking: requests clearance from the nearest station, lands when the hangar
    /// conditions are met, and holds the ship on the dock point while docked.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class ShipDocking : MonoBehaviour
    {
        private ShipThrusters thrusters;
        private FlightAssist flightAssist;
        private float nextHangarHint;
        private float launchUntil = -1f;

        public bool IsDocked => DockedAt != null;
        public Station DockedAt { get; private set; }

        public event Action<Station> Docked;
        public event Action<Station> Undocked;
        /// <summary>Player-facing status text ("Docking granted", "Too fast"...).</summary>
        public event Action<string> Message;

        private void Awake()
        {
            thrusters = GetComponent<ShipThrusters>();
            flightAssist = GetComponent<FlightAssist>();
        }

        /// <summary>F key: ask the nearest station for clearance.</summary>
        public void RequestDocking()
        {
            if (IsDocked) return;
            var station = Station.FindNearest(thrusters.Body.position);
            if (station == null) { Message?.Invoke("No station nearby"); return; }

            float speed = thrusters.Body.linearVelocity.magnitude;
            switch (station.RequestDocking(thrusters.Body.position, speed))
            {
                case Station.RequestResult.Granted:
                case Station.RequestResult.AlreadyGranted:
                    Message?.Invoke($"{station.DisplayName}: docking granted. Enter the slot slowly, nose first.");
                    break;
                case Station.RequestResult.OutOfRange:
                    Message?.Invoke($"{station.DisplayName}: out of range. Get within {station.Rules.requestRange:0} units.");
                    break;
                case Station.RequestResult.TooFast:
                    Message?.Invoke($"{station.DisplayName}: too fast. Slow below {station.Rules.requestMaxSpeed:0} to request docking.");
                    break;
            }
        }

        /// <summary>Called every physics step by a DockingBay while the ship is in its hangar.</summary>
        public void ReportInHangar(Station station)
        {
            if (IsDocked || station == null) return;
            var rules = station.Rules;
            float speed = thrusters.Body.linearVelocity.magnitude;
            float angle = Vector2.Angle(thrusters.Forward, station.InwardDirection);

            if (!station.HasClearance) { Hint("No docking clearance. Press F to request."); return; }
            if (speed > rules.landingMaxSpeed) { Hint($"Too fast to land. Below {rules.landingMaxSpeed:0} u/s."); return; }
            if (angle > rules.landingAlignment) { Hint("Line up with the slot, nose first."); return; }

            Dock(station);
        }

        public void Dock(Station station)
        {
            DockedAt = station;
            station.EndClearance();
            var body = thrusters.Body;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.simulated = false;
            thrusters.SetThrottle(0f, 0f);
            thrusters.ClearAim();
            SnapToDock();
            Message?.Invoke($"Docked at {station.DisplayName}.");
            Docked?.Invoke(station);
        }

        /// <summary>
        /// Leave the station: pushed straight out of the slot at the station's launch speed, with
        /// Flight Assist and pilot input held off for launchSeconds so the ship clears the slot.
        /// </summary>
        public void Undock()
        {
            if (!IsDocked) return;
            var station = DockedAt;
            DockedAt = null;
            SnapToDock(station);
            var body = thrusters.Body;
            body.simulated = true;
            body.position = transform.position;
            body.rotation = transform.eulerAngles.z;
            body.linearVelocity = (Vector2)station.DockPoint.up * station.Rules.launchSpeed;
            body.angularVelocity = 0f;

            launchUntil = Time.time + station.Rules.launchSeconds;
            if (flightAssist != null) flightAssist.enabled = false;
            Undocked?.Invoke(station);
        }

        /// <summary>True for a moment after undocking while the ship coasts out of the slot.</summary>
        public bool IsLaunching => launchUntil > 0f;

        private void Update()
        {
            if (launchUntil > 0f && Time.time >= launchUntil)
            {
                launchUntil = -1f;
                if (flightAssist != null) flightAssist.enabled = true;
            }
        }

        private void LateUpdate()
        {
            if (IsDocked) SnapToDock();
        }

        private void SnapToDock(Station station = null)
        {
            station = station != null ? station : DockedAt;
            if (station == null || station.DockPoint == null) return;
            transform.SetPositionAndRotation(station.DockPoint.position, station.DockPoint.rotation);
        }

        private void Hint(string text)
        {
            if (Time.time < nextHangarHint) return;
            nextHangarHint = Time.time + 2f;
            Message?.Invoke(text);
        }
    }
}
