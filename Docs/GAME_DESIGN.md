# BEYOND HORIZON — Game Design Specification

## 1. Product definition
A third-person, open-world 3D action-adventure and survival game designed primarily for Android. The experience combines exploration, combat, driving, resource management and environmental discovery. The visual target is premium mobile realism with scalable quality, not a promise of desktop/AAA parity on every phone.

## 2. World structure
The world is divided into streamed regions to control memory and loading:
- Mountain ranges, rocky valleys, forests and wilderness.
- Caves, abandoned facilities and underground routes.
- Villages, small towns, industrial locations and safe hubs.
- Roads, bridges, tunnels, off-road tracks and checkpoints.
- Rivers, lakes, shorelines and water crossings.
Each region needs a navigation map, spawn rules, points of interest, traversal links, resource distribution and performance budget. Use additive scene loading or addressable world chunks; do not keep the entire world active at once.

## 3. Player experience
- Third-person locomotion: walk, run, sprint, jump, crouch and interact.
- Camera follow, adjustable sensitivity, collision handling and optional aim mode.
- Health, stamina, hunger and thirst.
- Inventory, equipment, healing and crafting (planned).
- Context actions and touch-first controls with safe-area-aware layout.

## 4. Combat
- Ranged and close combat (planned expansion).
- Weapon data: damage, range, fire rate, reload, recoil, spread and ammunition.
- Hit detection, damage types, enemy awareness and cover behavior.
- Enemy archetypes, patrol, investigate, pursue, attack and retreat states.
- Difficulty and accessibility settings.
The starter currently contains only a simple hitscan weapon and basic pursuit enemy. It is not a complete combat AI system.

## 5. Vehicles
- Enter/exit interaction, acceleration, braking, steering and reverse.
- Vehicle health, fuel, traction and damage (planned).
- Different handling profiles for road and off-road vehicles.
- Mobile driving controls and camera modes (must be implemented before calling driving complete).
The included controller is a prototype and requires input integration, tuning and device testing.

## 6. Survival and progression
- Hunger, thirst, stamina and health.
- Gatherable resources, food, water, shelter and crafting (planned).
- Day/night cycle and weather influence (planned expansion).
- Save slots, checkpoints, mission progression and world-state persistence.
The starter persistence is intentionally basic and should be replaced with versioned, validated save data before release.

## 7. World simulation
- Day/night lighting and sky progression.
- Weather states: clear, cloudy, rain, fog and storms (planned).
- Wildlife and NPC activity schedules (planned).
- Ambient audio, footsteps, vehicle sounds, environmental effects and spatial audio (planned).
- World streaming, LODs, occlusion and pooled actors.

## 8. UI/UX
- Touch joystick and contextual action buttons.
- HUD for health, stamina, hunger and thirst.
- Pause, settings, map, inventory, mission log and accessibility screens (planned).
- Adjustable sensitivity, control placement, graphics quality, language and subtitles.
- Android safe-area handling, pause/resume lifecycle and low-memory recovery.

## 9. Technical architecture
- Unity 6 + URP.
- C# gameplay modules separated by responsibility.
- Data-driven ScriptableObjects for items, weapons, enemies, vehicles, missions and biomes (planned).
- Addressables/additive scenes for world streaming (planned).
- Object pooling, LOD groups, baked lighting and profiling budgets.
- Automated static validation and CI Android builds through GitHub Actions.

## 10. Android performance targets
Targets must be measured on real devices and adjusted by device tier:
- Low tier: stable 30 FPS with reduced shadows, effects, resolution and view distance.
- Mid tier: target 30–45 FPS with balanced quality.
- High tier: target 60 FPS where thermals and hardware permit.
- Avoid unbounded allocations in Update; pool projectiles/effects; cap active AI; stream world assets; compress textures appropriately.
- Monitor RAM, GPU time, CPU time, thermal throttling, battery drain, load times and crash rate.

## 11. Production acceptance criteria
A feature is complete only when it has implementation, test coverage or repeatable test steps, performance measurements on target Android devices, and documented known limitations. No APK is considered release-ready until clean build, install, launch, gameplay, pause/resume, save/load and thermal/performance checks pass.

## 12. Current baseline status
Implemented in starter: greybox bootstrap, third-person controller/camera, basic touch controls, hitscan weapon, health, simple enemy pursuit, prototype vehicle controller, survival meters, basic PlayerPrefs save, day/night cycle, editor scene generator and CI workflow definitions.
Not yet implemented: finished world art/content, seamless streaming, advanced AI, full inventory/crafting/quests, polished animation, audio, weather, complete vehicle entry/exit and touch driving, production save migration, localization, release signing and device QA.
