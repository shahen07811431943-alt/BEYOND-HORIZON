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

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Prototype_Ground_NOT_FINAL_ART";
            ground.transform.localScale = new Vector3(30f, 1f, 30f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial("Ground_Prototype", new Color(0.20f, 0.28f, 0.18f));

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player_Prototype_NOT_FINAL_CHARACTER";
            player.transform.position = new Vector3(0f, 1.1f, 0f);
            player.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            player.AddComponent<CapsuleCollider>();
            var controller = player.AddComponent<CharacterController>();
            Object.DestroyImmediate(player.GetComponent<Rigidbody>());
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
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

            var bootstrap = new GameObject("FirstPlayableSliceBootstrap");
            bootstrap.AddComponent<PrototypePlayerMotor>();
            bootstrap.GetComponent<PrototypePlayerMotor>().target = player.transform;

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

    public sealed class PrototypePlayerMotor : MonoBehaviour
    {
        public Transform target;
        private CharacterController controller;
        private float verticalVelocity;
        private Vector2 touchMove;
        private bool jumpQueued;

        private void Awake()
        {
            if (target) controller = target.GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!target) return;
            if (!controller) controller = target.GetComponent<CharacterController>();
            if (!controller) return;

            float x = touchMove.x;
            float z = touchMove.y;
#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null)
            {
                x += (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
                   - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
                z += (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
                   - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
                if (keyboard.spaceKey.wasPressedThisFrame) jumpQueued = true;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            x += Input.GetAxisRaw("Horizontal");
            z += Input.GetAxisRaw("Vertical");
            if (Input.GetButtonDown("Jump")) jumpQueued = true;
#endif
            Vector3 move = new Vector3(Mathf.Clamp(x, -1f, 1f), 0f, Mathf.Clamp(z, -1f, 1f));
            if (move.sqrMagnitude > 1f) move.Normalize();
            move = Quaternion.Euler(0f, Camera.main ? Camera.main.transform.eulerAngles.y : 0f, 0f) * move;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (controller.isGrounded && jumpQueued) verticalVelocity = 6f;
            jumpQueued = false;
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
            controller.Move((move * 4.2f + Vector3.up * verticalVelocity) * Time.deltaTime);
            if (move.sqrMagnitude > 0.01f)
                target.rotation = Quaternion.Slerp(target.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
        }

        private void OnGUI()
        {
            const int size = 64;
            float left = 24f;
            float bottom = Screen.height - 24f - size;
            GUIStyle button = new GUIStyle(GUI.skin.button) { fontSize = 24, fontStyle = FontStyle.Bold };
            GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = 18, normal = { textColor = Color.white } };
            GUI.Label(new Rect(20f, 16f, 360f, 30f), "BEYOND HORIZON | OFFLINE PROTOTYPE", label);

            touchMove = Vector2.zero;
            if (GUI.RepeatButton(new Rect(left + size, bottom - size - 8f, size, size), "UP", button)) touchMove.y += 1f;
            if (GUI.RepeatButton(new Rect(left + size, bottom + size + 8f, size, size), "DOWN", button)) touchMove.y -= 1f;
            if (GUI.RepeatButton(new Rect(left, bottom, size, size), "LEFT", button)) touchMove.x -= 1f;
            if (GUI.RepeatButton(new Rect(left + size * 2f, bottom, size, size), "RIGHT", button)) touchMove.x += 1f;
            if (GUI.Button(new Rect(Screen.width - 112f, Screen.height - 112f, 88f, 88f), "JUMP", button))
                jumpQueued = true;
        }
    }

    public sealed class PrototypeThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        private void LateUpdate()
        {
            if (!target) return;
            Vector3 desired = target.position + target.rotation * new Vector3(0f, 3.0f, -5.5f);
            transform.position = Vector3.Lerp(transform.position, desired, 8f * Time.deltaTime);
            transform.LookAt(target.position + Vector3.up * 1.1f);
        }
    }
}
#endif
