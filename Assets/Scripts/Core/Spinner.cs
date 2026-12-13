using UnityEngine;

namespace EliteClone.Core
{
    /// <summary>Rotates its transform at a constant rate. Used for the pixel-snapping test sprite and station spin.</summary>
    public class Spinner : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 30f;

        private void Update()
        {
            transform.Rotate(0f, 0f, degreesPerSecond * Time.deltaTime);
        }
    }
}
