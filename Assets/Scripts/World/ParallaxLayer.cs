using UnityEngine;

namespace EliteClone.World
{
    /// <summary>
    /// Endless parallax background layer. A Tiled SpriteRenderer that follows the camera at
    /// followFactor (1 = infinitely far / fixed on screen, 0 = fixed in the world) and re-centres
    /// itself by whole tiles so it always covers the view.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [DefaultExecutionOrder(100)] // after CinemachineBrain (order 0) has moved the camera this frame
    public class ParallaxLayer : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField, Range(0f, 1f)] private float followFactor = 0.9f;
        [Tooltip("How many tiles to draw across, enough to cover the view plus one tile of margin.")]
        [SerializeField] private int tilesAcross = 5;

        private SpriteRenderer spriteRenderer;
        private float tileSize;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            spriteRenderer.drawMode = SpriteDrawMode.Tiled;
            tileSize = spriteRenderer.sprite != null ? spriteRenderer.sprite.bounds.size.x : 8f;
            spriteRenderer.size = new Vector2(tileSize * tilesAcross, tileSize * tilesAcross);
        }

        private void LateUpdate()
        {
            if (cameraTransform == null) return;

            Vector2 cam = cameraTransform.position;
            Vector2 offset = cam * followFactor;
            Vector2 tilesToCam = (cam - offset) / tileSize;
            Vector2 snapped = new Vector2(Mathf.Round(tilesToCam.x), Mathf.Round(tilesToCam.y)) * tileSize;
            Vector2 pos = offset + snapped;
            transform.position = new Vector3(pos.x, pos.y, transform.position.z);
        }
    }
}
