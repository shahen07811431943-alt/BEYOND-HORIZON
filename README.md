# BEYOND HORIZON

**Open-world 3D survival action-adventure — Unity 6 / URP Android target**

> **Status: production foundation in progress, not a finished game or APK.** The repository contains gameplay systems and production documentation. A clean Unity import, editor compilation, integrated playable scene, licensed art/audio assets and Android device validation are still release gates.

## Direction
A grounded open-world survival adventure with believable driving, combat, weather, day/night, enemy perception, resource management, missions, streamed terrain and persistent progress. Android is the first target, with scalable quality tiers.

## Gameplay systems
- Vehicle dynamics using WheelColliders: suspension/contact, torque and gear ratios, braking, handbrake, downforce and anti-roll.
- Weather/time: continuous day/night, sun intensity, ambient color, fog, rain and weather hooks.
- Survival vitals: health, hunger, thirst, stamina and body temperature.
- Enemy perception: field of view, occlusion, hearing events from footsteps, last-known-position search and NavMesh behavior.
- Projectile simulation: gravity, drag, collision and distance/velocity damage falloff.
- Versioned JSON save/load for player transform, survival state, world time and seed.
- Seeded terrain tile streaming with bounded active radius and a per-frame generation budget.
- Adaptive three-tier performance controller with frame-time sampling and hysteresis.
- Surface-based footsteps, world-noise events, data-driven mission objectives and layered cross-fading world ambience.


## Confirmed game mode: offline single-player
- No account, login, matchmaking, game server or internet connection is required for the core game loop.
- Local save is enabled; cloud save and online matchmaking are disabled in the default profile.
- Runtime defaults are loaded from `Assets/Resources/GameModeConfig.json` by `OfflineGameModeSettings`.
- Offline profile validation runs in GitHub Actions. This static check does not replace Unity Editor compilation, Android packaging or on-device QA.

## Production documentation
- [Realism architecture](Docs/REALISM_ARCHITECTURE.md)
- [Quality and asset pipeline](Docs/AAA_QUALITY_AND_ASSET_PIPELINE.md)
- [Approved art and audio toolchain](Docs/PRODUCTION_TOOLCHAIN.md)
- [Art asset register](Docs/ART_ASSET_REGISTER.md)
- [Production roadmap](Docs/PRODUCTION_ROADMAP.md)

## Toolchain
Unity 6 + URP is the runtime. Blender is the primary 3D authoring tool; Material Maker and Krita/GIMP support PBR material and texture production. Poly Haven and ambientCG are preferred starting sources for CC0 HDRIs/materials. Audacity and Unity Audio Mixer support the first audio pass; Sonniss and approved Kenney/Freesound packs provide sound sources subject to each asset's license.

## Integration requirements
Systems require configured Unity GameObjects and references. Vehicles need a Rigidbody and four WheelColliders. Enemies need NavMeshAgent and a baked NavMesh. The world streamer needs a target, terrain material and vegetation prefabs. Footsteps are called by animation events. MissionDefinition assets must be authored and connected to UI/reward systems. WorldAudioDirector requires approved ambience clips assigned in the Inspector.

**Important:** the repository still does not contain a complete playable Unity scene or a production art/audio library. The source archive in the conversation is a small starter project, not a complete world with finished character/vehicle/environment models. Do not describe a static source check as Unity compilation or an APK build.

## Required release gates
1. Integrate the complete Unity 6 source tree and package dependencies.
2. Import and compile in the pinned Unity Editor; fix all errors.
3. Create one polished, playable biome and connect every gameplay system.
4. Add original or properly licensed characters, vehicles, environment kits, animation, sound and missions.
5. Run automated tests, profile CPU/GPU/memory/thermal behavior and test on actual Android devices.
6. Produce a signed APK/AAB only after all acceptance gates pass.

## Platform strategy
Use URP for scalable Android and broad platform reach. Consider HDRP only for a separate high-end PC/console target after a deliberate platform decision. Never assume high-end graphics settings are safe on mobile.

## Security and licensing
Never commit Unity license files, passwords, signing keys or keystores. Record commercial-use rights for every third-party asset.
