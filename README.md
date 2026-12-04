# BEYOND HORIZON

**Open-world 3D action-adventure / survival game for Android**  
Engine target: Unity 6 (6000.0.35f1) · Universal Render Pipeline · ARM64 / IL2CPP

> Project status: playable-systems prototype / greybox foundation. This repository is the start of production, not a finished AAA game. The current code has not yet been compiled or device-tested in Unity in this environment.

## Vision
A large seamless-feeling world built from streamed regions: mountains, valleys, forests, caves, settlements, roads, bridges, tunnels, rivers and lakes. Core pillars are exploration, combat, driving and survival.

## Included in the starter
- Third-person player movement and follow camera.
- Mobile touch input: virtual joystick and action buttons.
- Basic hitscan weapon and health.
- Prototype vehicle controller.
- Simple enemy pursuit AI.
- Hunger, thirst and stamina survival values.
- Basic save/load using Unity PlayerPrefs.
- Day/night cycle.
- Runtime greybox scene bootstrap and Editor scene generator.
- Android build settings helper.
- GitHub Actions validation and Android build workflows.

## Target platform and quality goals
- Android phones; ARM64; IL2CPP; minimum Android API 26, target API 35 (verify against the installed Unity/SDK toolchain before release).
- URP with scalable quality tiers, dynamic resolution where supported, baked lighting for static environments, LOD groups, occlusion culling, GPU instancing and additive scene streaming.
- Touch-first UI, adjustable sensitivity, safe-area support, pause/settings screens and configurable graphics.
- World systems planned: terrain biomes, weather, wildlife, NPC schedules, quests, inventory, crafting, equipment, vehicles, enemy factions, audio and save slots.

## Open in Unity
1. Download or clone this repository.
2. Open the Unity project folder in Unity Hub using Unity **6000.0.35f1** (or a compatible Unity 6 release).
3. Allow Package Manager to resolve dependencies.
4. Open **Tools → Beyond Horizon → Generate Prototype Scene** if the scene asset is not present.
5. Press Play to inspect the greybox prototype.
6. Switch Build Settings to Android and install Android Build Support (SDK/NDK + OpenJDK) through Unity Hub.

## Build APK with GitHub Actions
The workflow `.github/workflows/android-build.yml` supports manual dispatch and tags beginning with `v`. Add a repository Actions secret named `UNITY_LICENSE` containing a valid Unity license activation string. Never commit license files, passwords, keystores or signing keys. The generated APK is uploaded as a workflow artifact only after a successful build.

## Repository map
- `Assets/Scripts` — runtime gameplay systems.
- `Assets/Editor` — editor utilities and prototype scene generation.
- `Packages/manifest.json` — Unity package dependencies.
- `ProjectSettings/ProjectVersion.txt` — Unity editor version.
- `Docs/GAME_DESIGN.md` — complete game vision and feature specification.
- `Docs/ROADMAP.md` — staged production roadmap.
- `.github/workflows` — validation and Android build automation.

## Important limitations
The current starter uses greybox geometry and placeholder gameplay. It does not yet contain production art, a finished open world, advanced animation, multiplayer, full quest content, vehicle interiors, cinematic audio, anti-cheat, optimized streaming, or release certification. These are explicit production milestones, not features to claim as complete. Test on representative Android devices and profile memory, thermal behavior, frame time and battery use before release.

## License
No third-party assets are included. Add a project license before public distribution and verify licenses for every imported asset and package.
