using System.IO;
using RpgCombat.Demo;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RpgCombat.EditorTools
{
    public static partial class DemoBuilder
    {
        #region Constants

        private const string Root = "Assets/RpgCombat/Demo";
        private const string ScenePath = Root + "/Scenes/Arena.unity";
        private const float ArenaHalfSize = 20f;

        #endregion

        #region Public API

        [MenuItem("Tools/RPG Combat/Rebuild Demo Content")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UniversalRenderPipelineAsset pipeline = BuildRendering();
            ArtSet art = BuildArt();
            DataSet data = BuildData(art);
            PrefabSet prefabs = BuildPrefabs(art, data);
            BuildWaves(data, prefabs);
            AssetDatabase.SaveAssets();
            BuildScene(scene, art, data, prefabs);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"RPG Combat demo rebuilt. Pipeline: {pipeline.name}. Scene: {ScenePath}");
        }

        #endregion

        #region Scene

        private static void BuildScene(Scene scene, ArtSet art, DataSet data, PrefabSet prefabs)
        {
            EnsureFolder(Root + "/Scenes");
            BuildEnvironment(art);
            BuildLighting();

            GameObject spawn = new GameObject("PlayerSpawn");
            GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(prefabs.Player.gameObject);
            playerObject.transform.position = Vector3.zero;
            CombatEntity player = playerObject.GetComponent<CombatEntity>();

            Camera camera = BuildCamera(player);
            playerObject.GetComponent<PlayerController>().aimCamera = camera;

            GameObject systems = new GameObject("Systems");
            ArenaDirector director = new GameObject("ArenaDirector").AddComponent<ArenaDirector>();
            director.transform.SetParent(systems.transform);
            director.player = player;
            director.playerSpawn = spawn.transform;
            director.waves.AddRange(data.Waves);

            VfxDirector vfx = new GameObject("VfxDirector").AddComponent<VfxDirector>();
            vfx.transform.SetParent(systems.transform);
            vfx.shockwavePrefab = prefabs.Shockwave;
            vfx.burstPrefab = prefabs.Burst;

            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.transform.SetParent(systems.transform);

            GameObject hudObject = new GameObject("HUD");
            UIDocument document = hudObject.AddComponent<UIDocument>();
            document.panelSettings = BuildPanelSettings();
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Root + "/UI/Hud.uxml");
            HudController hud = hudObject.AddComponent<HudController>();
            hud.player = player;
            hud.director = director;
            hud.bindings = data.Bindings;
            WorldOverlay overlay = hudObject.AddComponent<WorldOverlay>();
            overlay.worldCamera = camera;
            overlay.player = player;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void BuildEnvironment(ArtSet art)
        {
            GameObject environment = new GameObject("Environment");

            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(environment.transform);
            ground.transform.localScale = new Vector3(ArenaHalfSize / 5f * 1.5f, 1f, ArenaHalfSize / 5f * 1.5f);
            ground.GetComponent<Renderer>().sharedMaterial = art.Ground;

            float wallLength = ArenaHalfSize * 2f + 2f;
            CreateBlock(environment.transform, "WallNorth", new Vector3(0f, 1f, ArenaHalfSize + 0.5f), new Vector3(wallLength, 2f, 1f), art.Stone, true);
            CreateBlock(environment.transform, "WallSouth", new Vector3(0f, 1f, -ArenaHalfSize - 0.5f), new Vector3(wallLength, 2f, 1f), art.Stone, true);
            CreateBlock(environment.transform, "WallEast", new Vector3(ArenaHalfSize + 0.5f, 1f, 0f), new Vector3(1f, 2f, wallLength), art.Stone, true);
            CreateBlock(environment.transform, "WallWest", new Vector3(-ArenaHalfSize - 0.5f, 1f, 0f), new Vector3(1f, 2f, wallLength), art.Stone, true);

            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4f + Mathf.PI / 8f;
                Vector3 position = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (ArenaHalfSize - 2.5f);
                position.x = Mathf.Clamp(position.x, -ArenaHalfSize + 1.5f, ArenaHalfSize - 1.5f);
                position.z = Mathf.Clamp(position.z, -ArenaHalfSize + 1.5f, ArenaHalfSize - 1.5f);
                GameObject pillar = CreateBlock(environment.transform, "Pillar" + i, position + Vector3.up * 1.75f, new Vector3(1.2f, 3.5f, 1.2f), art.Stone, true);
                CreateBlock(pillar.transform, "Brazier", position + Vector3.up * 3.7f, new Vector3(0.7f, 0.4f, 0.7f), art.Ember, false);
            }
        }

        private static GameObject CreateBlock(Transform parent, string name, Vector3 position, Vector3 scale, Material material, bool keepCollider)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.transform.SetParent(parent, true);
            block.GetComponent<Renderer>().sharedMaterial = material;

            if (!keepCollider)
            {
                Object.DestroyImmediate(block.GetComponent<Collider>());
            }

            return block;
        }

        private static void BuildLighting()
        {
            Light sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.93f, 0.82f);
            sun.intensity = 1.5f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(52f, -32f, 0f);

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.44f, 0.48f, 0.62f);
            RenderSettings.ambientEquatorColor = new Color(0.33f, 0.32f, 0.37f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.11f, 0.12f);

            Volume volume = new GameObject("PostProcessing").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = BuildVolumeProfile();
        }

        private static Camera BuildCamera(CombatEntity player)
        {
            GameObject cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 42f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.04f, 0.045f, 0.06f);
            camera.farClipPlane = 120f;
            cameraObject.AddComponent<AudioListener>();
            UniversalAdditionalCameraData cameraData = cameraObject.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            TopDownCamera rig = cameraObject.AddComponent<TopDownCamera>();
            rig.target = player;
            cameraObject.transform.position = rig.offset;
            cameraObject.transform.rotation = Quaternion.LookRotation(-rig.offset, Vector3.up);
            return camera;
        }

        #endregion

        #region Asset Helpers

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        private static T Asset<T>(string folder, string name) where T : ScriptableObject
        {
            string directory = Root + "/" + folder;
            EnsureFolder(directory);
            string path = $"{directory}/{name}.asset";
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);

            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            EditorUtility.SetDirty(asset);
            return asset;
        }

        #endregion
    }
}
