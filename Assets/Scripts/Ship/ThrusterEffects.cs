using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EliteClone.Ship
{
    /// <summary>
    /// Drives exhaust particles for each thruster direction and the engine glow light from
    /// ShipThrusters.AppliedCommand, so whatever fires the thrusters (pilot, Flight Assist, AI) shows.
    /// </summary>
    [RequireComponent(typeof(ShipThrusters))]
    public class ThrusterEffects : MonoBehaviour
    {
        [Header("Exhaust (emit away from the thrust direction)")]
        [SerializeField] private ParticleSystem mainExhaust;      // rear, pushes ship forward
        [SerializeField] private ParticleSystem[] reverseExhaust; // front, pushes ship back
        [SerializeField] private ParticleSystem leftExhaust;      // left side, pushes ship right
        [SerializeField] private ParticleSystem rightExhaust;     // right side, pushes ship left
        [SerializeField] private float mainRate = 90f;
        [SerializeField] private float sideRate = 40f;
        [SerializeField] private float boostRateMultiplier = 1.8f;

        [Header("Engine glow")]
        [SerializeField] private Light2D engineLight;
        [SerializeField] private float glowIdle = 0.15f;
        [SerializeField] private float glowFull = 0.7f;
        [SerializeField] private float glowBoost = 1.3f;
        [SerializeField] private float glowResponse = 12f;

        private ShipThrusters thrusters;
        private float glow;

        private void Awake() => thrusters = GetComponent<ShipThrusters>();

        private void Update()
        {
            Vector2 cmd = thrusters.AppliedCommand;
            float boost = thrusters.ThrustMultiplier > 1.01f ? boostRateMultiplier : 1f;

            SetRate(mainExhaust, Mathf.Max(cmd.y, 0f) * mainRate * boost);
            float reverse = Mathf.Max(-cmd.y, 0f) * sideRate;
            if (reverseExhaust != null)
                for (int i = 0; i < reverseExhaust.Length; i++) SetRate(reverseExhaust[i], reverse);
            SetRate(leftExhaust, Mathf.Max(cmd.x, 0f) * sideRate);
            SetRate(rightExhaust, Mathf.Max(-cmd.x, 0f) * sideRate);

            if (engineLight != null)
            {
                float forward = Mathf.Max(cmd.y, 0f);
                float target = Mathf.Lerp(glowIdle, boost > 1f ? glowBoost : glowFull, forward);
                glow = Mathf.Lerp(glow, target, 1f - Mathf.Exp(-glowResponse * Time.deltaTime));
                engineLight.intensity = glow;
            }
        }

        private static void SetRate(ParticleSystem ps, float rate)
        {
            if (ps == null) return;
            var emission = ps.emission;
            emission.rateOverTime = rate;
        }
    }
}
