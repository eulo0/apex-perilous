using System;
using System.Collections.Generic;
using UnityEngine;

namespace EliteClone.World
{
    /// <summary>
    /// One hand-built star system. SystemLoader builds it into the single Game scene.
    /// Positions are world units (1 unit = 32 px) with the star normally at the origin.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSystem", menuName = "EliteClone/System Data")]
    public class SystemData : ScriptableObject
    {
        [Header("Identity")]
        public string systemId = "system_a";
        public string displayName = "System";

        [Header("Star")]
        public Sprite starSprite;
        public Vector2 starPosition = Vector2.zero;
        [Tooltip("Resurrect 64 color for the star's light.")]
        public Color starLightColor = new Color32(0xf9, 0xc2, 0x2b, 0xff);
        public float starLightRadius = 14f;
        public float starLightIntensity = 1.2f;

        [Header("Bodies")]
        public List<PlanetEntry> planets = new List<PlanetEntry>();
        public List<StationEntry> stations = new List<StationEntry>();
        public AsteroidBelt asteroidBelt = new AsteroidBelt();

        [Header("Player")]
        [Tooltip("Where a new game starts in this system.")]
        public Vector2 playerStart = new Vector2(0f, -20f);
        [Tooltip("Where the player arrives after jumping in (near the star).")]
        public Vector2 jumpArrival = new Vector2(0f, -20f);

        public StationEntry FindStation(string stationId) => stations.Find(s => s.stationId == stationId);
    }

    [Serializable]
    public class PlanetEntry
    {
        public string displayName = "Planet";
        public Sprite sprite;
        public Vector2 position;
    }

    [Serializable]
    public class StationEntry
    {
        [Tooltip("Unique across all systems; used by saves, markets and docking.")]
        public string stationId = "station";
        public string displayName = "Station";
        public Vector2 position;
        [Tooltip("Sets the station's market prices (what it produces cheaply and what it pays well for).")]
        public EliteClone.Economy.StationType type = EliteClone.Economy.StationType.Agricultural;
    }

    [Serializable]
    public class AsteroidBelt
    {
        public bool enabled = true;
        public Vector2 center = Vector2.zero;
        [Min(0f)] public float innerRadius = 60f;
        [Min(0f)] public float outerRadius = 80f;
        [Min(0)] public int count = 140;
        [Min(0f)] public float maxDrift = 0.4f;
        [Min(0f)] public float maxSpin = 30f;
        public int seed = 12345;
    }
}
