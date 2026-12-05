using System.Collections.Generic;
using UnityEngine;
using TheParadise.Core;

namespace TheParadise.World
{
    /// <summary>
    /// Expands Aurelia Bay in v0.4 with:
    /// - Scenic perimeter coastal highway ring
    /// - Northern & western countryside hills
    /// - Southern ocean pier & boardwalk
    /// - Streetlamps, neon billboards, park fountain, and harbor shipping containers
    /// - 4 Enterable Interiors: Safehouse, Garage, 24/7 Mini-Mart, and Neon Lounge
    /// </summary>
    public class CityEnvironmentExpander : MonoBehaviour
    {
        private readonly Dictionary<string, Material> _matCache = new Dictionary<string, Material>();

        public List<GameObject> BuildExpandedWorld(GameConfig config, Vector3 centerAnchor)
        {
            List<GameObject> streamZones = new List<GameObject>();

            int cols = config != null ? config.gridColumns : 6;
            int rows = config != null ? config.gridRows : 6;
            float blockSize = config != null ? config.blockSize : 48f;
            float roadWidth = config != null ? config.roadWidth : 14f;
            float cellStep = blockSize + roadWidth;
            float totalW = cols * cellStep + roadWidth;
            float totalD = rows * cellStep + roadWidth;

            Transform envRoot = new GameObject("AureliaBay_v04_Expansion").transform;

            // 1. Coastal Pier extending into southern ocean
            GameObject pierZone = BuildCoastalPier(envRoot, totalD);
            streamZones.Add(pierZone);

            // 2. Countryside hills & scenic perimeter highway on North/West/East
            BuildCountrysideAndHighway(envRoot, totalW, totalD);

            // 3. Urban Street Detail (Streetlamps, Neon Billboards, Harbor Containers, Park Fountain)
            GameObject detailZone = BuildUrbanDetails(envRoot, cols, rows, cellStep, totalW, totalD);
            streamZones.Add(detailZone);

            // 4. All 4 Enterable Starter Pack Interiors (Safehouse, Garage, 24/7 Mini-Mart, Neon Lounge)
            BuildStarterPackInteriors(envRoot, centerAnchor);

            return streamZones;
        }

        private GameObject BuildCoastalPier(Transform parent, float totalD)
        {
            GameObject pier = new GameObject("Zone_CoastalPier");
            pier.transform.SetParent(parent, false);
            pier.transform.position = new Vector3(0f, 0f, -totalD * 0.5f - 60f);

            Material woodMat = GetMat("Pier_Wood", new Color(0.52f, 0.36f, 0.22f), 0.1f);
            Material neonPink = GetMat("Pier_NeonPink", new Color(1f, 0.22f, 0.62f), 0.7f);
            Material poleMat = GetMat("Pier_Pole", new Color(0.22f, 0.24f, 0.28f), 0.4f);

            CreateBox("PierDeck", pier.transform, new Vector3(0f, 0.6f, -35f), new Vector3(14f, 0.5f, 110f), woodMat, true);
            CreateBox("PierArchLeft", pier.transform, new Vector3(-6.2f, 4.2f, 15f), new Vector3(0.6f, 7.2f, 0.6f), poleMat, true);
            CreateBox("PierArchRight", pier.transform, new Vector3(6.2f, 4.2f, 15f), new Vector3(0.6f, 7.2f, 0.6f), poleMat, true);
            CreateBox("PierNeonSign", pier.transform, new Vector3(0f, 7.6f, 15f), new Vector3(13.2f, 1.3f, 0.5f), neonPink, false);

            return pier;
        }

        private void BuildCountrysideAndHighway(Transform parent, float totalW, float totalD)
        {
            Transform natureRoot = new GameObject("Countryside_And_Highway").transform;
            natureRoot.SetParent(parent, false);

            Material highwayMat = GetMat("Highway_Asphalt", new Color(0.16f, 0.17f, 0.19f), 0.18f);
            Material hillMat = GetMat("Countryside_Hill", new Color(0.24f, 0.46f, 0.24f), 0.05f);
            Material cliffMat = GetMat("Countryside_Rock", new Color(0.42f, 0.39f, 0.35f), 0.08f);

            float ringOffset = 22f;
            float hwWidth = 18f;

            // North, West, East outer highway ring
            CreateBox("North_Highway", natureRoot, new Vector3(0f, -0.22f, totalD * 0.5f + ringOffset), new Vector3(totalW + ringOffset * 2f + hwWidth, 0.5f, hwWidth), highwayMat, true);
            CreateBox("West_Highway", natureRoot, new Vector3(-totalW * 0.5f - ringOffset, -0.22f, 0f), new Vector3(hwWidth, 0.5f, totalD + ringOffset * 2f), highwayMat, true);
            CreateBox("East_Highway", natureRoot, new Vector3(totalW * 0.5f + ringOffset, -0.22f, 0f), new Vector3(hwWidth, 0.5f, totalD + ringOffset * 2f), highwayMat, true);

            // Rolling countryside hills behind Palm Hills (North) & West
            for (int i = -3; i <= 3; i++)
            {
                float hillH = 18f + Mathf.Abs(i % 3) * 11f;
                CreateBox($"NorthHill_{i}", natureRoot,
                    new Vector3(i * 68f, hillH * 0.45f, totalD * 0.5f + 78f),
                    new Vector3(74f, hillH, 62f),
                    i % 2 == 0 ? hillMat : cliffMat, true);
            }

            for (int i = -2; i <= 2; i++)
            {
                float hillH = 14f + Mathf.Abs(i % 2) * 9f;
                CreateBox($"WestHill_{i}", natureRoot,
                    new Vector3(-totalW * 0.5f - 78f, hillH * 0.45f, i * 74f),
                    new Vector3(60f, hillH, 76f),
                    hillMat, true);
            }
        }

        private GameObject BuildUrbanDetails(Transform parent, int cols, int rows, float cellStep, float totalW, float totalD)
        {
            GameObject details = new GameObject("Zone_UrbanDetails");
            details.transform.SetParent(parent, false);

            Material poleMat = GetMat("Lamp_Pole", new Color(0.22f, 0.24f, 0.26f), 0.4f);
            Material bulbMat = GetMat("Lamp_Glow", new Color(1.0f, 0.92f, 0.65f), 0.9f);
            Material containerRed = GetMat("Container_Red", new Color(0.75f, 0.18f, 0.18f), 0.25f);
            Material containerBlue = GetMat("Container_Blue", new Color(0.16f, 0.38f, 0.68f), 0.25f);
            Material waterMat = GetMat("Fountain_Water", new Color(0.15f, 0.72f, 0.92f), 0.85f);
            Material stoneMat = GetMat("Fountain_Stone", new Color(0.78f, 0.76f, 0.72f), 0.15f);

            // Streetlamps along central avenues
            for (int i = -2; i <= 2; i++)
            {
                float z = i * cellStep;
                BuildStreetLamp(details.transform, new Vector3(-9f, 0f, z), poleMat, bulbMat);
                BuildStreetLamp(details.transform, new Vector3(9f, 0f, z), poleMat, bulbMat);
            }

            // Harbor shipping containers on East edge
            float harborX = totalW * 0.5f - 18f;
            for (int i = 0; i < 6; i++)
            {
                CreateBox($"HarborContainer_{i}", details.transform,
                    new Vector3(harborX, 1.5f, -totalD * 0.25f + i * 11f),
                    new Vector3(3.0f, 3.0f, 7.5f),
                    i % 2 == 0 ? containerRed : containerBlue, true);
            }

            // Bayview Central Park Fountain
            CreateBox("ParkFountain_Base", details.transform, new Vector3(0f, 0.6f, 0f), new Vector3(7.5f, 0.8f, 7.5f), stoneMat, true);
            CreateBox("ParkFountain_Water", details.transform, new Vector3(0f, 1.05f, 0f), new Vector3(6.2f, 0.25f, 6.2f), waterMat, false);

            return details;
        }

        private void BuildStreetLamp(Transform parent, Vector3 pos, Material poleMat, Material bulbMat)
        {
            Transform lamp = new GameObject("StreetLamp").transform;
            lamp.SetParent(parent, false);
            lamp.position = pos;
            CreateBox("Pole", lamp, new Vector3(0f, 3.5f, 0f), new Vector3(0.24f, 7.0f, 0.24f), poleMat, true);
            CreateBox("LightHead", lamp, new Vector3(0f, 7.1f, 0f), new Vector3(0.8f, 0.25f, 0.8f), bulbMat, false);
        }

        private void BuildStarterPackInteriors(Transform parent, Vector3 centerAnchor)
        {
            Transform interiorsRoot = new GameObject("AureliaBay_StarterInteriors").transform;
            interiorsRoot.SetParent(parent, false);

            // 4 exterior landmarks clustered around central Aurelia Bay for easy testing & gameplay
            BuildEnterableLocation(interiorsRoot, "Anurag Safehouse",
                centerAnchor + new Vector3(-22f, 0f, -14f),
                new Vector3(0f, -60f, 0f),
                new Color(0.95f, 0.72f, 0.22f),
                TerminalServiceType.SafehouseRest,
                "AARAM KARO / SAVE (SAFEHOUSE)");

            BuildEnterableLocation(interiorsRoot, "Aurelia Garage",
                centerAnchor + new Vector3(22f, 0f, -14f),
                new Vector3(60f, -60f, 0f),
                new Color(0.15f, 0.78f, 0.95f),
                TerminalServiceType.GarageCycleVehicle,
                "GARAGE TERMINAL (ALL CARS & BIKES)");

            BuildEnterableLocation(interiorsRoot, "24/7 Mini-Mart",
                centerAnchor + new Vector3(-22f, 0f, 18f),
                new Vector3(120f, -60f, 0f),
                new Color(0.20f, 0.85f, 0.42f),
                TerminalServiceType.MiniMartCounter,
                "24/7 MINI-MART COUNTER");

            BuildEnterableLocation(interiorsRoot, "Neon Bay Lounge",
                centerAnchor + new Vector3(22f, 0f, 18f),
                new Vector3(180f, -60f, 0f),
                new Color(1.0f, 0.22f, 0.65f),
                TerminalServiceType.NeonLoungeHost,
                "NEON LOUNGE CONTACT");
        }

        private void BuildEnterableLocation(
            Transform parent, string locName, Vector3 exteriorPos, Vector3 interiorPos,
            Color accentColor, TerminalServiceType serviceType, string terminalPrompt)
        {
            Material signMat = GetMat($"Sign_{locName}", accentColor, 0.75f);
            Material floorMat = GetMat($"Floor_{locName}", new Color(0.20f, 0.22f, 0.26f), 0.25f);
            Material wallMat = GetMat($"Wall_{locName}", new Color(0.14f, 0.16f, 0.20f), 0.15f);

            // 1. Exterior glowing doorway marker & landmark kiosk
            Transform extMarker = new GameObject($"ExteriorPortal_{locName}").transform;
            extMarker.SetParent(parent, false);
            extMarker.position = exteriorPos;

            CreateBox("DoorSign", extMarker, new Vector3(0f, 3.2f, 0f), new Vector3(4.2f, 0.85f, 0.4f), signMat, false);
            GameObject enterPad = CreateBox("EnterTrigger", extMarker, new Vector3(0f, 0.15f, 0f), new Vector3(2.8f, 0.2f, 2.8f), signMat, true);
            enterPad.GetComponent<BoxCollider>().isTrigger = true;

            Transform exteriorReturnPt = new GameObject("ExteriorReturnPoint").transform;
            exteriorReturnPt.SetParent(extMarker, false);
            exteriorReturnPt.localPosition = new Vector3(0f, 0.4f, -3.2f);

            // 2. Interior 3D Room (GTA-style subspace, disabled until entered)
            GameObject room = new GameObject($"InteriorRoom_{locName}");
            room.transform.SetParent(parent, false);
            room.transform.position = interiorPos;

            // Floor, ceiling, and 4 walls
            CreateBox("Floor", room.transform, new Vector3(0f, -0.25f, 0f), new Vector3(16f, 0.5f, 16f), floorMat, true);
            CreateBox("Ceiling", room.transform, new Vector3(0f, 4.75f, 0f), new Vector3(16f, 0.5f, 16f), wallMat, true);
            CreateBox("WallNorth", room.transform, new Vector3(0f, 2.25f, 8f), new Vector3(16f, 5f, 0.5f), wallMat, true);
            CreateBox("WallSouth", room.transform, new Vector3(0f, 2.25f, -8f), new Vector3(16f, 5f, 0.5f), wallMat, true);
            CreateBox("WallEast", room.transform, new Vector3(8f, 2.25f, 0f), new Vector3(0.5f, 5f, 16f), wallMat, true);
            CreateBox("WallWest", room.transform, new Vector3(-8f, 2.25f, 0f), new Vector3(0.5f, 5f, 16f), wallMat, true);
            CreateBox("AccentLightStrip", room.transform, new Vector3(0f, 4.2f, 7.5f), new Vector3(10f, 0.35f, 0.35f), signMat, false);

            // Interior spawn point & exit portal
            Transform interiorSpawnPt = new GameObject("InteriorSpawnPoint").transform;
            interiorSpawnPt.SetParent(room.transform, false);
            interiorSpawnPt.localPosition = new Vector3(0f, 0.4f, -4.5f);

            GameObject exitPad = CreateBox("ExitTrigger", room.transform, new Vector3(0f, 0.15f, -6.5f), new Vector3(2.8f, 0.2f, 2.2f), signMat, true);
            exitPad.GetComponent<BoxCollider>().isTrigger = true;

            // Service counter / bed / terminal inside room
            GameObject serviceObj = CreateBox("ServiceTerminal", room.transform, new Vector3(0f, 0.75f, 4.2f), new Vector3(3.4f, 1.5f, 1.4f), signMat, true);
            ShopServiceTerminal terminal = serviceObj.AddComponent<ShopServiceTerminal>();
            terminal.Configure(serviceType, terminalPrompt);

            // Wire Enter & Exit Portals
            InteriorPortal enterPortal = enterPad.AddComponent<InteriorPortal>();
            enterPortal.Configure(locName, false, interiorSpawnPt, room);

            InteriorPortal exitPortal = exitPad.AddComponent<InteriorPortal>();
            exitPortal.Configure(locName, true, exteriorReturnPt, room);

            // Interior room stays inactive until Anurag enters (zero wasted mobile draw calls!)
            room.SetActive(false);
        }

        private GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat, bool keepCollider)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mat != null) mr.sharedMaterial = mat;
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

        private Material GetMat(string key, Color color, float smoothness)
        {
            if (_matCache.TryGetValue(key, out Material cached) && cached != null) return cached;
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader) { name = key, enableInstancing = true };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            _matCache[key] = mat;
            return mat;
        }
    }
}
