using System;
using System.Collections.Generic;
using UnityEngine;

namespace BeyondHorizon.Realism
{
    public enum WorldInteractableKind { Door, SupplyContainer }

    [Serializable]
    public sealed class WorldInteractionState
    {
        public string id;
        public bool opened;
        public bool consumed;
    }

    public sealed class WorldInteractable : MonoBehaviour
    {
        public string interactableId;
        public string displayName;
        public WorldInteractableKind kind;
        public string rewardResourceId = "scrap";
        [Min(1)] public int rewardAmount = 4;
        public WorldInteractionField owner;
        private bool opened;
        private bool consumed;
        private Quaternion closedRotation;

        private void Awake()
        {
            closedRotation = transform.rotation;
        }

        public float DistanceTo(Transform actor) =>
            actor ? Vector3.Distance(actor.position, transform.position) : float.MaxValue;

        public bool TryInteract(PlayerResourceInventory inventory, Transform actor)
        {
            if (!actor || consumed || DistanceTo(actor) > 3.1f) return false;

            if (kind == WorldInteractableKind.Door)
            {
                opened = !opened;
                transform.rotation = opened
                    ? closedRotation * Quaternion.Euler(0f, 100f, 0f)
                    : closedRotation;
                owner?.RecordState(this);
                return true;
            }

            if (!inventory || !inventory.TryAdd(rewardResourceId, rewardAmount))
                return false;

            consumed = true;
            owner?.RecordState(this);
            gameObject.SetActive(false);
            return true;
        }

        public WorldInteractionState ExportState() =>
            new WorldInteractionState { id = interactableId, opened = opened, consumed = consumed };

        public void RestoreState(WorldInteractionState state)
        {
            if (state == null) return;
            opened = state.opened;
            consumed = state.consumed;
            transform.rotation = opened
                ? closedRotation * Quaternion.Euler(0f, 100f, 0f)
                : closedRotation;
            if (consumed) gameObject.SetActive(false);
        }
    }

    /// <summary>Spawns deterministic offline doors and supply containers and persists their state.</summary>
    public sealed class WorldInteractionField : MonoBehaviour
    {
        public Transform target;
        private bool spawned;
        private readonly Dictionary<string, WorldInteractionState> states =
            new Dictionary<string, WorldInteractionState>();

        public WorldInteractionState[] ExportStates()
        {
            var result = new WorldInteractionState[states.Count];
            int index = 0;
            foreach (var pair in states)
            {
                var s = pair.Value;
                result[index++] = new WorldInteractionState
                {
                    id = s.id, opened = s.opened, consumed = s.consumed
                };
            }
            return result;
        }

        public void RestoreStates(WorldInteractionState[] saved)
        {
            states.Clear();
            if (saved == null) return;
            foreach (var state in saved)
                if (state != null && !string.IsNullOrWhiteSpace(state.id))
                    states[state.id] = state;
            foreach (var item in FindObjectsOfType<WorldInteractable>())
                if (item && states.TryGetValue(item.interactableId, out var state))
                    item.RestoreState(state);
        }

        public void RecordState(WorldInteractable item)
        {
            if (!item || string.IsNullOrWhiteSpace(item.interactableId)) return;
            states[item.interactableId] = item.ExportState();
        }

        private void Update()
        {
            if (spawned || !target) return;
            if (!TryFindGround(target.position + Vector3.up * 120f, out _)) return;

            SpawnDoor(target.position + new Vector3(0f, 0f, 31f));
            SpawnContainer(target.position + new Vector3(6f, 0f, 34f));
            spawned = true;
        }

        private bool TryFindGround(Vector3 origin, out RaycastHit ground)
        {
            var hits = Physics.RaycastAll(origin, Vector3.down, 300f);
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

        private void SpawnDoor(Vector3 position)
        {
            if (!TryFindGround(new Vector3(position.x, target.position.y + 120f, position.z), out var ground))
                return;

            var pivot = new GameObject("Interactable_Roadside_Gate");
            pivot.transform.position = ground.point;
            var leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "Gate_Leaf";
            leaf.transform.SetParent(pivot.transform, false);
            leaf.transform.localPosition = new Vector3(0.85f, 1.1f, 0f);
            leaf.transform.localScale = new Vector3(1.7f, 2.2f, 0.16f);
            var renderer = leaf.GetComponent<Renderer>();
            renderer.sharedMaterial = MakeMaterial("Gate_Material", new Color(0.24f, 0.27f, 0.29f));
            var item = pivot.AddComponent<WorldInteractable>();
            item.interactableId = "roadside_gate";
            item.displayName = "Roadside Gate";
            item.kind = WorldInteractableKind.Door;
            item.owner = this;
            ApplySaved(item);
        }

        private void SpawnContainer(Vector3 position)
        {
            if (!TryFindGround(new Vector3(position.x, target.position.y + 120f, position.z), out var ground))
                return;

            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Interactable_Supply_Crate";
            crate.transform.position = ground.point + Vector3.up * 0.48f;
            crate.transform.localScale = new Vector3(1.1f, 0.95f, 0.85f);
            crate.GetComponent<Renderer>().sharedMaterial =
                MakeMaterial("Supply_Crate_Material", new Color(0.42f, 0.25f, 0.12f));
            var item = crate.AddComponent<WorldInteractable>();
            item.interactableId = "first_supply_crate";
            item.displayName = "Supply Crate";
            item.kind = WorldInteractableKind.SupplyContainer;
            item.rewardResourceId = "scrap";
            item.rewardAmount = 4;
            item.owner = this;
            ApplySaved(item);
        }

        private void ApplySaved(WorldInteractable item)
        {
            if (states.TryGetValue(item.interactableId, out var state))
                item.RestoreState(state);
            else
                RecordState(item);
        }

        private static Material MakeMaterial(string name, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            return new Material(shader) { name = name, color = color };
        }
    }
}