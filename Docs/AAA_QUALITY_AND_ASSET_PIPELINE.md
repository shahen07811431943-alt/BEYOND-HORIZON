# Quality, Asset and Production Pipeline

## Visual direction
Grounded cinematic survival-adventure: believable scale, readable silhouettes, coherent art direction, physically based materials, authored lighting, environmental storytelling and restrained post-processing. The world should be recognizable rather than a generic asset-store collage.

## Rendering strategy
- Android and broad device reach: Unity 6 URP, scalable render scale, baked lighting for static environment, selective real-time shadows, LOD groups, texture streaming and GPU/CPU profiling.
- High-end PC target (future): consider a separately validated HDRP presentation branch only if PC/console becomes a committed target. URP and HDRP cannot be active together in one project.
- Use authored quality tiers and measure frame time on physical devices. Avoid expensive effects by default on unknown phones.
- Official references: [URP asset settings](https://docs.unity.cn/6000.0/Documentation/Manual/urp/universalrp-asset.html), [render-pipeline choice](https://docs.unity.com/en-us/engine/6000.5/manual/render-pipelines/choose-a-render-pipeline/pipeline), [Unity 6 resources](https://unity.com/campaign/unity-6-resources).

## High-quality 3D asset requirements
For each hero asset (player, key NPC, signature vehicle, weapon, landmark), require authored high/medium/low LODs, correct scale/pivots, PBR base-color/normal/metallic/roughness/occlusion textures, clean topology, UVs, collision meshes and mobile texture budgets. Characters also require a retargetable rig, animation set and foot IK where applicable.

For environments, use one coherent biome kit: terrain materials, rocks, ground cover, trees, roads, buildings, decals, props, ambient audio and lighting reference. Do not mix unrelated art packs.

## AI and simulation policy
- Deterministic game-state systems handle combat, navigation, mission conditions and saving. They must never depend on a network LLM.
- Optional local ONNX inference can be explored for non-critical NPC behavior only after measuring model latency, memory and battery on target Android devices.
- Use NavMesh and authored behavior/state machines as the reliable baseline. A large generative model running on every NPC is not a sensible mobile architecture.
- All generated or purchased content must have documented commercial-use rights and pass technical and cultural review.

## New runtime foundations
- WorldStreamingDirector: seeded mesh terrain tiles, bounded active radius and one-tile-per-frame generation. Configure target, material and vegetation prefabs.
- AdaptivePerformanceDirector: measured frame sampling, hysteresis and three scalable quality tiers.
- SurfaceFootstepController: animation-event footsteps selected by PhysicMaterial and world-noise events for enemy hearing.
- MissionDirector: data-driven objectives and progress events through MissionDefinition assets.

## Production gate
No claim of AAA quality, finished open world or Android readiness is valid until the project imports in the pinned Unity version, compiles, contains a playable scene with configured references, has licensed assets, passes automated tests and is profiled on target devices.
