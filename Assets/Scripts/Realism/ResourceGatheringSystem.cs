using System;
using System.Collections.Generic;
using UnityEngine;

namespace BeyondHorizon.Realism
{
    [Serializable]
    public sealed class ResourceCount
    {
        public string resourceId;
        public int amount;
    }

    /// <summary>Small local-only inventory for resources collected in the playable slice.</summary>
    public sealed class PlayerResourceInventory : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 24;
        [SerializeField] private List<ResourceCount> items = new List<ResourceCount>();
        public event Action Changed;

        public int GetAmount(string id)
        {
            var entry = items.Find(x => x != null && x.resourceId == id);
            return entry == null ? 0 : entry.amount;
        }

        public bool TryAdd(string id, int amount)
        {
            if (string.IsNullOrWhiteSpace(id) || amount <= 0) return false;
            int used = 0;
            foreach (var item in items) if (item != null) used += Mathf.Max(0, item.amount);
            if (used + amount > capacity) return false;
            var entry = items.Find(x => x != null && x.resourceId == id);
            if (entry == null) { entry = new ResourceCount { resourceId = id }; items.Add(entry); }
            entry.amount += amount;
            Changed?.Invoke();
            return true;
        }

        public IReadOnlyList<ResourceCount> Items => items;

        public ResourceCount[] ExportItems()
        {
            var copy = new ResourceCount[items.Count];
            for (int i = 0; i < items.Count; i++)
                copy[i] = items[i] == null ? new ResourceCount() : new ResourceCount { resourceId = items[i].resourceId, amount = items[i].amount };
            return copy;
        }

        public void RestoreItems(ResourceCount[] saved)
        {
            items.Clear();
            if (saved != null)
            {
                foreach (var entry in saved)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.resourceId) || entry.amount <= 0) continue;
                    int accepted = Mathf.Min(entry.amount, Mathf.Max(0, capacity - UsedCapacity));
                    if (accepted <= 0) break;
                    items.Add(new ResourceCount { resourceId = entry.resourceId, amount = accepted });
                }
            }
            Changed?.Invoke();
        }
        public int UsedCapacity
        {
            get { int total = 0; foreach (var item in items) if (item != null) total += Mathf.Max(0, item.amount); return total; }
        }
    }

    /// <summary>World resource that can be collected once by approaching and interacting.</summary>
    public sealed class GatherableResource : MonoBehaviour
    {
        public string resourceId = "wood";
        public string displayName = "Wood";
        [Min(1)] public int amount = 1;
        [Min(0.5f)] public float interactionRange = 2.8f;
        public MissionDirector missionDirector;
        public ResourceFieldSpawner ownerField;
        public string spawnId;
        private bool collected;

        public string DisplayName => displayName;
        public float DistanceTo(Transform actor) => actor ? Vector3.Distance(actor.position, transform.position) : float.MaxValue;

        public bool TryCollect(PlayerResourceInventory inventory, Transform actor, MissionDirector missions = null)
        {
            if (collected || !inventory || !actor || DistanceTo(actor) > interactionRange) return false;
            if (!inventory.TryAdd(resourceId, amount)) return false;
            collected = true;
            if (ownerField) ownerField.MarkCollected(spawnId);
            var director = missions ? missions : missionDirector;
            if (director) director.ReportProgress(ObjectiveType.CollectItem, resourceId, amount);
            gameObject.SetActive(false);
            return true;
        }
    }

    /// <summary>Creates a few test gathering points on the generated terrain for the first slice.</summary>
    public sealed class ResourceFieldSpawner : MonoBehaviour
    {
        public Transform target;
        public MissionDirector missions;
        private bool spawned;
        private readonly HashSet<string> collectedIds = new HashSet<string>();
        public string[] ExportCollected() { var result = new string[collectedIds.Count]; collectedIds.CopyTo(result); return result; }
        public void RestoreCollected(string[] ids) { collectedIds.Clear(); if (ids != null) foreach (var id in ids) if (!string.IsNullOrWhiteSpace(id)) collectedIds.Add(id); foreach (var node in FindObjectsOfType<GatherableResource>()) if (node && collectedIds.Contains(node.spawnId)) node.gameObject.SetActive(false); }
        public void MarkCollected(string id) { if (!string.IsNullOrWhiteSpace(id)) collectedIds.Add(id); }

        private void Update()
        {
            if (spawned || !target) return;
            Vector3 probe = target.position + Vector3.up * 120f;
            if (!TryFindGround(probe, out _)) return;
            SpawnAt(new Vector3(4f, 0f, 5f), "wood", "Wood", 3, new Color(0.42f, 0.24f, 0.10f));
            SpawnAt(new Vector3(-5f, 0f, 8f), "berries", "Wild Berries", 2, new Color(0.72f, 0.12f, 0.22f));
            SpawnAt(new Vector3(2f, 0f, 13f), "scrap", "Metal Scrap", 2, new Color(0.42f, 0.48f, 0.52f));
            spawned = true;
        }

        private bool TryFindGround(Vector3 origin, out RaycastHit ground)
        {
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, 300f);
            Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                if (hit.collider && !hit.collider.transform.IsChildOf(target))
                {
                    ground = hit;
                    return true;
                }
            }
            ground = default;
            return false;
        }

        private void SpawnAt(Vector3 offset, string id, string label, int count, Color tint)
        {
            // Saved pickups stay absent even when terrain streaming spawns them after LOAD.\n            if (collectedIds.Contains(id)) return;\n            Vector3 horizontal = target.position + offset;
            Vector3 origin = new Vector3(horizontal.x, target.position.y + 120f, horizontal.z);
            if (!TryFindGround(origin, out RaycastHit ground))
                return;

            GameObject pickup = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pickup.name = "Gatherable_" + id;
            pickup.transform.position = ground.point + Vector3.up * 0.45f;
            pickup.transform.localScale = Vector3.one * 0.65f;
            var renderer = pickup.GetComponent<Renderer>();
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { color = tint };
            renderer.sharedMaterial = material;
            var node = pickup.AddComponent<GatherableResource>();
            node.resourceId = id;
            node.displayName = label;
            node.amount = count;
            node.missionDirector = missions;
            node.ownerField = this;
            node.spawnId = id;
        }
    }
}
