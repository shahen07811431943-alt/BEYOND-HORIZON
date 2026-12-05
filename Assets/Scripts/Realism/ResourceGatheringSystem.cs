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
        public int UsedCapacity
        {
            get { int total = 0; foreach (var item in items) if (item != null) total += Mathf.Max(0, item.amount); return total; }
        }
    }

    /// <summary>World resource that can be collected once by approaching and interacting.</summary>
    public sealed class GatherableResource : MonoBehaviour
    {
        [SerializeField] private string resourceId = "wood";
        [SerializeField] private string displayName = "Wood";
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField, Min(0.5f)] private float interactionRange = 2.8f;
        private bool collected;

        public string DisplayName => displayName;
        public float DistanceTo(Transform actor) => actor ? Vector3.Distance(actor.position, transform.position) : float.MaxValue;

        public bool TryCollect(PlayerResourceInventory inventory, Transform actor)
        {
            if (collected || !inventory || !actor || DistanceTo(actor) > interactionRange) return false;
            if (!inventory.TryAdd(resourceId, amount)) return false;
            collected = true;
            gameObject.SetActive(false);
            return true;
        }
    }
}
