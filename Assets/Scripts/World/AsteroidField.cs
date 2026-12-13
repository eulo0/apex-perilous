using UnityEngine;

namespace EliteClone.World
{
    /// <summary>
    /// Scatters pushable asteroid prefabs in a ring (an AsteroidBelt from SystemData) with a little
    /// drift and spin. Seeded, so a system's belt looks the same every time it loads.
    /// </summary>
    public class AsteroidField : MonoBehaviour
    {
        public void Spawn(GameObject[] prefabs, AsteroidBelt belt)
        {
            if (prefabs == null || prefabs.Length == 0 || belt == null || !belt.enabled) return;

            var state = Random.state;
            Random.InitState(belt.seed);
            float inner2 = belt.innerRadius * belt.innerRadius;
            float outer2 = belt.outerRadius * belt.outerRadius;
            for (int i = 0; i < belt.count; i++)
            {
                var prefab = prefabs[Random.Range(0, prefabs.Length)];
                float angle = Random.value * Mathf.PI * 2f;
                float dist = Mathf.Sqrt(Random.Range(inner2, outer2));
                Vector2 pos = belt.center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * dist;

                var rock = Instantiate(prefab, pos, Quaternion.Euler(0f, 0f, Random.value * 360f), transform);
                if (rock.TryGetComponent<Rigidbody2D>(out var body))
                {
                    body.linearVelocity = Random.insideUnitCircle * belt.maxDrift;
                    body.angularVelocity = Random.Range(-belt.maxSpin, belt.maxSpin);
                }
            }
            Random.state = state;
        }
    }
}
