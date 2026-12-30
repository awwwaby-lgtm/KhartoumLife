using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using TMPro;
using KhartoumLife.Camera;
using KhartoumLife.Core;
using KhartoumLife.Player;
using KhartoumLife.UI;

namespace KhartoumLife.Editor
{
    /// <summary>
    /// One-click Unity 6 Editor setup for KHARTOUM LIFE - Milestone 1.
    /// Generates URP presets (LOW/MEDIUM/HIGH), builds the playable Milestone 1 scene,
    /// wires all mobile HUD controls, and configures Build Settings.
    /// </summary>
    public static class KhartoumLifeMilestone1Setup
    {
        private const string ScenePath = "Assets/KHARTOUM_LIFE/Scenes/Milestone1_Playground.unity";
        private const string RenderingDir = "Assets/KHARTOUM_LIFE/Settings/Rendering";

        [MenuItem("Tools/KHARTOUM LIFE/Build Milestone 1 Scene & URP Presets", false, 1)]
        public static void BuildMilestone1()
        {
            EnsureDirectories();
            SetupUrpPresets();
            BuildPlayableScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[KHARTOUM LIFE] Milestone 1 setup complete! Press Play to test.");
        }

        private static void EnsureDirectories()
        {
            Directory.CreateDirectory(RenderingDir);
            Directory.CreateDirectory("Assets/KHARTOUM_LIFE/Scenes");
        }

        private static void SetupUrpPresets()
        {
            var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
            AssetDatabase.CreateAsset(rendererData, $"{RenderingDir}/KhartoumURP_Renderer.asset");

            var lowAsset = UniversalRenderPipelineAsset.Create(rendererData);
            lowAsset.renderScale = 0.75f;
            lowAsset.msaaSampleCount = 1;
            lowAsset.shadowDistance = 25f;
            AssetDatabase.CreateAsset(lowAsset, $"{RenderingDir}/URP_Low.asset");

            var medAsset = UniversalRenderPipelineAsset.Create(rendererData);
            medAsset.renderScale = 0.90f;
            medAsset.msaaSampleCount = 2;
            medAsset.shadowDistance = 50f;
            AssetDatabase.CreateAsset(medAsset, $"{RenderingDir}/URP_Medium.asset");

            var highAsset = UniversalRenderPipelineAsset.Create(rendererData);
            highAsset.renderScale = 1.0f;
            highAsset.msaaSampleCount = 4;
            highAsset.shadowDistance = 85f;
            AssetDatabase.CreateAsset(highAsset, $"{RenderingDir}/URP_High.asset");

            GraphicsSettings.defaultRenderPipeline = medAsset;
        }

        private static void BuildPlayableScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Khartoum Sunlight
            var sunGo = new GameObject("Directional Light (Khartoum Sun)");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.94f, 0.84f);
            sun.intensity = 1.45f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            // 2. Core Managers
            var managersGo = new GameObject("_GameManagers");
            managersGo.AddComponent<MobileInputProvider>();
            managersGo.AddComponent<QualityPresetManager>();

            // 3. Environment Blockout (Khartoum Street & Courtyard)
            BuildTestEnvironment();

            // 4. Player Rig
            var playerGo = BuildPlayerRig();

            // 5. Third-Person Camera
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            cam.nearClipPlane = 0.15f;
            cam.farClipPlane = 450f;
            camGo.AddComponent<AudioListener>();
            var camCtrl = camGo.AddComponent<CameraController>();
            camCtrl.SetTarget(playerGo.transform);

            // 6. Mobile Touchscreen HUD
            BuildMobileHUD(playerGo.GetComponent<PlayerController>());

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static void BuildTestEnvironment()
        {
            var envRoot = new GameObject("Khartoum_Milestone1_Blockout");

            // Ground / Courtyard
            CreateBlock("Courtyard_Ground", envRoot.transform, new Vector3(0f, -0.5f, 0f), new Vector3(60f, 1f, 60f), new Color(0.76f, 0.65f, 0.48f));
            // Asphalt Road
            CreateBlock("Asphalt_Road", envRoot.transform, new Vector3(0f, 0.02f, 10f), new Vector3(60f, 0.05f, 9f), new Color(0.18f, 0.18f, 0.2f));
            // Sidewalks
            CreateBlock("Sidewalk_South", envRoot.transform, new Vector3(0f, 0.08f, 4.5f), new Vector3(60f, 0.16f, 2.2f), new Color(0.68f, 0.64f, 0.58f));
            CreateBlock("Sidewalk_North", envRoot.transform, new Vector3(0f, 0.08f, 15.5f), new Vector3(60f, 0.16f, 2.2f), new Color(0.68f, 0.64f, 0.58f));

            // Sudanese-style perimeter building blocks
            CreateBlock("Building_Khartoum_1", envRoot.transform, new Vector3(-12f, 3f, -10f), new Vector3(10f, 6f, 8f), new Color(0.84f, 0.72f, 0.56f));
            CreateBlock("Building_Khartoum_2", envRoot.transform, new Vector3(12f, 4f, -10f), new Vector3(10f, 8f, 8f), new Color(0.78f, 0.62f, 0.46f));

            // Jump test crates
            CreateBlock("Jump_Crate_Low", envRoot.transform, new Vector3(-4f, 0.4f, 0f), new Vector3(1.5f, 0.8f, 1.5f), new Color(0.55f, 0.36f, 0.22f));
            CreateBlock("Jump_Crate_Med", envRoot.transform, new Vector3(-6f, 0.7f, 0f), new Vector3(1.5f, 1.4f, 1.5f), new Color(0.5f, 0.32f, 0.18f));

            // Crouch test archway (clearance = 1.3m, requires crouch to pass under!)
            CreateBlock("Crouch_Arch_Left", envRoot.transform, new Vector3(4f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 2f), new Color(0.6f, 0.55f, 0.5f));
            CreateBlock("Crouch_Arch_Right", envRoot.transform, new Vector3(7f, 1.25f, 0f), new Vector3(0.5f, 2.5f, 2f), new Color(0.6f, 0.55f, 0.5f));
            CreateBlock("Crouch_Arch_Top", envRoot.transform, new Vector3(5.5f, 2.0f, 0f), new Vector3(3.5f, 1.4f, 2f), new Color(0.65f, 0.58f, 0.5f));

            // Sample Interactable (Outfit Rack / Jalabiya Switch)
            var interactGo = CreateBlock("Sudanese_Outfit_Rack", envRoot.transform, new Vector3(0f, 0.75f, -4f), new Vector3(1.2f, 1.5f, 0.6f), new Color(0.85f, 0.65f, 0.2f));
            interactGo.AddComponent<SampleInteractable>();
        }

        private static GameObject CreateBlock(string name, Transform parent, Vector3 pos, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = color;
                renderer.sharedMaterial = mat;
            }
            return go;
        }

        private static GameObject BuildPlayerRig()
        {
            var playerGo = new GameObject("Player");
            playerGo.tag = "Player";
            playerGo.transform.position = new Vector3(0f, 0.1f, 0f);

            var cc = playerGo.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            var visualRoot = new GameObject("VisualRoot");
            visualRoot.transform.SetParent(playerGo.transform, false);

            var modernOutfit = new GameObject("ModernOutfit");
            modernOutfit.transform.SetParent(visualRoot.transform, false);

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Shirt_Torso";
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(modernOutfit.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            body.transform.localScale = new Vector3(0.65f, 0.85f, 0.65f);

            var jalabiya = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            jalabiya.name = "Sudanese_Jalabiya";
            Object.DestroyImmediate(jalabiya.GetComponent<Collider>());
            jalabiya.transform.SetParent(visualRoot.transform, false);
            jalabiya.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            jalabiya.transform.localScale = new Vector3(0.75f, 0.85f, 0.75f);
            jalabiya.SetActive(false);

            var appearance = playerGo.AddComponent<PlayerAppearance>();
            var soApp = new SerializedObject(appearance);
            soApp.FindProperty("shirtRenderer").objectReferenceValue = body.GetComponent<Renderer>();
            soApp.FindProperty("modernOutfitRoot").objectReferenceValue = modernOutfit;
            soApp.FindProperty("jalabiyaRoot").objectReferenceValue = jalabiya;
            soApp.ApplyModifiedPropertiesWithoutUndo();

            var controller = playerGo.AddComponent<PlayerController>();
            var soCtrl = new SerializedObject(controller);
            soCtrl.FindProperty("visualRoot").objectReferenceValue = visualRoot.transform;
            soCtrl.ApplyModifiedPropertiesWithoutUndo();

            return playerGo;
        }

        private static void BuildMobileHUD(PlayerController player)
        {
            var eventSysGo = new GameObject("EventSystem");
            eventSysGo.AddComponent<EventSystem>();
            eventSysGo.AddComponent<InputSystemUIInputModule>();

            var canvasGo = new GameObject("MobileHUD_Canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            // Right-half Touch Look Zone (behind buttons)
            var lookGo = CreateUIElement("TouchLookZone", canvasGo.transform, new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            var lookImg = lookGo.AddComponent<Image>();
            lookImg.color = new Color(0f, 0f, 0f, 0f);
            lookGo.AddComponent<TouchLookZone>();

            // Left Virtual Joystick
            var joyBg = CreateUIElement("VirtualJoystick", canvasGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(190f, 190f), new Vector2(220f, 220f));
            var joyBgImg = joyBg.AddComponent<Image>();
            joyBgImg.color = new Color(1f, 1f, 1f, 0.18f);

            var joyHandle = CreateUIElement("Handle", joyBg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f));
            var joyHandleImg = joyHandle.AddComponent<Image>();
            joyHandleImg.color = new Color(1f, 1f, 1f, 0.55f);

            var joystick = joyBg.AddComponent<VirtualJoystick>();
            var soJoy = new SerializedObject(joystick);
            soJoy.FindProperty("background").objectReferenceValue = joyBg.GetComponent<RectTransform>();
            soJoy.FindProperty("handle").objectReferenceValue = joyHandle.GetComponent<RectTransform>();
            soJoy.ApplyModifiedPropertiesWithoutUndo();

            // Action Buttons (Bottom-Right)
            CreateTouchButton("Btn_Jump", canvasGo.transform, new Vector2(-130f, 150f), "JUMP", MobileActionType.Jump);
            CreateTouchButton("Btn_Sprint", canvasGo.transform, new Vector2(-280f, 150f), "RUN", MobileActionType.SprintHold);
            CreateTouchButton("Btn_Crouch", canvasGo.transform, new Vector2(-130f, 300f), "CROUCH", MobileActionType.Crouch);
            CreateTouchButton("Btn_Interact", canvasGo.transform, new Vector2(-280f, 300f), "USE", MobileActionType.Interact);

            // Top-left Stamina Bar & Status
            var hudCtrl = canvasGo.AddComponent<MobileHUDController>();
            var soHud = new SerializedObject(hudCtrl);
            soHud.FindProperty("player").objectReferenceValue = player;
            soHud.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateTouchButton(string name, Transform parent, Vector2 anchoredPos, string label, MobileActionType actionType)
        {
            var go = CreateUIElement(name, parent, new Vector2(1f, 0f), new Vector2(1f, 0f), anchoredPos, new Vector2(115f, 115f));
            var img = go.AddComponent<Image>();
            var btn = go.AddComponent<TouchButton>();
            btn.Configure(actionType, img);

            var txtGo = CreateUIElement("Label", go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.text = label;
            txt.alignment = TextAlignmentOptions.Center;
            txt.fontSize = 22f;
            txt.color = Color.white;
        }

        private static GameObject CreateUIElement(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return go;
        }
    }
}
