using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Holds a ship's ShipData and applies it to the physics body and sprite.
    /// Every ship (player or pirate) has one; other ship components read Data from here.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class ShipBody : MonoBehaviour
    {
        [SerializeField] private ShipData data;
        [SerializeField] private SpriteRenderer spriteRenderer;

        public ShipData Data => data;
        public Rigidbody2D Body { get; private set; }

        private void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            Apply();
        }

        /// <summary>Swap ship type at runtime (e.g. ship buying) and re-apply its stats.</summary>
        public void SetData(ShipData newData)
        {
            data = newData;
            Apply();
        }

        private void Apply()
        {
            if (data == null) return;

            Body.gravityScale = 0f;
            Body.linearDamping = 0f;
            Body.angularDamping = 0f;
            Body.mass = data.mass;
            if (spriteRenderer != null && data.sprite != null) spriteRenderer.sprite = data.sprite;
        }

        private void OnValidate()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
    }
}
