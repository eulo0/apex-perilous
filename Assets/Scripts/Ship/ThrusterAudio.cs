using EliteClone.Core;
using UnityEngine;

namespace EliteClone.Ship
{
    /// <summary>
    /// Engine loop whose volume and pitch follow how hard the thrusters are firing.
    /// Never starts before the player's first click (browser audio rule).
    /// </summary>
    [RequireComponent(typeof(ShipThrusters), typeof(AudioSource))]
    public class ThrusterAudio : MonoBehaviour
    {
        [SerializeField] private float idleVolume = 0.08f;
        [SerializeField] private float fullVolume = 0.45f;
        [SerializeField] private float idlePitch = 0.7f;
        [SerializeField] private float fullPitch = 1.15f;
        [SerializeField] private float boostPitchBonus = 0.25f;
        [SerializeField] private float response = 8f;

        private ShipThrusters thrusters;
        private AudioSource source;
        private float level;
        private bool pausedByGame;

        private void Awake()
        {
            thrusters = GetComponent<ShipThrusters>();
            source = GetComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.volume = 0f;
        }

        private void Update()
        {
            if (!ClickToStart.HasStarted) return;
            if (GamePause.IsPaused)
            {
                if (source.isPlaying) { source.Pause(); pausedByGame = true; }
                return;
            }
            if (pausedByGame) { source.UnPause(); pausedByGame = false; }
            else if (!source.isPlaying && source.clip != null) source.Play();

            Vector2 cmd = thrusters.AppliedCommand;
            float target = Mathf.Clamp01(Mathf.Max(Mathf.Abs(cmd.x), Mathf.Abs(cmd.y)));
            level = Mathf.Lerp(level, target, 1f - Mathf.Exp(-response * Time.deltaTime));

            float boost = thrusters.ThrustMultiplier > 1.01f ? boostPitchBonus : 0f;
            source.volume = Mathf.Lerp(idleVolume, fullVolume, level);
            source.pitch = Mathf.Lerp(idlePitch, fullPitch, level) + boost;
        }
    }
}
