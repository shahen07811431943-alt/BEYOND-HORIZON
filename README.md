# BEYOND HORIZON

**Open-world 3D action-adventure / survival game — Unity 6 target**

> **Current status: gameplay-systems foundation, not a finished game or APK.** The repository currently contains design documents and a growing set of Unity C# systems. A complete Unity project import, editor compilation, scene integration, visual asset production and Android device validation are still required.

## Game direction
A grounded open-world survival adventure with believable driving, combat, weather, day/night, enemy perception, resource management and persistent world progress. The target is a polished Android experience with scalable quality settings.

## Systems added in the realism foundation
- Vehicle dynamics built on Unity WheelColliders: suspension/contact, torque and gear ratios, front/rear torque distribution, braking, handbrake, downforce and anti-roll.
- Weather and time: continuous day/night, sun intensity, ambient color, fog, rain particles and weather audio.
- Survival vitals: health, hunger, thirst, stamina and body temperature.
- Enemy perception: field of view, occlusion raycasts, hearing stimuli, last-known-position search, NavMesh patrol and attack cooldown.
- Projectile simulation: gravity, drag, collision, effective range and distance/velocity damage falloff.
- Versioned JSON save/load for player transform, survival state, world time and seed.

See [REALISM_ARCHITECTURE](Docs/REALISM_ARCHITECTURE.md) for scene wiring and [PRODUCTION_ROADMAP](Docs/PRODUCTION_ROADMAP.md) for release milestones.

## Unity integration requirements
The scripts must be placed on correctly configured GameObjects. Vehicle prefabs need a Rigidbody and four WheelColliders; enemy prefabs need a baked NavMesh and NavMeshAgent; projectile prefabs need Rigidbody and Collider. Assign all serialized references in the Inspector. These scripts do not create art, scenes, animations, missions or prefabs automatically.

## Repository status and next steps
The present repository is **not yet a complete importable Unity project**. The full project structure (Assets, Packages/manifest.json, ProjectSettings, scenes, prefabs, materials, models, audio and UI assets) must be integrated before Unity can build it. The starter archive is maintained separately until it is added to the repository.

1. Integrate the complete Unity 6 project and resolve package dependencies.
2. Compile in Unity Editor and fix every compiler/runtime error.
3. Build one polished playable biome and wire all gameplay systems into scenes and prefabs.
4. Add original or properly licensed PBR environments, characters, vehicles, animations, audio and mission content.
5. Run automated and manual QA, profile Android performance/thermals, and produce a signed release only after tests pass.

## Android release target
Android ARM64 / IL2CPP is the target. Actual minimum/target API levels, URP settings and graphics tiers must be verified against the installed Unity 6 toolchain and the intended device range before release.

## Security and licensing
Never commit Unity license files, passwords, signing keys or keystores. Verify licenses for every third-party asset and package before distribution.
