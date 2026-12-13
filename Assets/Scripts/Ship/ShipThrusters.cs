using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Newtonian thrusters, shared by every ship. A "brain" (PlayerShipInput or PirateAI) sets the
    /// inputs; forces are applied in FixedUpdate from the ship's ShipData. With no assist the ship
    /// keeps drifting forever and keeps spinning until something counters it.
    /// </summary>
    [RequireComponent(typeof(ShipBody))]
    public class ShipThrusters : MonoBehaviour
    {
        /// <summary>Optional assist that rewrites the pilot's commands each physics step (Flight Assist).</summary>
        public interface IAssist
        {
            bool IsActive { get; }
            /// <param name="command">Pilot's local thrust command (x = strafe, y = forward), each -1..1. Rewrite in place.</param>
            /// <param name="targetAngularVelocity">Requested spin in deg/s, or null for "no rotation input". Rewrite in place.</param>
            void Modify(ShipThrusters thrusters, ref Vector2 command, ref float? targetAngularVelocity);
        }

        private ShipBody ship;
        private Rigidbody2D body;
        private IAssist assist;

        private float thrustInput;
        private float strafeInput;
        private bool hasAim;
        private Vector2 aimDirection;

        /// <summary>Thrust scale, e.g. boostMultiplier while boosting. 1 = normal.</summary>
        public float ThrustMultiplier { get; set; } = 1f;
        /// <summary>Speed cap multiplier used by assists (boost raises the cap). 1 = normal.</summary>
        public float SpeedCapMultiplier { get; set; } = 1f;
        /// <summary>Engine power limit, e.g. reduced when out of fuel. 1 = full power.</summary>
        public float PowerLimit { get; set; } = 1f;
        /// <summary>Total thrust scale actually applied (boost × power limit).</summary>
        public float EffectiveThrustScale => ThrustMultiplier * PowerLimit;

        /// <summary>Final local thrust command applied last step (x strafe, y forward), -1..1. For VFX/audio.</summary>
        public Vector2 AppliedCommand { get; private set; }
        public ShipData Data => ship.Data;
        public Rigidbody2D Body => body;
        public Vector2 Forward => Rotate(Vector2.up, body.rotation);
        public Vector2 Right => Rotate(Vector2.right, body.rotation);
        public float MaxSpeed => Data.maxSpeed * SpeedCapMultiplier;

        private void Awake()
        {
            ship = GetComponent<ShipBody>();
            body = GetComponent<Rigidbody2D>();
            assist = GetComponent<IAssist>();
        }

        /// <summary>Forward/back (-1..1) and strafe right/left (-1..1).</summary>
        public void SetThrottle(float thrust, float strafe)
        {
            thrustInput = Mathf.Clamp(thrust, -1f, 1f);
            strafeInput = Mathf.Clamp(strafe, -1f, 1f);
        }

        /// <summary>Turn toward a world-space point.</summary>
        public void AimAt(Vector2 worldPoint) => SetAimDirection(worldPoint - body.position);

        /// <summary>Turn to face a world-space direction.</summary>
        public void SetAimDirection(Vector2 direction)
        {
            if (direction.sqrMagnitude < 0.0001f) return;
            hasAim = true;
            aimDirection = direction.normalized;
        }

        /// <summary>No rotation input: without assist, current spin is kept.</summary>
        public void ClearAim() => hasAim = false;

        private void FixedUpdate()
        {
            var data = ship.Data;
            if (data == null) return;

            var command = new Vector2(strafeInput, thrustInput);
            float? targetSpin = hasAim ? HeadingSpin(data) : (float?)null;

            if (assist != null && assist.IsActive) assist.Modify(this, ref command, ref targetSpin);

            command.x = Mathf.Clamp(command.x, -1f, 1f);
            command.y = Mathf.Clamp(command.y, -1f, 1f);
            AppliedCommand = command;

            float forwardForce = command.y >= 0f ? command.y * data.mainThrust : command.y * data.reverseThrust;
            float strafeForce = command.x * data.strafeThrust;
            body.AddForce((Forward * forwardForce + Right * strafeForce) * EffectiveThrustScale);

            if (targetSpin.HasValue)
            {
                float target = Mathf.Clamp(targetSpin.Value, -data.maxTurnRate, data.maxTurnRate);
                body.angularVelocity = Mathf.MoveTowards(body.angularVelocity, target, data.angularAccel * Time.fixedDeltaTime);
            }
        }

        /// <summary>Spin rate that reaches the aim heading without overshooting, given the angular accel limit.</summary>
        private float HeadingSpin(ShipData data)
        {
            float error = Vector2.SignedAngle(Forward, aimDirection); // + = counter-clockwise
            float stopping = Mathf.Sqrt(2f * data.angularAccel * Mathf.Abs(error));
            return Mathf.Sign(error) * Mathf.Min(data.maxTurnRate, stopping);
        }

        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float r = degrees * Mathf.Deg2Rad;
            float c = Mathf.Cos(r), s = Mathf.Sin(r);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
        }
    }
}
