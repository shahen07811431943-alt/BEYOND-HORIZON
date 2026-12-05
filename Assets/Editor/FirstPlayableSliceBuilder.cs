#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

namespace BeyondHorizon.Editor
{
    /// <summary>
    /// Generates a deterministic, offline first-playable greybox scene.
    /// Production art assets are deliberately not faked by this builder.
    /// </summary>
    public static class FirstPlayableSliceBuilder
    {
        private const string ScenePath = "Assets/Scenes/FirstPlayableSlice.unity";

        [InitializeOnLoadMethod]
        private static void EnsureSceneExists()
        {
            EditorApplication.delayCall += () =>
            {
                if (!File.Exists(ScenePath)) Build();
            };
        }

        [MenuItem("Beyond Horizon/Build First Playable Slice")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // The procedural terrain director creates and streams nearby terrain tiles at runtime.
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player_Prototype_NOT_FINAL_CHARACTER";
            player.transform.position = new Vector3(0f, 32f, 0f);
            // Remove the primitive's collider before adding CharacterController.
            // Keeping both would create overlapping collision responses.
            foreach (var existingCollider in player.GetComponents<Collider>())
                Object.DestroyImmediate(existingCollider);
            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;

            var cameraObject = new GameObject("ThirdPersonCamera_Prototype");
            var camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<PrototypeThirdPersonCamera>();
            follow.target = player.transform;
            cameraObject.transform.position = new Vector3(0f, 4f, -6f);

            var sun = new GameObject("Sun");
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            var light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            RenderSettings.sun = light;
            var weather = sun.AddComponent<BeyondHorizon.Realism.WeatherAndTimeSystem>();
            var weatherObject = new SerializedObject(weather);
            weatherObject.FindProperty("sun").objectReferenceValue = light;
            weatherObject.ApplyModifiedPropertiesWithoutUndo();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.38f, 0.48f, 0.62f);
            RenderSettings.ambientEquatorColor = new Color(0.28f, 0.30f, 0.25f);
            RenderSettings.ambientGroundColor = new Color(0.12f, 0.11f, 0.09f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.58f, 0.65f, 0.72f);
            RenderSettings.fogDensity = 0.0015f;

            // Distant greybox silhouettes provide landmarks; these are explicitly not final art.
            CreateLandmark("Prototype_Ridge_A", new Vector3(-32f, 5f, 55f), new Vector3(34f, 12f, 20f), new Color(0.22f, 0.29f, 0.24f));
            CreateLandmark("Prototype_Ridge_B", new Vector3(38f, 7f, 82f), new Vector3(42f, 17f, 26f), new Color(0.25f, 0.31f, 0.27f));
            CreateLandmark("Prototype_Rock_01", new Vector3(8f, 1.3f, 16f), new Vector3(2.8f, 2.2f, 2.5f), new Color(0.34f, 0.33f, 0.29f));
            CreateLandmark("Prototype_Rock_02", new Vector3(-11f, 0.9f, 24f), new Vector3(2.0f, 1.5f, 2.3f), new Color(0.30f, 0.31f, 0.29f));

            var objective = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            objective.name = "Prototype_Objective_Marker_NOT_FINAL";
            objective.transform.position = new Vector3(0f, 0.12f, 28f);
            objective.transform.localScale = new Vector3(1.2f, 0.12f, 1.2f);
            objective.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Objective_Prototype", new Color(0.85f, 0.62f, 0.18f));

            var vitals = player.AddComponent<BeyondHorizon.Realism.SurvivalVitals>();
            var inventory = player.AddComponent<BeyondHorizon.Realism.PlayerResourceInventory>();

            var bootstrap = new GameObject("FirstPlayableSliceBootstrap");
            var world = bootstrap.AddComponent<BeyondHorizon.World.WorldStreamingDirector>();
            var worldObject = new SerializedObject(world);
            worldObject.FindProperty("target").objectReferenceValue = player.transform;
            worldObject.FindProperty("tileSize").floatValue = 160f;
            worldObject.FindProperty("viewRadius").intValue = 1;
            worldObject.FindProperty("verticesPerSide").intValue = 33;
            worldObject.FindProperty("worldSeed").intValue = 78231;
            worldObject.FindProperty("heightAmplitude").floatValue = 28f;
            worldObject.FindProperty("terrainMaterial").objectReferenceValue =
                MakeMaterial("ProceduralTerrain_Prototype", new Color(0.25f, 0.32f, 0.22f));
            worldObject.ApplyModifiedPropertiesWithoutUndo();
            var motor = bootstrap.AddComponent<PrototypePlayerMotor>();
            motor.target = player.transform;
            motor.vitals = vitals;
            motor.inventory = inventory;
            var missionDirector = bootstrap.AddComponent<BeyondHorizon.Realism.MissionDirector>();
            var starterMission = ScriptableObject.CreateInstance<BeyondHorizon.Realism.MissionDefinition>();
            starterMission.missionId = "first_supply_run";
            starterMission.title = "FIRST SUPPLY RUN";
            starterMission.briefing = "Collect the nearby supplies to prepare for the journey.";
            starterMission.objectives = new[]
            {
                new BeyondHorizon.Realism.MissionObjective { id = "wood", description = "Collect 3 wood", type = BeyondHorizon.Realism.ObjectiveType.CollectItem, targetId = "wood", requiredAmount = 3 },
                new BeyondHorizon.Realism.MissionObjective { id = "berries", description = "Collect 2 wild berries", type = BeyondHorizon.Realism.ObjectiveType.CollectItem, targetId = "berries", requiredAmount = 2 },
                new BeyondHorizon.Realism.MissionObjective { id = "scrap", description = "Collect 2 metal scrap", type = BeyondHorizon.Realism.ObjectiveType.CollectItem, targetId = "scrap", requiredAmount = 2 }
            };
            missionDirector.StartMission(starterMission);
            var resourceField = bootstrap.AddComponent<BeyondHorizon.Realism.ResourceFieldSpawner>();
            resourceField.target = player.transform;
            resourceField.missions = missionDirector;

            var saveService = bootstrap.AddComponent<BeyondHorizon.Realism.WorldSaveService>();
            var saveObject = new SerializedObject(saveService);
            saveObject.FindProperty("player").objectReferenceValue = player.transform;
            saveObject.FindProperty("vitals").objectReferenceValue = vitals;
            saveObject.FindProperty("weather").objectReferenceValue = weather;
            saveObject.FindProperty("inventory").objectReferenceValue = inventory;
            saveObject.ApplyModifiedPropertiesWithoutUndo();

            var hud = bootstrap.AddComponent<PrototypeSurvivalHUD>();
            hud.vitals = vitals;
            hud.inventory = inventory;
            hud.missions = missionDirector;
            hud.saveService = saveService;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("BEYOND HORIZON: first playable prototype scene generated. This is a greybox, not final realistic art.");
        }

        private static void CreateLandmark(string name, Vector3 position, Vector3 scale, Color color)
        {
            var landmark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            landmark.name = name + "_NOT_FINAL_ART";
            landmark.transform.position = position;
            landmark.transform.localScale = scale;
            landmark.GetComponent<Renderer>().sharedMaterial = MakeMaterial(name + "_Material", color);
            var collider = landmark.GetComponent<Collider>();
            if (collider) Object.DestroyImmediate(collider);
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name };
            material.color = color;
            return material;
        }
    }

}
#endif
