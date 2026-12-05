using System.Collections.Generic;
using UnityEngine;
using TheParadise.Core;

namespace TheParadise.AI
{
    /// <summary>
    /// Centralized Bustling Metro Rush AI scheduler.
    /// Spawns and updates Pedestrians and Traffic with distance-based LOD ticking
    /// and automatic density scaling for Low / Medium / High Android graphics presets.
    /// </summary>
    public class NpcSimulationManager : MonoBehaviour
    {
        private static readonly string[] CitizenNames =
        {
            "Rohan", "Kabir", "Priya", "Vikram", "Neha", "Aarav", "Simran", "Dev", "Meera", "Sameer"
        };

        [SerializeField] private GameConfig config;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private CityWaypointGraph waypointGraph;

        private readonly List<PedestrianAgent> _pedestrians = new List<PedestrianAgent>();
        private readonly List<TrafficVehicleAgent> _traffic = new List<TrafficVehicleAgent>();
        private float _midRangeAccumulator;
        private int _activeQualityTier = 2; // 0 = Low, 1 = Medium, 2 = High

        public void Configure(GameConfig gameConfig, Transform player, CityWaypointGraph graph)
        {
            config = gameConfig;
            playerTransform = player;
            waypointGraph = graph;
        }

        private void Start()
        {
            if (waypointGraph == null) waypointGraph = GetComponent<CityWaypointGraph>();
            if (waypointGraph != null)
            {
                waypointGraph.BuildFromConfig(config);
                SpawnMetroRushPopulation();
            }
        }

        public void ApplyDensityPreset(int qualityTier)
        {
            _activeQualityTier = Mathf.Clamp(qualityTier, 0, 2);
            float scale = _activeQualityTier == 0 ? 0.35f : (_activeQualityTier == 1 ? 0.65f : 1.0f);

            int pedCap = Mathf.Max(6, Mathf.RoundToInt(_pedestrians.Count * scale));
            for (int i = 0; i < _pedestrians.Count; i++)
            {
                if (_pedestrians[i] != null) _pedestrians[i].gameObject.SetActive(i < pedCap);
            }

            int trafCap = Mathf.Max(4, Mathf.RoundToInt(_traffic.Count * scale));
            for (int i = 0; i < _traffic.Count; i++)
            {
                if (_traffic[i] != null) _traffic[i].gameObject.SetActive(i < trafCap);
            }
        }

        private void SpawnMetroRushPopulation()
        {
            int pedCount = config != null ? config.maxPedestriansHigh : 36;
            int trafficCount = config != null ? config.maxTrafficHigh : 16;

            Transform pedRoot = new GameObject("AureliaBay_Pedestrians").transform;
            pedRoot.SetParent(transform, false);

            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            if (waypointGraph.PedestrianLoops.Count > 0)
            {
                for (int i = 0; i < pedCount; i++)
                {
                    Vector3[] loop = waypointGraph.PedestrianLoops[i % waypointGraph.PedestrianLoops.Count];
                    GameObject pedObj = CreateSimplePedestrianVisual(i, shader);
                    pedObj.transform.SetParent(pedRoot, false);
                    pedObj.AddComponent<AudioSource>().spatialBlend = 1f;

                    PedestrianAgent agent = pedObj.AddComponent<PedestrianAgent>();
                    string cName = CitizenNames[i % CitizenNames.Length];
                    agent.Initialize(cName, loop, i % loop.Length, Random.Range(1.7f, 2.5f));
                    _pedestrians.Add(agent);
                }
            }

            Transform trafficRoot = new GameObject("AureliaBay_TrafficCars").transform;
            trafficRoot.SetParent(transform, false);

            if (waypointGraph.TrafficLanes.Count > 0)
            {
                for (int i = 0; i < trafficCount; i++)
                {
                    Vector3[] lane = waypointGraph.TrafficLanes[i % waypointGraph.TrafficLanes.Count];
                    GameObject carObj = CreateSimpleTrafficCarVisual(i, shader);
                    carObj.transform.SetParent(trafficRoot, false);

                    TrafficVehicleAgent agent = carObj.AddComponent<TrafficVehicleAgent>();
                    agent.Initialize(lane, i % lane.Length, Random.Range(10.5f, 15.5f));
                    _traffic.Add(agent);
                }
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f) return;

            float dt = Time.deltaTime;
            _midRangeAccumulator += dt;
            bool tickMidRange = _midRangeAccumulator >= 0.066f; // ~15 Hz for mid-range AI
            float midDt = tickMidRange ? _midRangeAccumulator : 0f;
            if (tickMidRange) _midRangeAccumulator = 0f;

            Vector3 refPos = playerTransform != null ? playerTransform.position : Vector3.zero;
            float activeRad = config != null ? config.aiActiveRadius : 155f;
            float nearSq = 55f * 55f;
            float activeSq = activeRad * activeRad;

            for (int i = 0; i < _pedestrians.Count; i++)
            {
                PedestrianAgent ped = _pedestrians[i];
                if (ped == null || !ped.gameObject.activeSelf) continue;

                float distSq = (ped.transform.position - refPos).sqrMagnitude;
                if (distSq <= nearSq) ped.TickAgent(dt);
                else if (tickMidRange && distSq <= activeSq) ped.TickAgent(midDt);
            }

            for (int i = 0; i < _traffic.Count; i++)
            {
                TrafficVehicleAgent car = _traffic[i];
                if (car == null || !car.gameObject.activeSelf) continue;

                float distSq = (car.transform.position - refPos).sqrMagnitude;
                if (distSq <= nearSq) car.TickTraffic(dt);
                else if (tickMidRange && distSq <= activeSq) car.TickTraffic(midDt);
            }
        }

        private GameObject CreateSimplePedestrianVisual(int index, Shader shader)
        {
            GameObject root = new GameObject($"NPC_Pedestrian_{index}");
            CapsuleCollider col = root.AddComponent<CapsuleCollider>();
            col.height = 1.8f;
            col.radius = 0.38f;
            col.center = new Vector3(0f, 0.9f, 0f);

            Color shirtColor = Color.HSVToRGB((index * 0.17f) % 1f, 0.55f, 0.82f);
            Material mat = new Material(shader) { enableInstancing = true };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", shirtColor);

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Visual";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.58f, 0.9f, 0.58f);
            Destroy(body.GetComponent<Collider>());
            body.GetComponent<MeshRenderer>().sharedMaterial = mat;

            return root;
        }

        private GameObject CreateSimpleTrafficCarVisual(int index, Shader shader)
        {
            GameObject root = new GameObject($"NPC_TrafficCar_{index}");
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(1.9f, 1.3f, 4.2f);
            col.center = new Vector3(0f, 0.65f, 0f);

            Color carColor = Color.HSVToRGB((index * 0.23f + 0.1f) % 1f, 0.45f, 0.78f);
            Material mat = new Material(shader) { enableInstancing = true };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", carColor);

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chassis.name = "Body";
            chassis.transform.SetParent(root.transform, false);
            chassis.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            chassis.transform.localScale = new Vector3(1.9f, 0.95f, 4.2f);
            Destroy(chassis.GetComponent<Collider>());
            chassis.GetComponent<MeshRenderer>().sharedMaterial = mat;

            return root;
        }
    }
}
