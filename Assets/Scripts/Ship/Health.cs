using System;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Ship hull (shields join in D4.1). Hard collisions damage the hull by impact speed.
    /// Reaching 0 raises Destroyed; what happens next (explosion, respawn) is D4.6.
    /// </summary>
    [RequireComponent(typeof(ShipBody))]
    public class Health : MonoBehaviour
    {
        private ShipBody ship;
        private bool initialised;

        public float Hull { get; private set; }
        public float MaxHull => ship.Data != null ? ship.Data.hullMax : 1f;
        public float MissingHull => Mathf.Max(0f, MaxHull - Hull);
        public bool IsDestroyed => Hull <= 0f;

        /// <summary>Raised with the damage amount whenever the hull takes damage.</summary>
        public event Action<float> Damaged;
        public event Action Destroyed;

        private void Awake() => ship = GetComponent<ShipBody>();

        private void Start()
        {
            if (!initialised) SetHull(MaxHull);
        }

        public void Damage(float amount)
        {
            if (amount <= 0f || IsDestroyed) return;
            Hull = Mathf.Max(0f, Hull - amount);
            Damaged?.Invoke(amount);
            if (IsDestroyed) Destroyed?.Invoke();
        }

        /// <summary>Repair up to <paramref name="amount"/> hull; returns how much was repaired.</summary>
        public float Repair(float amount)
        {
            float before = Hull;
            Hull = Mathf.Clamp(Hull + Mathf.Max(0f, amount), 0f, MaxHull);
            return Hull - before;
        }

        /// <summary>Set hull directly (save/load, respawn).</summary>
        public void SetHull(float value)
        {
            Hull = Mathf.Clamp(value, 0f, MaxHull);
            initialised = true;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var data = ship.Data;
            if (data == null) return;
            float speed = collision.relativeVelocity.magnitude;
            if (speed > data.collisionDamageMinSpeed)
                Damage((speed - data.collisionDamageMinSpeed) * data.collisionDamagePerSpeed);
        }
    }
}
