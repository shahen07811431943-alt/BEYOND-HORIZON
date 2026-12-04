# BEYOND HORIZON

**Open-world 3D survival action-adventure — Unity 6 target**

> **Status: gameplay systems foundation, not a finished game or APK.** The repository has reusable Unity C# systems and production documentation. Full Unity project import, editor compilation, scene integration, licensed art production and Android device validation remain necessary.

## Direction
A grounded open-world survival adventure with believable driving, combat, weather, day/night, enemy perception, resource management, missions, streamed terrain and persistent progress. Target: polished Android experience with scalable quality tiers.

## Gameplay systems
- Vehicle dynamics using WheelColliders: suspension/contact, torque and gear ratios, front/rear torque distribution, braking, handbrake, downforce and anti-roll.
- Weather/time: continuous day/night, sun intensity, ambient color, fog, rain particles and weather audio.
- Survival vitals: health, hunger, thirst, stamina and body temperature.
- Enemy perception: field of view, occlusion, hearing events from footsteps, last-known-position search, NavMesh patrol and attack cooldown.
- Projectile simulation: gravity, drag, collision, effective range and distance/velocity damage falloff.
- Versioned JSON save/load for player transform, survival state, world time and seed.
- Seeded terrain tile streaming with bounded active radius and a per-frame generation budget.
- Adaptive three-tier performance controller with frame-time sampling and hysteresis.
- Surface-based footstep audio and data-driven mission objectives.

## Production documentation
- [Realism architecture](Docs/REALISM_ARCHITECTURE.md)
- [AAA quality and asset pipeline](Docs/AAA_QUALITY_AND_ASSET_PIPELINE.md)
- [Art asset register](Docs/ART_ASSET_REGISTER.md)
- [Production roadmap](Docs/PRODUCTION_ROADMAP.md)

## Integration requirements
Systems require configured Unity GameObjects and references. Vehicles need a Rigidbody and four WheelColliders. Enemies need NavMeshAgent and a baked NavMesh. The world streamer needs a target, terrain material and vegetation prefabs. Footstep sounds are called by animation events. MissionDefinition ScriptableObjects must be authored and connected to UI/reward systems.

**The repository is not yet a complete importable Unity project**: Assets, Packages/manifest.json, ProjectSettings, scenes, prefabs, materials, models, audio and UI assets still need full integration. The starter source archive is not represented as installed here. These code additions do not create finished art or a playable campaign.

## Required release gates
1. Integrate the full Unity 6 source tree and package dependencies.
2. Import and compile in the pinned Unity Editor; fix all errors.
3. Create one polished, playable biome and connect every gameplay system.
4. Add original or properly licensed characters, vehicles, environment kits, animation, sound and missions.
5. Run automated tests, profile CPU/GPU/memory/thermal behavior and test on actual Android devices.
6. Produce a signed APK/AAB only after all acceptance gates pass.

## Platform strategy
Use URP for scalable Android and broad platform reach. Consider HDRP only for a separate high-end PC/console target after a deliberate platform decision. Never assume high-end graphics settings are safe on mobile.

## Security and licensing
Never commit Unity license files, passwords, signing keys or keystores. Record commercial-use rights for every third-party asset.
