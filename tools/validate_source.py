import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
required = [
    "Assets/Scripts/Realism/VehiclePhysicsController.cs",
    "Assets/Scripts/Realism/WeatherAndTimeSystem.cs",
    "Assets/Scripts/Realism/SurvivalVitals.cs",
    "Assets/Scripts/Realism/EnemyPerceptionAI.cs",
    "Assets/Scripts/Realism/ProjectileBallistics.cs",
    "Assets/Scripts/Realism/WorldSaveService.cs",
    "Assets/Scripts/World/WorldStreamingDirector.cs",
    "Assets/Scripts/Realism/AdaptivePerformanceDirector.cs",
    "Assets/Scripts/Realism/SurfaceAudioAndNoise.cs",
    "Assets/Scripts/Realism/WorldAudioDirector.cs",
    "Assets/Scripts/Realism/ObjectiveMissionSystem.cs",
    "Assets/Scripts/Realism/ResourceGatheringSystem.cs",
    "Assets/Scripts/Realism/WorldInteractionSystem.cs",
    "Docs/REALISM_ARCHITECTURE.md",
    "Docs/PRODUCTION_ROADMAP.md",
    "Docs/AAA_QUALITY_AND_ASSET_PIPELINE.md",
    "Docs/ART_ASSET_REGISTER.md",
    "Docs/PRODUCTION_TOOLCHAIN.md",
    "ProjectSettings/ProjectVersion.txt",
    "Packages/manifest.json",
    "Assets/Editor/FirstPlayableSliceBuilder.cs",
    "Assets/Scripts/Prototype/PrototypeGameplay.cs",
    "Assets/Scripts/Prototype/PrototypeSurvivalHUD.cs",
    "Assets/Plugins/Android/AndroidManifest.xml",
]

errors = []
for rel in required:
    path = ROOT / rel
    if not path.is_file():
        errors.append("missing file: " + rel)
        continue
    data = path.read_text(encoding="utf-8")
    if path.suffix == ".cs":
        if data.count("{") != data.count("}"):
            errors.append("unbalanced braces: " + rel)
        if "using UnityEngine;" not in data:
            errors.append("missing UnityEngine import: " + rel)
    print("CHECKED " + rel)


builder_path = ROOT / "Assets/Editor/FirstPlayableSliceBuilder.cs"
if builder_path.is_file():
    builder = builder_path.read_text(encoding="utf-8")
    for token in (
        "GetComponents<Collider>()",
        "AddComponent<BeyondHorizon.Realism.SurvivalVitals>()",
        "AddComponent<BeyondHorizon.Realism.WeatherAndTimeSystem>()",
        "AddComponent<BeyondHorizon.Realism.WorldSaveService>()",
        "AddComponent<PrototypeSurvivalHUD>()",
        'FindProperty("player")',
        'FindProperty("vitals")',
        'FindProperty("weather")',
        'FindProperty("resourceField")',
        'FindProperty("missions")',
        'FindProperty("interactions")',
        "AddComponent<BeyondHorizon.Realism.WorldInteractionField>()",
        "interactionField.target = player.transform",
        "AddComponent<BeyondHorizon.World.WorldStreamingDirector>()",
        'FindProperty("target")',
        'FindProperty("terrainMaterial")',
        "motor.vitals = vitals",
        "AddComponent<BeyondHorizon.Realism.PlayerResourceInventory>()",
        "AddComponent<BeyondHorizon.Realism.ResourceFieldSpawner>()",
        "motor.inventory = inventory",
        "AddComponent<BeyondHorizon.Realism.MissionDirector>()",
        "FindProperty(\"startStarterMissionOnAwake\")",
        "resourceField.missions = missionDirector",
        "hud.missions = missionDirector",
    ):
        if token not in builder:
            errors.append("playable scene is missing runtime wiring: " + token)


stream_path = ROOT / "Assets/Scripts/World/WorldStreamingDirector.cs"
if stream_path.is_file():
    stream_code = stream_path.read_text(encoding="utf-8")
    for token in ("pending.Clear()", "ReleaseTile(loaded[key])", "Destroy(filter.sharedMesh)"):
        if token not in stream_code:
            errors.append("world streaming lifecycle is missing: " + token)

motor_path = ROOT / "Assets/Scripts/Prototype/PrototypeGameplay.cs"
if motor_path.is_file():
    motor_code = motor_path.read_text(encoding="utf-8")
    for token in ("Touchscreen.current", "primaryTouch.delta.ReadValue()", "Screen.width - 220f", "TryUseStamina(16f * Time.deltaTime)", "Physics.OverlapSphere", "GatherableResource", "WorldInteractable", "TryInteract(inventory, target)"):
        if token not in motor_code:
            errors.append("mobile camera or stamina control is missing: " + token)

interaction_path = ROOT / "Assets/Scripts/Realism/WorldInteractionSystem.cs"
if interaction_path.is_file():
    interaction_code = interaction_path.read_text(encoding="utf-8")
    for token in ("WorldInteractableKind", "TryInteract", "ExportStates()", "RestoreStates(WorldInteractionState[] saved)", "first_supply_crate", "roadside_gate"):
        if token not in interaction_code:
            errors.append("world interaction system is missing: " + token)

resource_path = ROOT / "Assets/Scripts/Realism/ResourceGatheringSystem.cs"
if resource_path.is_file():
    resource_code = resource_path.read_text(encoding="utf-8")
    for token in ("TryAdd(string id, int amount)", "UsedCapacity", "TryCollect", "Physics.Raycast", "director.ReportProgress(ObjectiveType.CollectItem, resourceId, amount)", "ownerField.MarkCollected(spawnId)", "ExportCollected()", "RestoreCollected(string[] ids)", "if (collectedIds.Contains(id)) return;"):
        if token not in resource_code:
            errors.append("resource gathering system is missing: " + token)

mission_path = ROOT / "Assets/Scripts/Realism/ObjectiveMissionSystem.cs"
if mission_path.is_file():
    mission_code = mission_path.read_text(encoding="utf-8")
    for token in ("StartMission", "StartStarterMission", "ReportProgress", "MissionCompleted", "ExportProgress()", "RestoreProgress(MissionProgressSave saved)", "completed=!string.IsNullOrEmpty(completedMissionId)"):
        if token not in mission_code:
            errors.append("mission system is missing: " + token)

save_path = ROOT / "Assets/Scripts/Realism/WorldSaveService.cs"
if save_path.is_file():
    save_code = save_path.read_text(encoding="utf-8")
    if 'SavePath+".bak"' not in save_code or 'File.Move(temp,SavePath)' not in save_code:
        errors.append("local save replacement must preserve/restore the previous save")
    for token in ("resourceInventory=inventory?inventory.ExportItems()", "inventory.RestoreItems(data.resourceInventory)", "resourceField.RestoreCollected(data.collectedResourceIds)", "missions.RestoreProgress(data.missionProgress)", "missionProgress=missions?missions.ExportProgress():null", "collectedResourceIds=resourceField?resourceField.ExportCollected():Array.Empty<string>()",
        "worldInteractions=interactions?interactions.ExportStates():Array.Empty<WorldInteractionState>()",
        "interactions.RestoreStates(data.worldInteractions)"):
        if token not in save_code:
            errors.append("local save does not preserve resource inventory: " + token)

manifest_path = ROOT / "Packages/manifest.json"
if manifest_path.is_file():
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
        if "com.unity.render-pipelines.universal" not in manifest.get("dependencies", {}):
            errors.append("URP package missing from Packages/manifest.json")
    except json.JSONDecodeError as exc:
        errors.append("invalid Packages/manifest.json: " + str(exc))

game_mode_path = ROOT / "Assets/Resources/GameModeConfig.json"
if game_mode_path.is_file():
    try:
        mode = json.loads(game_mode_path.read_text(encoding="utf-8"))
        for key in ("networkingEnabled", "cloudSaveEnabled", "onlineMatchmakingEnabled"):
            if mode.get(key) is not False:
                errors.append("offline profile must keep " + key + " false")
    except json.JSONDecodeError as exc:
        errors.append("invalid GameModeConfig.json: " + str(exc))

manifest_xml = ROOT / "Assets/Plugins/Android/AndroidManifest.xml"
if manifest_xml.is_file():
    xml_text = manifest_xml.read_text(encoding="utf-8")
    for permission in ("android.permission.INTERNET", "android.permission.ACCESS_NETWORK_STATE", "android.permission.ACCESS_WIFI_STATE"):
        if permission not in xml_text or 'tools:node="remove"' not in xml_text:
            errors.append("Android manifest must remove network permission: " + permission)

if errors:
    print("\n".join("ERROR " + error for error in errors))
    sys.exit(1)

print("PASS: project skeleton, URP manifest, offline profile and basic C# structure. This is not a Unity compilation.")
