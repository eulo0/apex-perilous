using System;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EliteClone.World
{
    /// <summary>
    /// Builds a SystemData into the Game scene (star, planets, stations, asteroid belt) under one
    /// root object, and tears it down again. Single-scene architecture: jumps call Load() again.
    /// </summary>
    public class SystemLoader : MonoBehaviour
    {
        [SerializeField] private SystemData startingSystem;
        [SerializeField] private Transform player;
        [SerializeField] private CinemachineCamera followCamera;

        [Header("Prefabs and materials")]
        [SerializeField] private GameObject stationPrefab;
        [SerializeField] private GameObject[] asteroidPrefabs;
        [Tooltip("Unlit sprite material so the star is always full-bright (and blooms).")]
        [SerializeField] private Material starMaterial;

        [Header("Sorting")]
        [SerializeField] private int bodySortingOrder = -5;

        private Transform root;
        private readonly List<Transform> planetTransforms = new List<Transform>();
        private readonly List<Transform> stationTransforms = new List<Transform>();

        public SystemData Current { get; private set; }
        public Transform Star { get; private set; }
        public IReadOnlyList<Transform> Planets => planetTransforms;
        public IReadOnlyList<Transform> Stations => stationTransforms;

        /// <summary>Raised after a system has been built.</summary>
        public event Action<SystemData> SystemLoaded;

        private void Start()
        {
            if (startingSystem != null) Load(startingSystem, startingSystem.playerStart);
        }

        /// <summary>Unload the current system, build <paramref name="data"/>, and put the player at <paramref name="playerPosition"/>.</summary>
        public void Load(SystemData data, Vector2 playerPosition)
        {
            Unload();
            Current = data;
            root = new GameObject("System_" + data.systemId).transform;

            BuildStar(data);
            foreach (var planet in data.planets) BuildPlanet(data, planet);
            foreach (var station in data.stations) BuildStation(station);
            BuildBelt(data);
            PlacePlayer(playerPosition);

            SystemLoaded?.Invoke(data);
        }

        public void Unload()
        {
            if (root != null) Destroy(root.gameObject);
            root = null;
            Star = null;
            planetTransforms.Clear();
            stationTransforms.Clear();
            Current = null;
        }

        private void BuildStar(SystemData data)
        {
            var go = new GameObject("Star");
            go.transform.SetParent(root, false);
            go.transform.position = data.starPosition;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = data.starSprite;
            sr.sortingOrder = bodySortingOrder;
            if (starMaterial != null) sr.sharedMaterial = starMaterial;

            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = data.starLightColor;
            light.intensity = data.starLightIntensity;
            light.pointLightInnerRadius = data.starLightRadius * 0.2f;
            light.pointLightOuterRadius = data.starLightRadius;
            Star = go.transform;
        }

        private void BuildPlanet(SystemData data, PlanetEntry planet)
        {
            var go = new GameObject(planet.displayName);
            go.transform.SetParent(root, false);
            go.transform.position = planet.position;
            // Planet sprites are lit from the top (+Y): turn that side toward the star.
            Vector2 toStar = data.starPosition - planet.position;
            if (toStar.sqrMagnitude > 0.01f)
                go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(toStar.y, toStar.x) * Mathf.Rad2Deg - 90f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = planet.sprite;
            sr.sortingOrder = bodySortingOrder;
            planetTransforms.Add(go.transform);
        }

        private void BuildStation(StationEntry station)
        {
            GameObject go = stationPrefab != null
                ? Instantiate(stationPrefab, station.position, Quaternion.identity, root)
                : new GameObject();
            go.name = "Station_" + station.stationId;
            go.transform.SetParent(root, true);
            go.transform.position = station.position;
            if (go.TryGetComponent<Station>(out var component)) component.Init(station);
            stationTransforms.Add(go.transform);
        }

        private void BuildBelt(SystemData data)
        {
            if (data.asteroidBelt == null || !data.asteroidBelt.enabled) return;
            var go = new GameObject("AsteroidBelt");
            go.transform.SetParent(root, false);
            go.AddComponent<AsteroidField>().Spawn(asteroidPrefabs, data.asteroidBelt);
        }

        private void PlacePlayer(Vector2 position)
        {
            if (player == null) return;
            Vector3 old = player.position;
            if (player.TryGetComponent<Rigidbody2D>(out var body))
            {
                body.position = position;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
            player.position = new Vector3(position.x, position.y, player.position.z);
            if (followCamera != null) followCamera.OnTargetObjectWarped(player, player.position - old);
        }
    }
}
