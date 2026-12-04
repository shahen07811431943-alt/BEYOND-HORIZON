using System;
using UnityEngine;
using UnityEngine.Audio;

namespace BeyondHorizon.Realism
{
    [Serializable]
    public sealed class WorldAmbienceLayer
    {
        public string layerName = "Forest";
        public AudioClip clip;
        [Range(0f, 1f)] public float targetWeight;
        [Range(0f, 1f)] public float volume = 0.7f;
        [Min(0.01f)] public float fadeSpeed = 0.35f;
        public bool spatial;
        [Range(0f, 1f)] public float spatialBlend = 0f;
        [Min(1f)] public float maxDistance = 80f;

        [NonSerialized] internal AudioSource source;
        [NonSerialized] internal float currentWeight;
    }

    /// <summary>
    /// Cross-fades authored ambience beds for biome, weather and time-of-day.
    /// Assign licensed clips in the Inspector; this component intentionally ships without audio assets.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldAudioDirector : MonoBehaviour
    {
        [SerializeField] private AudioMixerGroup ambienceMixer;
        [SerializeField] private WorldAmbienceLayer[] layers = Array.Empty<WorldAmbienceLayer>();
        [SerializeField, Range(0f, 1f)] private float masterAmbience = 1f;
        [SerializeField, Min(0.01f)] private float masterFadeSpeed = 0.5f;

        private float currentMaster = 1f;

        private void Awake()
        {
            if (layers == null) return;
            foreach (var layer in layers)
            {
                if (layer == null || layer.clip == null) continue;
                var child = new GameObject("Ambience_" + layer.layerName);
                child.transform.SetParent(transform, false);
                var source = child.AddComponent<AudioSource>();
                source.clip = layer.clip;
                source.loop = true;
                source.playOnAwake = false;
                source.outputAudioMixerGroup = ambienceMixer;
                source.spatialBlend = layer.spatial ? layer.spatialBlend : 0f;
                source.maxDistance = layer.maxDistance;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
                source.volume = 0f;
                layer.source = source;
                source.Play();
            }
        }

        private void Update()
        {
            currentMaster = Mathf.MoveTowards(currentMaster, masterAmbience,
                masterFadeSpeed * Time.unscaledDeltaTime);

            if (layers == null) return;
            foreach (var layer in layers)
            {
                if (layer == null || layer.source == null) continue;
                layer.currentWeight = Mathf.MoveTowards(layer.currentWeight,
                    Mathf.Clamp01(layer.targetWeight),
                    Mathf.Max(0.01f, layer.fadeSpeed) * Time.unscaledDeltaTime);
                layer.source.volume = layer.currentWeight * layer.volume * currentMaster;
            }
        }

        public void SetLayerWeight(string layerName, float weight)
        {
            if (layers == null || string.IsNullOrWhiteSpace(layerName)) return;
            foreach (var layer in layers)
                if (layer != null && string.Equals(layer.layerName, layerName, StringComparison.OrdinalIgnoreCase))
                    layer.targetWeight = Mathf.Clamp01(weight);
        }

        public void SetMasterAmbience(float volume)
        {
            masterAmbience = Mathf.Clamp01(volume);
        }

        public void StopAllLayers()
        {
            if (layers == null) return;
            foreach (var layer in layers)
                if (layer != null) layer.targetWeight = 0f;
        }

        private void OnDestroy()
        {
            if (layers == null) return;
            foreach (var layer in layers)
            {
                if (layer?.source == null) continue;
                layer.source.Stop();
                if (Application.isPlaying) Destroy(layer.source.gameObject);
            }
        }
    }
}
