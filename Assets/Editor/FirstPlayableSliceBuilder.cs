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

            var bootstrap = new GameObject("FirstPlayableSliceBootstrap");
            bootstrap.AddComponent<PrototypePlayerMotor>();
            bootstrap.GetComponent<PrototypePlayerMotor>().target = player.transform;

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("BEYOND HORIZON: first playable prototype scene generated. This is a greybox, not final realistic art.");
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
        private void Awake() { if (target) controller = target.GetComponent<CharacterController>(); }
        private void Update()
        {
            if (!target || !controller) return;
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 move = new Vector3(x, 0f, z);
            if (move.sqrMagnitude > 1f) move.Normalize();
            move = Quaternion.Euler(0f, Camera.main ? Camera.main.transform.eulerAngles.y : 0f, 0f) * move;
            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            if (controller.isGrounded && Input.GetButtonDown("Jump")) verticalVelocity = 6f;
            verticalVelocity += Physics.gravity.y * Time.deltaTime;
            controller.Move((move * 4.2f + Vector3.up * verticalVelocity) * Time.deltaTime);
            if (move.sqrMagnitude > 0.01f) target.rotation = Quaternion.Slerp(target.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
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
