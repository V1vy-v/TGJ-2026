using System.Collections.Generic;
using Framework.Bootstrap;
using Gameplay.Interaction.Items;
using Gameplay.Player;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace EditorTools
{
    /// <summary>
    /// 生成黑暗迷宫测试场景：纯黑环境 + 生效的实时灯 + 真实玩家。
    /// 菜单：Tools/Blackout Test/Build Scene
    /// </summary>
    public static class BuildBlackoutTestScene
    {
        private const string ScenePath = "Assets/Scenes/Test/BlackoutTest.unity";
        private const string AssetFolder = "Assets/Scenes/Test/BlackoutTestAssets";
        private const string BootstrapConfigPath = "Assets/Configs/BootstrapConfig.asset";
        private const string PlayerPrefabPath = "Assets/Prefabs/Characters/Player.prefab";

        private const int PlayerLayer = 6;
        private const int InteractableLayer = 8;

        [MenuItem("Tools/Blackout Test/Build Scene")]
        public static void Build()
        {
            // 上一次生成失败可能留下未命名的脏场景，先关掉再新建，避免弹出保存对话框。
            var active = EditorSceneManager.GetActiveScene();
            if (active.IsValid() && string.IsNullOrEmpty(active.path))
                EditorSceneManager.CloseScene(active, true);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            if (!AssetDatabase.IsValidFolder(AssetFolder))
                AssetDatabase.CreateFolder("Assets/Scenes/Test", "BlackoutTestAssets");

            ConfigureEnvironment();
            Material wallMaterial = CreateMaterial("BlackoutTest_Wall", new Color(0.55f, 0.55f, 0.55f));
            Material propMaterial = CreateMaterial("BlackoutTest_Prop", new Color(0.72f, 0.62f, 0.45f));

            BuildRoom(wallMaterial, propMaterial);
            BuildLights();
            BuildServices();
            Camera camera = BuildCamera();
            GameObject player = BuildPlayer(camera);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[BlackoutTest] 场景已生成：{ScenePath}，玩家={player.name}");
        }

        private static void ConfigureEnvironment()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.black;
            RenderSettings.ambientIntensity = 0f;
            RenderSettings.reflectionIntensity = 0f;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = null;
            RenderSettings.fog = false;
        }

        private static Material CreateMaterial(string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader) { name = name };
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.05f);
            material.SetFloat("_Metallic", 0f);
            AssetDatabase.CreateAsset(material, $"{AssetFolder}/{name}.mat");
            return material;
        }

        private static void BuildRoom(Material wallMaterial, Material propMaterial)
        {
            var room = new GameObject("Room").transform;
            AddBox(room, "Floor", new Vector3(0f, -0.1f, 0f), new Vector3(14f, 0.2f, 14f), wallMaterial);
            AddBox(room, "Ceiling", new Vector3(0f, 4.2f, 0f), new Vector3(14f, 0.2f, 14f), wallMaterial);
            AddBox(room, "Wall.North", new Vector3(0f, 2.1f, 7f), new Vector3(14f, 4.2f, 0.2f), wallMaterial);
            AddBox(room, "Wall.South", new Vector3(0f, 2.1f, -7f), new Vector3(14f, 4.2f, 0.2f), wallMaterial);
            AddBox(room, "Wall.East", new Vector3(7f, 2.1f, 0f), new Vector3(0.2f, 4.2f, 14f), wallMaterial);
            AddBox(room, "Wall.West", new Vector3(-7f, 2.1f, 0f), new Vector3(0.2f, 4.2f, 14f), wallMaterial);

            AddBox(room, "Pedestal", new Vector3(-2.8f, 0.5f, 3f), new Vector3(0.8f, 1f, 0.8f), propMaterial);
            GameObject interactable = AddBox(
                room, "Interactable", new Vector3(-2.8f, 1.25f, 3f),
                new Vector3(0.45f, 0.45f, 0.45f), propMaterial);
            interactable.layer = InteractableLayer;

            var pickup = interactable.AddComponent<Box>();
            var so = new SerializedObject(pickup);
            so.FindProperty("energy").intValue = 1;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject AddBox(
            Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private static void BuildLights()
        {
            // 灯照所有层：玩家和墙走同一套光照规则，有光就亮、没光就黑。
            int cullingMask = ~0;

            // 头顶射灯照亮玩家所在区域：玩家走进光斑会被正常照亮。
            CreateSpotLight("Lamp.Player", new Vector3(0f, 4f, 1.5f), Quaternion.Euler(90f, 0f, 0f),
                new Color(1f, 0.95f, 0.85f), 70f, 20f, 10f, cullingMask);

            // 照可交互物，用于验证"灯光主要用于交互"。
            CreateSpotLight("Lamp.Pedestal", new Vector3(-2.8f, 3.9f, 3f), Quaternion.Euler(90f, 0f, 0f),
                new Color(1f, 0.85f, 0.6f), 40f, 10f, 8f, cullingMask);

            // 斜打墙面，形成一块边缘清晰的墙上光斑。
            CreateSpotLight("Lamp.Wall", new Vector3(4.8f, 3.6f, 5.6f), Quaternion.Euler(55f, 0f, 0f),
                new Color(0.55f, 0.7f, 1f), 45f, 10f, 10f, cullingMask);
        }

        private static void CreateSpotLight(
            string name, Vector3 position, Quaternion rotation,
            Color color, float spotAngle, float intensity, float range, int cullingMask)
        {
            var go = new GameObject(name);
            go.transform.SetPositionAndRotation(position, rotation);
            var light = go.AddComponent<Light>();
            light.type = LightType.Spot;
            light.color = color;
            light.spotAngle = spotAngle;
            light.innerSpotAngle = spotAngle * 0.45f;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.Soft;
            light.lightmapBakeType = LightmapBakeType.Realtime;
            light.cullingMask = cullingMask;
        }

        private static void BuildServices()
        {
            var gameRoot = new GameObject("[GameRoot]");
            var root = gameRoot.AddComponent<GameRoot>();
            var config = AssetDatabase.LoadAssetAtPath<BootstrapConfig>(BootstrapConfigPath);
            var so = new SerializedObject(root);
            so.FindProperty("bootstrapConfig").objectReferenceValue = config;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Camera BuildCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            go.transform.SetPositionAndRotation(new Vector3(0f, 2f, -4f), Quaternion.Euler(10f, 0f, 0f));

            var camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 120f;

            go.AddComponent<AudioListener>();
            go.AddComponent<CinemachineBrain>();
            return camera;
        }

        private static GameObject BuildPlayer(Camera camera)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            var player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            player.name = "Player";
            player.transform.SetPositionAndRotation(new Vector3(0f, 0.1f, 1.5f), Quaternion.identity);

            foreach (var t in player.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = PlayerLayer;

            foreach (var renderer in player.GetComponentsInChildren<Renderer>(true))
            {
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            }

            // 和 GameScene 的 Player 实例保持一致：prefab 里还是 Toon 材质，场景里用 Lit 覆盖。
            var bodyMaterial = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Art/Shared/Materials/材质.002.mat");
            var glassesA = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Art/Shared/Materials/Retopo_tripo_part_4_material.004.mat");
            var glassesB = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Art/Shared/Materials/材质.mat");

            foreach (var renderer in player.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer.name == "身体" && bodyMaterial != null)
                    renderer.sharedMaterials = new[] { bodyMaterial };
                else if (renderer.name == "眼镜" && glassesA != null && glassesB != null)
                    renderer.sharedMaterials = new[] { glassesA, glassesB };
            }

            var cameraRoot = new GameObject("ThirdPersonCamera");
            cameraRoot.transform.position = new Vector3(0f, 2.2f, -2.5f);
            var virtualCamera = cameraRoot.AddComponent<CinemachineCamera>();

            Transform followTarget = FindChild(player.transform, "CameraTarget");
            virtualCamera.Follow = followTarget != null ? followTarget : player.transform;
            virtualCamera.LookAt = null;

            var lens = virtualCamera.Lens;
            lens.FieldOfView = 60f;
            lens.NearClipPlane = 0.3f;
            lens.FarClipPlane = 1000f;
            virtualCamera.Lens = lens;

            // 和 GameScene 的 ThirdPersonCamera 保持一致：OrbitalFollow 管位置，RotationComposer 管朝向。
            var composer = cameraRoot.AddComponent<CinemachineRotationComposer>();
            composer.Composition.ScreenPosition = Vector2.zero;
            composer.Composition.DeadZone.Enabled = false;
            composer.Damping = new Vector2(0.5f, 0.5f);

            var orbital = cameraRoot.AddComponent<CinemachineOrbitalFollow>();
            orbital.Radius = 5f;
            orbital.TargetOffset = Vector3.zero;
            orbital.VerticalAxis.Value = 15f;

            var controller = player.GetComponent<PlayerController>();
            var so = new SerializedObject(controller);
            so.FindProperty("mainCamera").objectReferenceValue = camera;
            so.FindProperty("cinemachineCamera").objectReferenceValue = virtualCamera;
            so.FindProperty("orbitalFollow").objectReferenceValue = orbital;
            so.ApplyModifiedPropertiesWithoutUndo();

            return player;
        }

        private static Transform FindChild(Transform root, string name)
        {
            var stack = new Stack<Transform>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (current.name == name)
                    return current;
                foreach (Transform child in current)
                    stack.Push(child);
            }

            return null;
        }
    }
}
