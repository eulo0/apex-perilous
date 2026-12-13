using System;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Flight Assist. When on, pilot input becomes a target velocity (full input = maxSpeed in that
    /// direction, no input = stop), and the assist fires the ship's own thrusters, within their normal
    /// limits, to reach it. This kills drift and spin with no input and caps speed at maxSpeed.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class FlightAssist : MonoBehaviour, ShipThrusters.IAssist
    {
        [SerializeField] private bool startOn = true;

        public bool IsOn { get; private set; }
        public bool IsActive => IsOn && enabled;
        public event Action<bool> Toggled;

        private void Awake() => IsOn = startOn;

        public void Toggle() => SetOn(!IsOn);

        public void SetOn(bool on)
        {
            if (on == IsOn) return;
            IsOn = on;
            Toggled?.Invoke(IsOn);
        }

        public void Modify(ShipThrusters thrusters, ref Vector2 command, ref float? targetAngularVelocity)
        {
            var data = thrusters.Data;
            var body = thrusters.Body;
            Vector2 forward = thrusters.Forward;
            Vector2 right = thrusters.Right;

            // Pilot input -> desired velocity in ship-local axes (x = right, y = forward).
            Vector2 desired = Vector2.ClampMagnitude(command, 1f) * thrusters.MaxSpeed;
            Vector2 velocity = body.linearVelocity;
            Vector2 current = new Vector2(Vector2.Dot(velocity, right), Vector2.Dot(velocity, forward));
            Vector2 error = desired - current;

            // Thrust needed to close the error this step, as a fraction of what each thruster can give.
            float dt = Time.fixedDeltaTime;
            float scale = body.mass / dt / Mathf.Max(thrusters.EffectiveThrustScale, 0.0001f);
            float forwardForce = error.y >= 0f ? data.mainThrust : data.reverseThrust;
            command.y = Fraction(error.y * scale, forwardForce);
            command.x = Fraction(error.x * scale, data.strafeThrust);

            if (!targetAngularVelocity.HasValue) targetAngularVelocity = 0f;
        }

        private static float Fraction(float neededForce, float maxForce)
        {
            if (maxForce <= 0f) return 0f;
            return Mathf.Clamp(neededForce / maxForce, -1f, 1f);
        }
    }
}
