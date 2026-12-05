using System.Collections.Generic;
using UnityEngine;
using TheParadise.Core;

namespace TheParadise.World
{
    /// <summary>
    /// Generates the playable v0.1 3D city prototype of Aurelia Bay using mobile-friendly
    /// URP Lit materials with GPU Instancing and clean collision geometry.
    /// Designed to be replaced or augmented block-by-block with detailed modular assets in v0.4+.
    /// </summary>
    public class CityBlockGenerator : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GameConfig config;

        [Header("Runtime Generation")]
        [SerializeField] private bool generateOnStart = true;

        private readonly Dictionary<string, Material> _materialCache = new Dictionary<string, Material>();
        private Transform _cityRoot;

        public Vector3 PlayerSpawnPoint { get; private set; } = new Vector3(0f, 1.5f, 0f);
        public Vector3 VehicleSpawnPoint { get; private set; } = new Vector3(8f, 1.0f, 0f);

        private void Start()
        {
            if (generateOnStart && _cityRoot == null)
            {
                GenerateCity();
            }
        }

        public void SetConfig(GameConfig gameConfig)
        {
            config = gameConfig;
        }

        [ContextMenu("Generate Aurelia Bay Prototype")]
        public void GenerateCity()
        {
            ClearCity();

            int cols = config != null ? config.gridColumns : 6;
            int rows = config != null ? config.gridRows : 6;
            float blockSize = config != null ? config.blockSize : 48f;
            float roadWidth = config != null ? config.roadWidth : 14f;
            float sidewalkWidth = config != null ? config.sidewalkWidth : 2.5f;
            int seed = config != null ? config.citySeed : 2026;
            bool gpuInstancing = config == null || config.enableGpuInstancing;

            Random.InitState(seed);

            _cityRoot = new GameObject("AureliaBay_CityRoot").transform;
            _cityRoot.SetParent(transform, false);

            float cellStep = blockSize + roadWidth;
            float totalWidth = cols * cellStep + roadWidth;
            float totalDepth = rows * cellStep + roadWidth;
            Vector3 originOffset = new Vector3(-totalWidth * 0.5f, 0f, -totalDepth * 0.5f);

            Material roadMat = GetOrCreateMaterial("Road_Asphalt", new Color(0.14f, 0.15f, 0.17f), 0.15f, gpuInstancing);
            Material lineMat = GetOrCreateMaterial("Road_Line", new Color(0.95f, 0.82f, 0.25f), 0.2f, gpuInstancing);
            Material sidewalkMat = GetOrCreateMaterial("Sidewalk_Concrete", new Color(0.68f, 0.67f, 0.65f), 0.1f, gpuInstancing);
            Material sandMat = GetOrCreateMaterial("Beach_Sand", new Color(0.92f, 0.84f, 0.64f), 0.05f, gpuInstancing);
            Material oceanMat = GetOrCreateMaterial("Ocean_Water", new Color(0.05f, 0.42f, 0.62f), 0.85f, gpuInstancing);
            Material grassMat = GetOrCreateMaterial("Park_Grass", new Color(0.22f, 0.55f, 0.26f), 0.08f, gpuInstancing);
            Material trunkMat = GetOrCreateMaterial("Palm_Trunk", new Color(0.45f, 0.30f, 0.18f), 0.05f, gpuInstancing);
            Material leafMat = GetOrCreateMaterial("Palm_Leaf", new Color(0.16f, 0.48f, 0.22f), 0.12f, gpuInstancing);

            // Base asphalt roadbed covering the entire city footprint
            CreateBox("City_RoadBase", _cityRoot,
                new Vector3(0f, -0.25f, 0f),
                new Vector3(totalWidth, 0.5f, totalDepth),
                roadMat, true);

            // Coastal beachfront & ocean along the southern edge (-Z)
            float beachDepth = 45f;
            float oceanDepth = 260f;
            float coastWidth = totalWidth + 240f;

            CreateBox("Aurelia_Beachfront", _cityRoot,
                new Vector3(0f, -0.35f, originOffset.z - beachDepth * 0.5f),
                new Vector3(coastWidth, 0.5f, beachDepth),
                sandMat, true);

            CreateBox("Aurelia_Ocean", _cityRoot,
                new Vector3(0f, -0.75f, originOffset.z - beachDepth - oceanDepth * 0.5f),
                new Vector3(coastWidth + 200f, 0.5f, oceanDepth),
                oceanMat, false);

            // Road lane markings
            Transform markingsRoot = new GameObject("RoadMarkings").transform;
            markingsRoot.SetParent(_cityRoot, false);
            BuildRoadMarkings(markingsRoot, cols, rows, cellStep, roadWidth, totalWidth, totalDepth, originOffset, lineMat);

            // Generate district blocks
            Transform blocksRoot = new GameObject("CityBlocks").transform;
            blocksRoot.SetParent(_cityRoot, false);

            for (int c = 0; c < cols; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    DistrictType districtType = DetermineDistrict(c, r, cols, rows);
                    DistrictDefinition def = AureliaBayDistricts.GetDefinition(districtType);

                    float centerX = originOffset.x + roadWidth + c * cellStep + blockSize * 0.5f;
                    float centerZ = originOffset.z + roadWidth + r * cellStep + blockSize * 0.5f;
                    Vector3 blockCenter = new Vector3(centerX, 0f, centerZ);

                    Transform blockObj = new GameObject($"Block_{c}_{r}_{districtType}").transform;
                    blockObj.SetParent(blocksRoot, false);
                    blockObj.position = blockCenter;

                    // Sidewalk pad
                    CreateBox("Sidewalk", blockObj,
                        new Vector3(0f, 0.1f, 0f),
                        new Vector3(blockSize, 0.2f, blockSize),
                        sidewalkMat, true);

                    if (districtType == DistrictType.EmeraldPark)
                    {
                        BuildParkBlock(blockObj, blockSize - sidewalkWidth * 2f, grassMat, trunkMat, leafMat);
                    }
                    else
                    {
                        BuildUrbanBlock(blockObj, def, blockSize - sidewalkWidth * 2f, gpuInstancing);
                    }

                    // Add coastal palm trees along the southern beachfront row
                    if (r == 0)
                    {
                        BuildPalmTree(blockObj, new Vector3(-blockSize * 0.35f, 0.2f, -blockSize * 0.5f - 2.5f), trunkMat, leafMat);
                        BuildPalmTree(blockObj, new Vector3(blockSize * 0.35f, 0.2f, -blockSize * 0.5f - 2.5f), trunkMat, leafMat);
                    }
                }
            }

            // Set clean central intersection spawn points
            float midRoadX = originOffset.x + (cols / 2) * cellStep + roadWidth * 0.5f;
            float midRoadZ = originOffset.z + (rows / 2) * cellStep + roadWidth * 0.5f;
            PlayerSpawnPoint = new Vector3(midRoadX - roadWidth * 0.6f, 0.5f, midRoadZ - roadWidth * 0.6f);
            VehicleSpawnPoint = new Vector3(midRoadX, 0.5f, midRoadZ);
        }

        public void ClearCity()
        {
            if (_cityRoot != null)
            {
                if (Application.isPlaying)
                    Destroy(_cityRoot.gameObject);
                else
                    DestroyImmediate(_cityRoot.gameObject);
                _cityRoot = null;
            }
        }

        public DistrictType DetermineDistrict(int col, int row, int cols, int rows)
        {
            if (row == 0)
                return DistrictType.NeonBeachfront;

            if (col == cols - 1 && row <= 2)
                return DistrictType.HarborDocks;

            if (col == cols / 2 && row == rows / 2)
                return DistrictType.EmeraldPark;

            if (row >= rows - 2)
                return DistrictType.PalmHillsResidential;

            return DistrictType.DowntownCommercial;
        }

        private void BuildRoadMarkings(
            Transform parent, int cols, int rows, float cellStep, float roadWidth,
            float totalWidth, float totalDepth, Vector3 originOffset, Material lineMat)
        {
            for (int c = 0; c <= cols; c++)
            {
                float x = originOffset.x + c * cellStep + roadWidth * 0.5f;
                CreateBox($"VLine_{c}", parent,
                    new Vector3(x, 0.015f, 0f),
                    new Vector3(0.28f, 0.02f, totalDepth - 4f),
                    lineMat, false);
            }

            for (int r = 0; r <= rows; r++)
            {
                float z = originOffset.z + r * cellStep + roadWidth * 0.5f;
                CreateBox($"HLine_{r}", parent,
                    new Vector3(0f, 0.015f, z),
                    new Vector3(totalWidth - 4f, 0.02f, 0.28f),
                    lineMat, false);
            }
        }

        private void BuildParkBlock(Transform blockObj, float usableSize, Material grassMat, Material trunkMat, Material leafMat)
        {
            CreateBox("ParkLawn", blockObj,
                new Vector3(0f, 0.22f, 0f),
                new Vector3(usableSize, 0.1f, usableSize),
                grassMat, true);

            float offset = usableSize * 0.32f;
            BuildPalmTree(blockObj, new Vector3(-offset, 0.25f, -offset), trunkMat, leafMat);
            BuildPalmTree(blockObj, new Vector3(offset, 0.25f, -offset), trunkMat, leafMat);
            BuildPalmTree(blockObj, new Vector3(-offset, 0.25f, offset), trunkMat, leafMat);
            BuildPalmTree(blockObj, new Vector3(offset, 0.25f, offset), trunkMat, leafMat);
        }

        private void BuildUrbanBlock(Transform blockObj, DistrictDefinition def, float usableSize, bool gpuInstancing)
        {
            Material mainMat = GetOrCreateMaterial($"Mat_{def.type}_Main", def.primaryBuildingColor, 0.25f, gpuInstancing);
            Material accentMat = GetOrCreateMaterial($"Mat_{def.type}_Accent", def.accentColor, 0.55f, gpuInstancing);

            int slots = Mathf.Max(1, def.buildingsPerBlock);
            int subGrid = slots > 2 ? 2 : slots;
            float subSize = usableSize / subGrid;
            float margin = 2.0f;

            int built = 0;
            for (int gx = 0; gx < subGrid; gx++)
            {
                for (int gz = 0; gz < subGrid; gz++)
                {
                    if (built >= slots) return;

                    float width = Mathf.Max(6f, subSize - margin * 2f);
                    float depth = Mathf.Max(6f, subSize - margin * 2f);
                    float height = Random.Range(def.minBuildingHeight, def.maxBuildingHeight);

                    float posX = -usableSize * 0.5f + subSize * (gx + 0.5f);
                    float posZ = -usableSize * 0.5f + subSize * (gz + 0.5f);

                    CreateBox($"Building_{built}", blockObj,
                        new Vector3(posX, 0.2f + height * 0.5f, posZ),
                        new Vector3(width, height, depth),
                        mainMat, true);

                    // Rooftop neon/architectural trim strip
                    CreateBox($"Trim_{built}", blockObj,
                        new Vector3(posX, 0.2f + height + 0.35f, posZ),
                        new Vector3(width * 0.96f, 0.7f, depth * 0.96f),
                        accentMat, false);

                    built++;
                }
            }
        }

        private void BuildPalmTree(Transform parent, Vector3 localPos, Material trunkMat, Material leafMat)
        {
            Transform tree = new GameObject("PalmTree").transform;
            tree.SetParent(parent, false);
            tree.localPosition = localPos;

            CreateBox("Trunk", tree, new Vector3(0f, 3.2f, 0f), new Vector3(0.45f, 6.4f, 0.45f), trunkMat, true);
            CreateBox("CanopyA", tree, new Vector3(0f, 6.6f, 0f), new Vector3(3.8f, 0.45f, 1.2f), leafMat, false);
            CreateBox("CanopyB", tree, new Vector3(0f, 6.6f, 0f), new Vector3(1.2f, 0.45f, 3.8f), leafMat, false);
        }

        private GameObject CreateBox(string objName, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = objName;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;

            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null && mat != null)
            {
                renderer.sharedMaterial = mat;
            }

            if (!keepCollider)
            {
                Collider col = go.GetComponent<Collider>();
                if (col != null)
                {
                    if (Application.isPlaying) Destroy(col);
                    else DestroyImmediate(col);
                }
            }

            return go;
        }

        private Material GetOrCreateMaterial(string key, Color color, float smoothness, bool gpuInstancing)
        {
            if (_materialCache.TryGetValue(key, out Material cached) && cached != null)
                return cached;

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            Material mat = new Material(shader)
            {
                name = key,
                enableInstancing = gpuInstancing
            };

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", color);

            if (mat.HasProperty("_Smoothness"))
                mat.SetFloat("_Smoothness", smoothness);

            _materialCache[key] = mat;
            return mat;
        }
    }
}
