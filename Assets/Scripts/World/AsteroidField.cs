using UnityEngine;

namespace EliteClone.World
{
    /// <summary>
    /// Scatters pushable asteroid prefabs in a ring around this transform with a little drift and spin.
    /// D2.2 drives this from SystemData (asteroid belt); for now the numbers are set on the component.
    /// </summary>
    public class AsteroidField : MonoBehaviour
    {
        [SerializeField] private GameObject[] asteroidPrefabs;
        [SerializeField, Min(0)] private int count = 40;
        [SerializeField, Min(0f)] private float innerRadius = 4f;
        [SerializeField, Min(0f)] private float outerRadius = 30f;
        [SerializeField, Min(0f)] private float maxDrift = 0.4f;
        [SerializeField, Min(0f)] private float maxSpin = 30f;
        [SerializeField] private int seed = 12345;

        private void Start()
        {
            if (asteroidPrefabs == null || asteroidPrefabs.Length == 0) return;

            var state = Random.state;
            Random.InitState(seed);
            for (int i = 0; i < count; i++)
            {
                var prefab = asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];
                float angle = Random.value * Mathf.PI * 2f;
                float dist = Mathf.Sqrt(Random.Range(innerRadius * innerRadius, outerRadius * outerRadius));
                Vector2 pos = (Vector2)transform.position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

                var rock = Instantiate(prefab, pos, Quaternion.Euler(0f, 0f, Random.value * 360f), transform);
                if (rock.TryGetComponent<Rigidbody2D>(out var body))
                {
                    body.linearVelocity = Random.insideUnitCircle * maxDrift;
                    body.angularVelocity = Random.Range(-maxSpin, maxSpin);
                }
            }
            Random.state = state;
        }
    }
}
