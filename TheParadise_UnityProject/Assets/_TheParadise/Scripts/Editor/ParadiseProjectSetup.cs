#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TheParadise.AI;
using TheParadise.Audio;
using TheParadise.Cinematics;
using TheParadise.Core;
using TheParadise.Gameplay;
using TheParadise.Graphics;
using TheParadise.Player;
using TheParadise.UI;
using TheParadise.Vehicles;
using TheParadise.World;

namespace TheParadise.Editor
{
    /// <summary>
    /// One-click studio setup tool for THE PARADISE.
    /// Supports v0.1 (City), v0.2 (Anurag + Touch Controls), and v0.3 (All Cars & Bikes + Driving HUD).
    /// </summary>
    public static class ParadiseProjectSetup
    {
        private const string ConfigAssetPath = "Assets/_TheParadise/ScriptableObjects/ParadiseGameConfig.asset";
        private const string SceneV01Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.1.unity";
        private const string SceneV02Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.2.unity";
        private const string SceneV03Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.3.unity";
        private const string SceneV04Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.4.unity";
        private const string SceneV05Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.5.unity";
        private const string SceneV06Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.6.unity";
        private const string SceneV07Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.7.unity";
        private const string SceneV08Path = "Assets/_TheParadise/Scenes/AureliaBay_v0.8.unity";
        private const string SceneV10Path = "Assets/_TheParadise/Scenes/AureliaBay_v1.0_Release.unity";

        [MenuItem("THE PARADISE/1. Setup Project & Build v0.1 Scene")]
        public static void SetupAndBuildPrototypeScene()
        {
            ConfigureAndroidPlayerSettings();
            GameConfig config = EnsureGameConfig();
            BuildBaseCityScene(config, out _, out _, out Camera mainCam);
            if (mainCam != null && mainCam.GetComponent<PrototypeFlyCamera>() == null)
                mainCam.gameObject.AddComponent<PrototypeFlyCamera>();
            SaveAndRegisterScene(SceneV01Path);
            Debug.Log("[THE PARADISE] v0.1 City Prototype ready!");
        }

        [MenuItem("THE PARADISE/2. Build v0.2 Playable Scene (Anurag + Touch Controls)")]
        public static void SetupAndBuildV02PlayableScene()
        {
            BuildPlayerScene(false, false, false, false, false, false, SceneV02Path);
            Debug.Log("[THE PARADISE] v0.2 Playable Scene ready!");
        }

        [MenuItem("THE PARADISE/3. Build v0.3 Playable Scene (All Cars & Bikes + Driving HUD)")]
        public static void SetupAndBuildV03VehicleScene()
        {
            BuildPlayerScene(true, false, false, false, false, false, SceneV03Path);
            Debug.Log("[THE PARADISE] v0.3 Vehicle Scene (All Cars & Bikes) ready!");
        }

        [MenuItem("THE PARADISE/4. Build v0.4 Playable Scene (Expanded City + 4 Interiors)")]
        public static void SetupAndBuildV04ExpandedScene()
        {
            BuildPlayerScene(true, true, false, false, false, false, SceneV04Path);
            Debug.Log("[THE PARADISE] v0.4 Expanded City + 4 Interiors ready!");
        }

        [MenuItem("THE PARADISE/5. Build v0.5 Playable Scene (Bustling Metro NPCs + Traffic AI)")]
        public static void SetupAndBuildV05NpcScene()
        {
            BuildPlayerScene(true, true, true, false, false, false, SceneV05Path);
            Debug.Log("[THE PARADISE] v0.5 Bustling Metro Rush ready!");
        }

        [MenuItem("THE PARADISE/6. Build v0.6 Playable Scene (Missions + Police + Minimap + Save)")]
        public static void SetupAndBuildV06GameplayScene()
        {
            BuildPlayerScene(true, true, true, true, false, false, SceneV06Path);
            Debug.Log("[THE PARADISE] v0.6 Gameplay Scene ready!");
        }

        [MenuItem("THE PARADISE/7. Build v0.7 Playable Scene (Cinematics + Hindi VO + Heroic Audio)")]
        public static void SetupAndBuildV07CinematicScene()
        {
            BuildPlayerScene(true, true, true, true, true, false, SceneV07Path);
            Debug.Log("[THE PARADISE] v0.7 Cinematics & Audio Scene ready!");
        }

        [MenuItem("THE PARADISE/8. Build v0.8 Playable Scene (Graphics Presets + Noon-to-Night + Monsoon)")]
        public static void SetupAndBuildV08OptimizedScene()
        {
            BuildPlayerScene(true, true, true, true, true, true, SceneV08Path);
            Debug.Log("[THE PARADISE] v0.8 Graphics Presets & Weather ready!");
        }

        [MenuItem("THE PARADISE/10a. Build v1.0 Complete Release Scene")]
        public static void SetupAndBuildV10ReleaseScene()
        {
            BuildPlayerScene(true, true, true, true, true, true, SceneV10Path);
            Debug.Log("[THE PARADISE] v1.0 Complete Release Scene (AureliaBay_v1.0_Release.unity) built!");
        }

        private static void BuildPlayerScene(bool includeVehicles, bool includeExpandedInteriors, bool includeNpcTraffic, bool includeGameplaySystems, bool includeCinematicsAudio, bool includeGraphicsWeather, string targetScenePath)
        {
            ConfigureAndroidPlayerSettings();
            GameConfig config = EnsureGameConfig();
            BuildBaseCityScene(config, out CityBlockGenerator generator, out _, out Camera mainCam);

            Vector3 spawnPos = generator.PlayerSpawnPoint + new Vector3(0f, 1.0f, 0f);
            GameObject anurag = BuildAnuragCharacter(
                spawnPos, mainCam,
                out PlayerInputState inputState,
                out VehicleInputState vehicleInputState,
                out AnuragController controller,
                out PlayerInteractionSystem interaction,
                out Transform visualRoot);

            ThirdPersonCameraController onFootCam = null;
            VehicleCameraController vehicleCam = null;

            if (mainCam != null)
            {
                onFootCam = mainCam.gameObject.AddComponent<ThirdPersonCameraController>();
                SerializedObject camSO = new SerializedObject(onFootCam);
                camSO.FindProperty("target").objectReferenceValue = anurag.transform;
                camSO.FindProperty("inputState").objectReferenceValue = inputState;
                camSO.ApplyModifiedPropertiesWithoutUndo();

                vehicleCam = mainCam.gameObject.AddComponent<VehicleCameraController>();
                vehicleCam.enabled = false;
            }

            PlayerVehicleBridge vehicleBridge = anurag.AddComponent<PlayerVehicleBridge>();
            SerializedObject bridgeSO = new SerializedObject(vehicleBridge);
            bridgeSO.FindProperty("playerController").objectReferenceValue = controller;
            bridgeSO.FindProperty("characterController").objectReferenceValue = anurag.GetComponent<CharacterController>();
            bridgeSO.FindProperty("playerInput").objectReferenceValue = inputState;
            bridgeSO.FindProperty("vehicleInput").objectReferenceValue = vehicleInputState;
            bridgeSO.FindProperty("playerVisualRoot").objectReferenceValue = visualRoot;
            bridgeSO.FindProperty("onFootCamera").objectReferenceValue = onFootCam;
            bridgeSO.FindProperty("vehicleCamera").objectReferenceValue = vehicleCam;
            bridgeSO.ApplyModifiedPropertiesWithoutUndo();

            BuildMobileTouchHUD(inputState, vehicleInputState, vehicleBridge, anurag.transform, controller, interaction);

            if (includeVehicles)
            {
                SpawnAllVehicleShowcase(generator.VehicleSpawnPoint);
            }

            if (includeExpandedInteriors)
            {
                GameObject expanderObj = new GameObject("CityEnvironmentExpander");
                CityEnvironmentExpander expander = expanderObj.AddComponent<CityEnvironmentExpander>();
                var zones = expander.BuildExpandedWorld(config, generator.VehicleSpawnPoint);
                WorldZoneStreamer streamer = expanderObj.AddComponent<WorldZoneStreamer>();
                streamer.Configure(anurag.transform, config != null ? config.zoneStreamDistance : 180f, zones);
            }

            if (includeNpcTraffic)
            {
                GameObject aiObj = new GameObject("NpcSimulationManager");
                CityWaypointGraph graph = aiObj.AddComponent<CityWaypointGraph>();
                NpcSimulationManager sim = aiObj.AddComponent<NpcSimulationManager>();
                sim.Configure(config, anurag.transform, graph);
            }

            if (includeGameplaySystems)
            {
                SetupGameplaySystems(anurag.transform, generator.VehicleSpawnPoint);
            }

            if (includeCinematicsAudio)
            {
                SetupCinematicsAndAudio(anurag.transform, mainCam, onFootCam, controller);
            }

            if (includeGraphicsWeather)
            {
                SetupGraphicsAndWeather(config, mainCam);
            }

            SaveAndRegisterScene(targetScenePath);
        }

        private static void SpawnAllVehicleShowcase(Vector3 anchorPos)
        {
            Transform vehiclesRoot = new GameObject("AureliaBay_Vehicles").transform;
            VehicleArchetype[] allTypes =
            {
                VehicleArchetype.MuscleCar,
                VehicleArchetype.SportsCoupe,
                VehicleArchetype.OffRoadSUV,
                VehicleArchetype.CitySedan,
                VehicleArchetype.StreetSuperbike,
                VehicleArchetype.HeavyCruiserBike,
                VehicleArchetype.StuntDirtBike
            };

            for (int i = 0; i < allTypes.Length; i++)
            {
                Vector3 pos = anchorPos + new Vector3((i - 3) * 5.2f, 0.9f, 6.5f);
                CreateProceduralVehicle(allTypes[i], pos, vehiclesRoot);
            }
        }

        private static void CreateProceduralVehicle(VehicleArchetype type, Vector3 position, Transform parent)
        {
            VehicleSpec spec = VehicleCatalog.GetSpec(type);
            GameObject root = new GameObject($"Vehicle_{type}");
            root.transform.SetParent(parent, false);
            root.transform.position = position;

            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.mass = spec.mass;

            BoxCollider col = root.AddComponent<BoxCollider>();
            col.size = new Vector3(spec.bodySize.x, spec.bodySize.y + 0.35f, spec.bodySize.z);
            col.center = new Vector3(0f, 0.55f, 0f);

            Transform chassis = new GameObject("Chassis_Visual").transform;
            chassis.SetParent(root.transform, false);

            Material bodyMat = CreateUrpMat($"Mat_{type}_Body", spec.primaryColor);
            Material accentMat = CreateUrpMat($"Mat_{type}_Accent", spec.accentColor);
            Material tireMat = CreateUrpMat($"Mat_{type}_Tire", new Color(0.08f, 0.08f, 0.09f));
            Material glassMat = CreateUrpMat($"Mat_{type}_Glass", new Color(0.15f, 0.22f, 0.28f));

            // Main body
            CreateVisualPart("BodyBase", chassis, new Vector3(0f, 0.58f, 0f), spec.bodySize, bodyMat);
            // Accent stripe / fairing
            CreateVisualPart("AccentTrim", chassis, new Vector3(0f, 0.58f + spec.bodySize.y * 0.45f, 0f),
                new Vector3(spec.bodySize.x * 0.86f, 0.14f, spec.bodySize.z * 0.92f), accentMat);

            if (!spec.isMotorcycle)
            {
                // Cabin for cars
                CreateVisualPart("Cabin", chassis, new Vector3(0f, 0.58f + spec.bodySize.y * 0.72f, -0.15f),
                    new Vector3(spec.bodySize.x * 0.82f, spec.bodySize.y * 0.62f, spec.bodySize.z * 0.48f), glassMat);
            }
            else
            {
                // Handlebar & windscreen for motorcycles
                CreateVisualPart("Handlebar", chassis, new Vector3(0f, 1.05f, spec.bodySize.z * 0.26f),
                    new Vector3(0.86f, 0.08f, 0.10f), accentMat);
                CreateVisualPart("Visor", chassis, new Vector3(0f, 1.02f, spec.bodySize.z * 0.34f),
                    new Vector3(0.42f, 0.32f, 0.12f), glassMat);
            }

            // Build visual wheels
            Transform[] wheelVisuals;
            Transform[] frontPivots;
            float wheelY = 0.36f;

            if (!spec.isMotorcycle)
            {
                float wx = spec.bodySize.x * 0.50f;
                float wz = spec.bodySize.z * 0.34f;
                Vector3[] wPos =
                {
                    new Vector3(-wx, wheelY,  wz),
                    new Vector3( wx, wheelY,  wz),
                    new Vector3(-wx, wheelY, -wz),
                    new Vector3( wx, wheelY, -wz)
                };

                wheelVisuals = new Transform[4];
                frontPivots = new Transform[2];

                for (int i = 0; i < 4; i++)
                {
                    Transform pivot = new GameObject($"WheelPivot_{i}").transform;
                    pivot.SetParent(root.transform, false);
                    pivot.localPosition = wPos[i];
                    GameObject wheelMesh = CreateVisualPart("Tire", pivot, Vector3.zero, new Vector3(0.28f, 0.68f, 0.68f), tireMat);
                    wheelVisuals[i] = wheelMesh.transform;
                    if (i < 2) frontPivots[i] = pivot;
                }
            }
            else
            {
                float wz = spec.bodySize.z * 0.38f;
                wheelVisuals = new Transform[2];
                frontPivots = new Transform[1];

                Transform frontPivot = new GameObject("FrontWheelPivot").transform;
                frontPivot.SetParent(root.transform, false);
                frontPivot.localPosition = new Vector3(0f, wheelY, wz);
                wheelVisuals[0] = CreateVisualPart("FrontTire", frontPivot, Vector3.zero, new Vector3(0.20f, 0.68f, 0.68f), tireMat).transform;
                frontPivots[0] = frontPivot;

                Transform rearPivot = new GameObject("RearWheelPivot").transform;
                rearPivot.SetParent(root.transform, false);
                rearPivot.localPosition = new Vector3(0f, wheelY, -wz);
                wheelVisuals[1] = CreateVisualPart("RearTire", rearPivot, Vector3.zero, new Vector3(0.24f, 0.68f, 0.68f), tireMat).transform;
            }

            Transform exitPt = new GameObject("ExitPoint").transform;
            exitPt.SetParent(root.transform, false);
            exitPt.localPosition = new Vector3(-(spec.bodySize.x * 0.5f + 1.35f), 0.2f, 0f);

            VehicleController vc = root.AddComponent<VehicleController>();
            vc.Initialize(type, chassis, wheelVisuals, frontPivots, exitPt);
            SerializedObject vcSO = new SerializedObject(vc);
            vcSO.FindProperty("archetype").enumValueIndex = (int)type;
            vcSO.FindProperty("chassisVisual").objectReferenceValue = chassis;
            vcSO.FindProperty("exitPoint").objectReferenceValue = exitPt;
            SerializedProperty wheelsProp = vcSO.FindProperty("wheelVisuals");
            wheelsProp.arraySize = wheelVisuals.Length;
            for (int i = 0; i < wheelVisuals.Length; i++) wheelsProp.GetArrayElementAtIndex(i).objectReferenceValue = wheelVisuals[i];
            SerializedProperty pivotsProp = vcSO.FindProperty("frontWheelPivots");
            pivotsProp.arraySize = frontPivots.Length;
            for (int i = 0; i < frontPivots.Length; i++) pivotsProp.GetArrayElementAtIndex(i).objectReferenceValue = frontPivots[i];
            vcSO.ApplyModifiedPropertiesWithoutUndo();

            root.AddComponent<VehicleInteractable>();
        }

        private static void ConfigureAndroidPlayerSettings()
        {
            PlayerSettings.companyName = "TheParadiseStudio";
            PlayerSettings.productName = "THE PARADISE";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.theparadise.aureliabay");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        }

        private static GameConfig EnsureGameConfig()
        {
            string dir = Path.GetDirectoryName(ConfigAssetPath);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            GameConfig config = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigAssetPath);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<GameConfig>();
                AssetDatabase.CreateAsset(config, ConfigAssetPath);
                AssetDatabase.SaveAssets();
            }
            return config;
        }

        private static Scene BuildBaseCityScene(GameConfig config, out CityBlockGenerator generator, out CityWorldManager manager, out Camera mainCam)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.name = "Aurelia_SunLight";
                sun.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
                sun.color = new Color(1.0f, 0.94f, 0.84f);
                sun.intensity = 1.25f;
            }
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.68f, 0.84f, 0.94f);
            RenderSettings.fogStartDistance = 120f;
            RenderSettings.fogEndDistance = 420f;

            mainCam = Camera.main;
            if (mainCam != null) mainCam.farClipPlane = 600f;

            GameObject worldRoot = new GameObject("CityWorldManager");
            generator = worldRoot.AddComponent<CityBlockGenerator>();
            manager = worldRoot.AddComponent<CityWorldManager>();

            SerializedObject genSO = new SerializedObject(generator);
            genSO.FindProperty("config").objectReferenceValue = config;
            genSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject mgrSO = new SerializedObject(manager);
            mgrSO.FindProperty("gameConfig").objectReferenceValue = config;
            mgrSO.FindProperty("cityGenerator").objectReferenceValue = generator;
            mgrSO.ApplyModifiedPropertiesWithoutUndo();

            generator.GenerateCity();
            return scene;
        }

        private static GameObject BuildAnuragCharacter(
            Vector3 spawnPos, Camera mainCam,
            out PlayerInputState inputState,
            out VehicleInputState vehicleInputState,
            out AnuragController controller,
            out PlayerInteractionSystem interaction,
            out Transform visualRoot)
        {
            GameObject anurag = new GameObject("Anurag_Player");
            anurag.tag = "Player";
            anurag.transform.position = spawnPos;

            CharacterController cc = anurag.AddComponent<CharacterController>();
            cc.height = 1.9f;
            cc.radius = 0.42f;
            cc.center = new Vector3(0f, 0.95f, 0f);
            cc.stepOffset = 0.4f;

            inputState = anurag.AddComponent<PlayerInputState>();
            vehicleInputState = anurag.AddComponent<VehicleInputState>();
            controller = anurag.AddComponent<AnuragController>();
            interaction = anurag.AddComponent<PlayerInteractionSystem>();
            PlayerAnimationBridge animBridge = anurag.AddComponent<PlayerAnimationBridge>();

            visualRoot = new GameObject("Anurag_Visual").transform;
            visualRoot.SetParent(anurag.transform, false);

            Material jacketMat = CreateUrpMat("Anurag_Jacket", new Color(0.10f, 0.12f, 0.16f));
            Material accentMat = CreateUrpMat("Anurag_GoldTrim", new Color(0.95f, 0.72f, 0.20f));
            Material skinMat = CreateUrpMat("Anurag_Skin", new Color(0.76f, 0.56f, 0.42f));
            Material shadesMat = CreateUrpMat("Anurag_Shades", new Color(0.04f, 0.04f, 0.06f));
            Material pantsMat = CreateUrpMat("Anurag_Pants", new Color(0.16f, 0.19f, 0.24f));

            CreateVisualPart("Torso", visualRoot, new Vector3(0f, 1.18f, 0f), new Vector3(0.62f, 0.72f, 0.34f), jacketMat);
            CreateVisualPart("CollarTrim", visualRoot, new Vector3(0f, 1.52f, 0.04f), new Vector3(0.42f, 0.10f, 0.32f), accentMat);
            CreateVisualPart("Head", visualRoot, new Vector3(0f, 1.72f, 0f), new Vector3(0.32f, 0.34f, 0.32f), skinMat);
            CreateVisualPart("Sunglasses", visualRoot, new Vector3(0f, 1.74f, 0.15f), new Vector3(0.28f, 0.09f, 0.08f), shadesMat);
            CreateVisualPart("LeftArm", visualRoot, new Vector3(-0.42f, 1.16f, 0f), new Vector3(0.20f, 0.64f, 0.22f), jacketMat);
            CreateVisualPart("RightArm", visualRoot, new Vector3(0.42f, 1.16f, 0f), new Vector3(0.20f, 0.64f, 0.22f), jacketMat);
            CreateVisualPart("LeftLeg", visualRoot, new Vector3(-0.16f, 0.42f, 0f), new Vector3(0.24f, 0.84f, 0.26f), pantsMat);
            CreateVisualPart("RightLeg", visualRoot, new Vector3(0.16f, 0.42f, 0f), new Vector3(0.24f, 0.84f, 0.26f), pantsMat);

            SerializedObject ctrlSO = new SerializedObject(controller);
            ctrlSO.FindProperty("inputState").objectReferenceValue = inputState;
            ctrlSO.FindProperty("cameraTransform").objectReferenceValue = mainCam != null ? mainCam.transform : null;
            ctrlSO.FindProperty("visualRoot").objectReferenceValue = visualRoot;
            ctrlSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject animSO = new SerializedObject(animBridge);
            animSO.FindProperty("controller").objectReferenceValue = controller;
            animSO.FindProperty("visualRoot").objectReferenceValue = visualRoot;
            animSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject interSO = new SerializedObject(interaction);
            interSO.FindProperty("inputState").objectReferenceValue = inputState;
            interSO.ApplyModifiedPropertiesWithoutUndo();

            return anurag;
        }

        private static void BuildMobileTouchHUD(
            PlayerInputState inputState,
            VehicleInputState vehicleInputState,
            PlayerVehicleBridge vehicleBridge,
            Transform playerTransform,
            AnuragController controller,
            PlayerInteractionSystem interaction)
        {
            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            GameObject canvasObj = new GameObject("MobileHUD_Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            MobileHUDController hud = canvasObj.AddComponent<MobileHUDController>();
            PauseMenuController pauseMenu = canvasObj.AddComponent<PauseMenuController>();

            // Camera Swipe Pad
            GameObject camPadObj = new GameObject("CameraSwipePad");
            camPadObj.transform.SetParent(canvasObj.transform, false);
            RectTransform camPadRT = camPadObj.AddComponent<RectTransform>();
            camPadRT.anchorMin = new Vector2(0.35f, 0f);
            camPadRT.anchorMax = new Vector2(1f, 1f);
            camPadRT.offsetMin = Vector2.zero;
            camPadRT.offsetMax = Vector2.zero;
            camPadObj.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            TouchCameraPad camPad = camPadObj.AddComponent<TouchCameraPad>();
            SerializedObject padSO = new SerializedObject(camPad);
            padSO.FindProperty("inputState").objectReferenceValue = inputState;
            padSO.ApplyModifiedPropertiesWithoutUndo();

            // --- ON-FOOT PANEL ---
            GameObject onFootPanel = CreateStretchContainer("OnFoot_Controls", canvasObj.transform);
            GameObject joyBgObj = CreateUIPanel("MoveJoystick_BG", onFootPanel.transform,
                new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(190f, 190f), new Vector2(220f, 220f),
                new Color(0.08f, 0.10f, 0.14f, 0.45f));
            GameObject joyKnobObj = CreateUIPanel("MoveJoystick_Handle", joyBgObj.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96f, 96f),
                new Color(1f, 0.30f, 0.65f, 0.85f));
            VirtualJoystick joystick = joyBgObj.AddComponent<VirtualJoystick>();
            SerializedObject joySO = new SerializedObject(joystick);
            joySO.FindProperty("background").objectReferenceValue = joyBgObj.GetComponent<RectTransform>();
            joySO.FindProperty("handle").objectReferenceValue = joyKnobObj.GetComponent<RectTransform>();
            joySO.FindProperty("handleRange").floatValue = 75f;
            joySO.ApplyModifiedPropertiesWithoutUndo();

            Button jumpBtn = CreateHUDButton("Btn_Jump", onFootPanel.transform,
                new Vector2(1f, 0f), new Vector2(-150f, 150f), new Vector2(150f, 150f),
                "JUMP", new Color(0.12f, 0.78f, 0.92f, 0.80f), out _);
            UnityEventTools.AddPersistentListener(jumpBtn.onClick, hud.OnJumpButtonPressed);

            Button sprintBtn = CreateHUDButton("Btn_Sprint", onFootPanel.transform,
                new Vector2(1f, 0f), new Vector2(-330f, 140f), new Vector2(140f, 140f),
                "SPRINT", new Color(0.95f, 0.65f, 0.15f, 0.80f), out _);
            UnityEventTools.AddPersistentListener(sprintBtn.onClick, hud.OnSprintButtonClicked);

            Button interactBtn = CreateHUDButton("Btn_Interact", onFootPanel.transform,
                new Vector2(1f, 0f), new Vector2(-240f, 330f), new Vector2(320f, 95f),
                "INTERACT", new Color(0.95f, 0.25f, 0.60f, 0.88f), out Text interactText);
            UnityEventTools.AddPersistentListener(interactBtn.onClick, hud.OnInteractButtonPressed);

            // --- DRIVING PANEL ---
            GameObject drivingPanel = CreateStretchContainer("Driving_Controls", canvasObj.transform);

            HoldButton leftBtn = CreateHoldHUDButton("Btn_SteerLeft", drivingPanel.transform,
                new Vector2(0f, 0f), new Vector2(130f, 150f), new Vector2(165f, 145f),
                "< LEFT", new Color(0.10f, 0.12f, 0.16f, 0.78f));
            UnityEventTools.AddPersistentListener(leftBtn.onHoldStateChanged, hud.OnSteerLeftHoldChanged);

            HoldButton rightBtn = CreateHoldHUDButton("Btn_SteerRight", drivingPanel.transform,
                new Vector2(0f, 0f), new Vector2(320f, 150f), new Vector2(165f, 145f),
                "RIGHT >", new Color(0.10f, 0.12f, 0.16f, 0.78f));
            UnityEventTools.AddPersistentListener(rightBtn.onHoldStateChanged, hud.OnSteerRightHoldChanged);

            HoldButton gasBtn = CreateHoldHUDButton("Btn_Gas", drivingPanel.transform,
                new Vector2(1f, 0f), new Vector2(-135f, 175f), new Vector2(150f, 210f),
                "RACE", new Color(0.14f, 0.78f, 0.42f, 0.85f));
            UnityEventTools.AddPersistentListener(gasBtn.onHoldStateChanged, hud.OnGasHoldChanged);

            HoldButton brakeBtn = CreateHoldHUDButton("Btn_Brake", drivingPanel.transform,
                new Vector2(1f, 0f), new Vector2(-315f, 145f), new Vector2(150f, 150f),
                "BRAKE", new Color(0.90f, 0.22f, 0.22f, 0.85f));
            UnityEventTools.AddPersistentListener(brakeBtn.onHoldStateChanged, hud.OnBrakeHoldChanged);

            Button exitBtn = CreateHUDButton("Btn_ExitVehicle", drivingPanel.transform,
                new Vector2(1f, 0f), new Vector2(-165f, 360f), new Vector2(210f, 88f),
                "BAHAR NIKLO", new Color(0.95f, 0.58f, 0.12f, 0.90f), out _);
            UnityEventTools.AddPersistentListener(exitBtn.onClick, hud.OnExitVehiclePressed);

            GameObject speedBox = CreateUIPanel("Speedometer_Box", drivingPanel.transform,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 90f), new Vector2(360f, 100f),
                new Color(0.05f, 0.07f, 0.11f, 0.78f));
            Text speedText = CreateUIText("Speed_Label", speedBox.transform, "0 KM/H", 28, TextAnchor.MiddleCenter);
            drivingPanel.SetActive(false);

            // Top Banner & Pause
            GameObject bannerObj = CreateUIPanel("DistrictBanner", canvasObj.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(260f, -65f), new Vector2(460f, 64f),
                new Color(0.06f, 0.08f, 0.12f, 0.72f));
            Text districtText = CreateUIText("DistrictLabel", bannerObj.transform, "ANURAG  |  AURELIA BAY", 26, TextAnchor.MiddleCenter);

            Button pauseBtn = CreateHUDButton("Btn_Pause", canvasObj.transform,
                new Vector2(1f, 1f), new Vector2(-110f, -65f), new Vector2(150f, 68f),
                "PAUSE", new Color(0.10f, 0.12f, 0.16f, 0.82f), out _);
            UnityEventTools.AddPersistentListener(pauseBtn.onClick, hud.OnPauseButtonPressed);

            GameObject pausePanel = CreateUIPanel("PauseMenu_Panel", canvasObj.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(540f, 380f),
                new Color(0.05f, 0.07f, 0.11f, 0.92f));
            CreateUIText("PauseTitle", pausePanel.transform, "THE PARADISE — PAUSED", 34, TextAnchor.UpperCenter, new Vector2(0f, -35f));

            Button resumeBtn = CreateHUDButton("Btn_Resume", pausePanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(320f, 75f),
                "RESUME", new Color(0.15f, 0.78f, 0.55f, 0.9f), out _);
            UnityEventTools.AddPersistentListener(resumeBtn.onClick, pauseMenu.Resume);

            Button resetBtn = CreateHUDButton("Btn_ResetPos", pausePanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0f, -85f), new Vector2(320f, 75f),
                "RESET POSITION", new Color(0.90f, 0.45f, 0.20f, 0.9f), out _);
            UnityEventTools.AddPersistentListener(resetBtn.onClick, pauseMenu.ResetPlayerPosition);
            pausePanel.SetActive(false);

            // Hindi Dialogue Subtitle Bar (v0.5+)
            GameObject subPanel = CreateUIPanel("HindiSubtitle_Panel", canvasObj.transform,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 225f), new Vector2(1060f, 115f),
                new Color(0.04f, 0.05f, 0.08f, 0.84f));
            Text subSpeaker = CreateUIText("Speaker_Label", subPanel.transform, "CITIZEN", 22, TextAnchor.UpperCenter, new Vector2(0f, -10f));
            subSpeaker.color = new Color(1f, 0.78f, 0.25f);
            Text subBody = CreateUIText("Subtitle_Text", subPanel.transform, "", 26, TextAnchor.LowerCenter, new Vector2(0f, 14f));
            SubtitleUI subUI = canvasObj.AddComponent<SubtitleUI>();
            SerializedObject subSO = new SerializedObject(subUI);
            subSO.FindProperty("panelRoot").objectReferenceValue = subPanel;
            subSO.FindProperty("speakerLabel").objectReferenceValue = subSpeaker;
            subSO.FindProperty("subtitleLabel").objectReferenceValue = subBody;
            subSO.ApplyModifiedPropertiesWithoutUndo();
            subPanel.SetActive(false);

            // Wire serialized fields
            SerializedObject pauseSO = new SerializedObject(pauseMenu);
            pauseSO.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            pauseSO.FindProperty("playerController").objectReferenceValue = controller;
            pauseSO.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject hudSO = new SerializedObject(hud);
            hudSO.FindProperty("inputState").objectReferenceValue = inputState;
            hudSO.FindProperty("vehicleInputState").objectReferenceValue = vehicleInputState;
            hudSO.FindProperty("vehicleBridge").objectReferenceValue = vehicleBridge;
            hudSO.FindProperty("playerTransform").objectReferenceValue = playerTransform;
            hudSO.FindProperty("interactionSystem").objectReferenceValue = interaction;
            hudSO.FindProperty("moveJoystick").objectReferenceValue = joystick;
            hudSO.FindProperty("pauseMenu").objectReferenceValue = pauseMenu;
            hudSO.FindProperty("onFootPanel").objectReferenceValue = onFootPanel;
            hudSO.FindProperty("drivingPanel").objectReferenceValue = drivingPanel;
            hudSO.FindProperty("districtLabel").objectReferenceValue = districtText;
            hudSO.FindProperty("interactButtonLabel").objectReferenceValue = interactText;
            hudSO.FindProperty("interactButtonRoot").objectReferenceValue = interactBtn.gameObject;
            hudSO.FindProperty("speedometerLabel").objectReferenceValue = speedText;
            hudSO.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetupGameplaySystems(Transform playerTransform, Vector3 centerAnchor)
        {
            GameObject gpRoot = new GameObject("GameplaySystemsManager");
            gpRoot.AddComponent<EconomyInventoryManager>();

            SaveLoadManager saveMgr = gpRoot.AddComponent<SaveLoadManager>();
            saveMgr.SetPlayer(playerTransform);

            PoliceWantedSystem police = gpRoot.AddComponent<PoliceWantedSystem>();
            police.SetPlayer(playerTransform);

            // Mission Checkpoint Beacon
            GameObject beaconObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            beaconObj.name = "MissionCheckpoint_Beacon";
            beaconObj.transform.localScale = new Vector3(4.5f, 4.0f, 4.5f);
            beaconObj.GetComponent<Collider>().isTrigger = true;
            beaconObj.GetComponent<MeshRenderer>().sharedMaterial = CreateUrpMat("MissionBeacon_Gold", new Color(1f, 0.78f, 0.15f));
            MissionCheckpoint beacon = beaconObj.AddComponent<MissionCheckpoint>();

            MissionManager missionMgr = gpRoot.AddComponent<MissionManager>();
            missionMgr.Initialize(centerAnchor, beacon);

            // Minimap Orthographic Camera
            GameObject mapCamObj = new GameObject("Minimap_Camera");
            Camera mapCam = mapCamObj.AddComponent<Camera>();
            mapCam.orthographic = true;
            mapCam.orthographicSize = 68f;
            mapCam.clearFlags = CameraClearFlags.SolidColor;
            mapCam.backgroundColor = new Color(0.06f, 0.12f, 0.20f);
            mapCam.depth = -2;

            // Attach Gameplay HUD widgets to MobileHUD_Canvas
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                // Minimap Frame (Top-Left below District Banner)
                GameObject mapFrame = CreateUIPanel("Minimap_Frame", canvas.transform,
                    new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(145f, -225f), new Vector2(220f, 220f),
                    new Color(0.05f, 0.08f, 0.12f, 0.90f));
                GameObject mapImgObj = new GameObject("Minimap_RawImage");
                mapImgObj.transform.SetParent(mapFrame.transform, false);
                RectTransform mapRT = mapImgObj.AddComponent<RectTransform>();
                mapRT.anchorMin = Vector2.zero;
                mapRT.anchorMax = Vector2.one;
                mapRT.offsetMin = new Vector2(6f, 6f);
                mapRT.offsetMax = new Vector2(-6f, -6f);
                RawImage rawImg = mapImgObj.AddComponent<RawImage>();

                MinimapController mapCtrl = gpRoot.AddComponent<MinimapController>();
                mapCtrl.Configure(playerTransform, mapCam, rawImg);

                Button mapToggleBtn = mapFrame.AddComponent<Button>();
                UnityEventTools.AddPersistentListener(mapToggleBtn.onClick, mapCtrl.ToggleMapZoom);

                // Cash & Respect Badge (Top-Right beside Pause)
                GameObject cashBox = CreateUIPanel("CashBadge", canvas.transform,
                    new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-360f, -65f), new Vector2(310f, 64f),
                    new Color(0.06f, 0.10f, 0.08f, 0.78f));
                Text cashTxt = CreateUIText("Cash_Label", cashBox.transform, "Rs. 1,500  |  REP 0", 24, TextAnchor.MiddleCenter);
                cashTxt.color = new Color(0.32f, 0.96f, 0.52f);

                // Wanted Stars Label
                GameObject wantedBox = CreateUIPanel("WantedBadge", canvas.transform,
                    new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-360f, -135f), new Vector2(310f, 52f),
                    new Color(0f, 0f, 0f, 0f));
                Text starsTxt = CreateUIText("Wanted_Label", wantedBox.transform, "", 30, TextAnchor.MiddleCenter);
                starsTxt.color = new Color(1f, 0.25f, 0.25f);

                // Active Mission Objective Banner (Top Center)
                GameObject objBox = CreateUIPanel("ObjectiveBanner", canvas.transform,
                    new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -65f), new Vector2(640f, 64f),
                    new Color(0.08f, 0.06f, 0.14f, 0.78f));
                Text objTxt = CreateUIText("Objective_Label", objBox.transform, "Mission Loading...", 22, TextAnchor.MiddleCenter);
                objTxt.color = new Color(1f, 0.85f, 0.30f);

                GameplayHUDPanel gpHud = canvas.gameObject.AddComponent<GameplayHUDPanel>();
                gpHud.Configure(cashTxt, starsTxt, objTxt);
            }
        }

        private static void SetupCinematicsAndAudio(
            Transform playerTransform,
            Camera mainCam,
            ThirdPersonCameraController onFootCam,
            AnuragController playerCtrl)
        {
            GameObject audioObj = new GameObject("ParadiseAudioManager");
            audioObj.AddComponent<ParadiseAudioManager>();

            GameObject cineObj = new GameObject("CinematicDirector");
            CinematicDirector director = cineObj.AddComponent<CinematicDirector>();

            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            GameObject onFootPanel = null;

            if (canvas != null)
            {
                Transform found = canvas.transform.Find("OnFoot_Controls");
                if (found != null) onFootPanel = found.gameObject;

                // Top & Bottom 2.39:1 Widescreen Letterbox Bars
                GameObject topBar = CreateUIPanel("Cinematic_TopBar", canvas.transform,
                    new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -55f), new Vector2(0f, 110f), Color.black);
                GameObject bottomBar = CreateUIPanel("Cinematic_BottomBar", canvas.transform,
                    new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 55f), new Vector2(0f, 110f), Color.black);

                Button skipBtn = CreateHUDButton("Btn_SkipCutscene", canvas.transform,
                    new Vector2(1f, 1f), new Vector2(-120f, -55f), new Vector2(190f, 64f),
                    "SKIP >>", new Color(0.95f, 0.25f, 0.55f, 0.90f), out _);
                UnityEventTools.AddPersistentListener(skipBtn.onClick, director.SkipActiveCutscene);

                // Fullscreen Fade Overlay
                GameObject fadeObj = CreateStretchContainer("Cinematic_FadeOverlay", canvas.transform);
                Image fadeImg = fadeObj.AddComponent<Image>();
                fadeImg.color = new Color(0f, 0f, 0f, 0f);
                fadeImg.raycastTarget = false;

                SceneTransitionFader fader = cineObj.AddComponent<SceneTransitionFader>();
                fader.Configure(fadeImg, topBar, bottomBar, skipBtn.gameObject);
            }

            director.Configure(playerTransform, mainCam, onFootCam, playerCtrl, onFootPanel);
        }

        private static void SetupGraphicsAndWeather(GameConfig config, Camera mainCam)
        {
            GameObject gfxRoot = new GameObject("GraphicsAndWeatherManager");
            GraphicsSettingsManager gfxMgr = gfxRoot.AddComponent<GraphicsSettingsManager>();

            DayNightCycleController dayNight = gfxRoot.AddComponent<DayNightCycleController>();
            Light sun = Object.FindFirstObjectByType<Light>();
            dayNight.Configure(
                sun,
                config != null ? config.startTimeOfDayHours : 12.0f,
                config != null ? config.fullDayMinutes : 12.0f
            );

            CoastalWeatherSystem weather = gfxRoot.AddComponent<CoastalWeatherSystem>();
            weather.Configure(mainCam != null ? mainCam.transform : null);

            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null)
            {
                // Subtle FPS & Preset Monitor (Top-Right below Wanted Stars)
                GameObject fpsBox = CreateUIPanel("FPS_Monitor", canvas.transform,
                    new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -125f), new Vector2(170f, 38f),
                    new Color(0.05f, 0.06f, 0.09f, 0.65f));
                Text fpsTxt = CreateUIText("FPS_Label", fpsBox.transform, "60 FPS | MED", 18, TextAnchor.MiddleCenter);
                fpsTxt.color = new Color(0.65f, 0.95f, 1f);
                AndroidPerformanceMonitor perfMon = gfxRoot.AddComponent<AndroidPerformanceMonitor>();
                perfMon.Configure(fpsTxt);

                // Add Low / Medium / High Graphics buttons inside PauseMenu_Panel
                Transform pausePanel = canvas.transform.Find("PauseMenu_Panel");
                if (pausePanel != null)
                {
                    RectTransform pRT = pausePanel.GetComponent<RectTransform>();
                    if (pRT != null) pRT.sizeDelta = new Vector2(580f, 470f);

                    Button lowBtn = CreateHUDButton("Btn_GfxLow", pausePanel,
                        new Vector2(0.5f, 0f), new Vector2(-165f, 52f), new Vector2(150f, 56f),
                        "LOW", new Color(0.28f, 0.34f, 0.42f, 0.92f), out _);
                    UnityEventTools.AddPersistentListener(lowBtn.onClick, gfxMgr.SetLowPreset);

                    Button medBtn = CreateHUDButton("Btn_GfxMed", pausePanel,
                        new Vector2(0.5f, 0f), new Vector2(0f, 52f), new Vector2(150f, 56f),
                        "MEDIUM", new Color(0.16f, 0.56f, 0.78f, 0.92f), out _);
                    UnityEventTools.AddPersistentListener(medBtn.onClick, gfxMgr.SetMediumPreset);

                    Button highBtn = CreateHUDButton("Btn_GfxHigh", pausePanel,
                        new Vector2(0.5f, 0f), new Vector2(165f, 52f), new Vector2(150f, 56f),
                        "HIGH", new Color(0.88f, 0.25f, 0.55f, 0.92f), out _);
                    UnityEventTools.AddPersistentListener(highBtn.onClick, gfxMgr.SetHighPreset);
                }
            }
        }

        private static GameObject CreateStretchContainer(string name, Transform parent)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return go;
        }

        private static HoldButton CreateHoldHUDButton(string name, Transform parent, Vector2 anchor, Vector2 anchoredPos, Vector2 size, string label, Color bgColor)
        {
            GameObject go = CreateUIPanel(name, parent, anchor, anchor, anchoredPos, size, bgColor);
            CreateUIText(name + "_Text", go.transform, label, 26, TextAnchor.MiddleCenter);
            return go.AddComponent<HoldButton>();
        }

        private static GameObject CreateVisualPart(string name, Transform parent, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null && mat != null) mr.sharedMaterial = mat;
            return go;
        }

        private static Material CreateUrpMat(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material mat = new Material(shader) { name = name, enableInstancing = true };
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            return mat;
        }

        private static GameObject CreateUIPanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            go.AddComponent<Image>().color = color;
            return go;
        }

        private static Button CreateHUDButton(string name, Transform parent, Vector2 anchor, Vector2 anchoredPos, Vector2 size, string label, Color bgColor, out Text textComp)
        {
            GameObject go = CreateUIPanel(name, parent, anchor, anchor, anchoredPos, size, bgColor);
            Button btn = go.AddComponent<Button>();
            textComp = CreateUIText(name + "_Text", go.transform, label, 24, TextAnchor.MiddleCenter);
            return btn;
        }

        private static Text CreateUIText(string name, Transform parent, string content, int fontSize, TextAnchor alignment, Vector2 offset = default)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.anchoredPosition = offset;
            Text txt = go.AddComponent<Text>();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = Color.white;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return txt;
        }

        private static void SaveAndRegisterScene(string scenePath)
        {
            string sceneDir = Path.GetDirectoryName(scenePath);
            if (!Directory.Exists(sceneDir)) Directory.CreateDirectory(sceneDir);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), scenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.Refresh();
        }
    }
}
#endif
