using System;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Boost: for boostDuration seconds, thrust and the Flight Assist speed cap are multiplied by
    /// boostMultiplier; then it needs boostCooldown seconds before it can fire again.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class ShipBoost : MonoBehaviour
    {
        public enum State { Ready, Boosting, Cooldown }

        private ShipThrusters thrusters;
        private float timer;

        public State Current { get; private set; } = State.Ready;
        public bool IsBoosting => Current == State.Boosting;
        public event Action BoostStarted;
        public event Action BoostEnded;

        /// <summary>0 = just started cooling down, 1 = ready. For the HUD.</summary>
        public float Readiness
        {
            get
            {
                var data = thrusters != null ? thrusters.Data : null;
                if (data == null) return 1f;
                switch (Current)
                {
                    case State.Boosting: return 0f;
                    case State.Cooldown: return data.boostCooldown <= 0f ? 1f : 1f - timer / data.boostCooldown;
                    default: return 1f;
                }
            }
        }

        /// <summary>Seconds left in the current phase (boost or cooldown); 0 when ready.</summary>
        public float TimeRemaining => Current == State.Ready ? 0f : timer;

        private void Awake() => thrusters = GetComponent<ShipThrusters>();

        /// <summary>Start a boost if ready. Returns true if it fired.</summary>
        public bool TryBoost()
        {
            var data = thrusters.Data;
            if (Current != State.Ready || data == null) return false;

            Current = State.Boosting;
            timer = data.boostDuration;
            thrusters.ThrustMultiplier = data.boostMultiplier;
            thrusters.SpeedCapMultiplier = data.boostMultiplier;
            BoostStarted?.Invoke();
            return true;
        }

        private void Update()
        {
            if (Current == State.Ready) return;

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            if (Current == State.Boosting)
            {
                thrusters.ThrustMultiplier = 1f;
                thrusters.SpeedCapMultiplier = 1f;
                Current = State.Cooldown;
                timer = thrusters.Data.boostCooldown;
                BoostEnded?.Invoke();
                if (timer <= 0f) Current = State.Ready;
            }
            else
            {
                Current = State.Ready;
                timer = 0f;
            }
        }
    }
}
