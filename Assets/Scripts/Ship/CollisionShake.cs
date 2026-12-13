using Unity.Cinemachine;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>Screen shake on impacts, scaled by impact speed. Needs a CinemachineImpulseListener on the camera.</summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public class CollisionShake : MonoBehaviour
    {
        [Tooltip("Impacts slower than this (u/s) don't shake.")]
        [SerializeField] private float minImpactSpeed = 1.5f;
        [SerializeField] private float forcePerSpeed = 0.04f;
        [SerializeField] private float maxForce = 0.5f;

        private CinemachineImpulseSource impulse;

        private void Awake() => impulse = GetComponent<CinemachineImpulseSource>();

        private void OnCollisionEnter2D(Collision2D collision)
        {
            float speed = collision.relativeVelocity.magnitude;
            if (speed < minImpactSpeed) return;
            float force = Mathf.Min((speed - minImpactSpeed) * forcePerSpeed + 0.1f, maxForce);
            Vector2 direction = collision.contactCount > 0 ? collision.GetContact(0).normal : Vector2.down;
            impulse.GenerateImpulseWithVelocity(direction * force);
        }
    }
}
