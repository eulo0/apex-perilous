using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EliteClone.World
{
    /// <summary>
    /// A dockable station: slowly rotating body with a docking slot. Grants docking clearance
    /// (slot lights go from red to green) and owns the dock point a landed ship snaps to.
    /// The slot opens toward the station's local -Y; flying in means heading along local +Y.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Station : MonoBehaviour
    {
        public enum RequestResult { Granted, AlreadyGranted, OutOfRange, TooFast }

        private static readonly List<Station> active = new List<Station>();
        public static IReadOnlyList<Station> Active => active;

        [SerializeField] private DockingRules rules;
        [Tooltip("Where a docked ship sits. Its up axis points out of the slot.")]
        [SerializeField] private Transform dockPoint;
        [SerializeField] private Light2D[] slotLights;
        // Resurrect 64: red #e83b3b (no clearance), green #1ebc73 (cleared).
        [SerializeField] private Color deniedColor = new Color32(0xe8, 0x3b, 0x3b, 0xff);
        [SerializeField] private Color grantedColor = new Color32(0x1e, 0xbc, 0x73, 0xff);

        private Rigidbody2D body;
        private float clearanceUntil = -1f;

        public string StationId { get; private set; } = "";
        public string DisplayName { get; private set; } = "Station";
        public DockingRules Rules => rules;
        public Transform DockPoint => dockPoint;
        public bool HasClearance => Time.time < clearanceUntil;
        /// <summary>Direction a ship must travel to fly in through the slot.</summary>
        public Vector2 InwardDirection => transform.up;

        public event Action<Station> ClearanceChanged;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            UpdateLights();
        }

        private void OnEnable() => active.Add(this);
        private void OnDisable() => active.Remove(this);

        public void Init(StationEntry entry)
        {
            StationId = entry.stationId;
            DisplayName = entry.displayName;
            Type = entry.type;
            if (TryGetComponent<EliteClone.Economy.StationMarket>(out var market)) market.Init(entry.type);
        }

        public EliteClone.Economy.StationType Type { get; private set; }

        private void FixedUpdate()
        {
            if (rules != null) body.MoveRotation(body.rotation + rules.stationSpin * Time.fixedDeltaTime);
        }

        private void Update()
        {
            if (clearanceUntil > 0f && !HasClearance)
            {
                clearanceUntil = -1f;
                UpdateLights();
                ClearanceChanged?.Invoke(this);
            }
        }

        public RequestResult RequestDocking(Vector2 shipPosition, float shipSpeed)
        {
            if (Vector2.Distance(shipPosition, transform.position) > rules.requestRange) return RequestResult.OutOfRange;
            if (shipSpeed > rules.requestMaxSpeed) return RequestResult.TooFast;
            bool already = HasClearance;
            clearanceUntil = Time.time + rules.clearanceSeconds;
            UpdateLights();
            ClearanceChanged?.Invoke(this);
            return already ? RequestResult.AlreadyGranted : RequestResult.Granted;
        }

        /// <summary>Clear clearance after a landing (or cancel).</summary>
        public void EndClearance()
        {
            clearanceUntil = -1f;
            UpdateLights();
            ClearanceChanged?.Invoke(this);
        }

        public static Station FindNearest(Vector2 position)
        {
            Station best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < active.Count; i++)
            {
                float d = ((Vector2)active[i].transform.position - position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = active[i]; }
            }
            return best;
        }

        private void UpdateLights()
        {
            if (slotLights == null) return;
            var color = HasClearance ? grantedColor : deniedColor;
            for (int i = 0; i < slotLights.Length; i++)
                if (slotLights[i] != null) slotLights[i].color = color;
        }
    }
}
