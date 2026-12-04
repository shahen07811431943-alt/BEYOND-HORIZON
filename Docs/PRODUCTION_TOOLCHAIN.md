# Production Toolchain — BEYOND HORIZON

This is the approved starting toolchain for the Unity 6 / URP Android game. Tools are production tools; they are not game assets. Only exported, licensed content belongs in the Unity project. Do not commit installers, caches, credentials, Unity licenses or signing keys.

## 1. Engine and runtime

| Tool | Role | Decision |
|---|---|---|
| Unity 6 + URP | Runtime, lighting, materials, animation, physics, Android builds | Primary engine. Keep one URP project for Android; tune quality tiers against real devices. |
| Unity Profiler / Frame Debugger / Memory Profiler | CPU, GPU, memory, draw-call and frame analysis | Required before raising visual settings. |
| Blender | Modeling, sculpting, retopology, UVs, rigging, animation, baking and GLB/FBX export | Primary 3D authoring tool. Use headless Blender for repeatable batch conversion where practical. |

Unity's Unity 6 mobile guidance describes URP and mobile-focused rendering/performance features: https://unity.com/resources/mobile-game-optimization-in-unity-6

## 2. Modeling, characters and animation

| Tool / source | Use | Rules |
|---|---|---|
| Blender — https://www.blender.org/ | Original hero character, weapons, vehicles, buildings, props, LODs, collision meshes, rigging and animation | Prefer original, optimized meshes; keep pivots and real-world scale consistent. |
| Mixamo — https://www.mixamo.com/ | Rapid humanoid auto-rigging and starter motion reference | Check current Adobe terms; use only where redistribution inside a game is permitted. Retarget and clean motions in Blender/Unity. |
| Cascadeur — https://cascadeur.com/ | Physics-assisted character animation and polish | Optional; use only content exported under the applicable plan/license. |
| Quaternius — https://quaternius.com/ | Starter low-poly / stylized prototypes and modular packs | Check the license on each pack; do not assume every download has identical terms. |
| Kenney — https://kenney.nl/assets | UI, prototype props and audio | Verify each pack page; many packs are CC0. Keep placeholder assets visibly marked until replaced. |

For the final art direction, avoid mixing unrelated packs. Build one consistent environment kit and author the player, signature vehicle and key NPCs as hero assets.

## 3. PBR materials, textures and lighting references

| Source / tool | Content | License / workflow |
|---|---|---|
| Poly Haven — https://polyhaven.com/ | Photogrammetry-style PBR textures, HDRIs and 3D models | Poly Haven states its assets are CC0, including commercial use and redistribution. Record the exact asset URL anyway. |
| ambientCG — https://ambientcg.com/ | PBR surfaces, decals, HDRIs and models | ambientCG states downloadable assets are CC0 1.0, including commercial use. Record asset ID and source. |
| Material Maker — https://www.materialmaker.org/ | Node-based procedural PBR materials | Exports material maps for Unity, Unreal and Godot. Use for custom terrain, asphalt, mud, worn metal and painted surfaces. |
| Krita — https://krita.org/ | Hand-painted masks, decals, UI textures and texture cleanup | Use original work or licensed source imagery. |
| GIMP — https://www.gimp.org/ | Image editing, channel packing and texture preparation | Keep albedo, normal, roughness/smoothness and AO channels correctly identified. |

Material references: https://polyhaven.com/license and https://docs.ambientcg.com/license

## 4. Sound design and music

| Source / tool | Use | License handling |
|---|---|---|
| Sonniss GameAudioGDC — https://sonniss.com/gameaudiogdc/ | High-quality footsteps, weapons, impacts, vehicles, ambiences and Foley | Sonniss states its bundles are royalty-free for commercial media projects with no attribution. Do not use them to train AI; do not redistribute the raw library as a sound pack. |
| Kenney Audio — https://kenney.nl/assets/category:Audio | UI feedback, impacts, loops and prototype effects | Verify the pack page; CC0 packs can be used commercially without attribution. |
| Freesound — https://freesound.org/ | Specific real-world recordings and Foley | Accept CC0 or CC-BY only after checking the individual file. Reject CC-BY-NC and unclear licenses for a commercial game. |
| Audacity — https://www.audacityteam.org/ | Record, trim, denoise, normalize and edit source recordings | Export optimized mono/stereo WAV/OGG assets. |
| Unity Audio Mixer | Runtime buses, snapshots, ducking, spatial audio and volume controls | Primary runtime audio system for the first playable slice. |
| FMOD / Wwise | Advanced interactive audio middleware | Optional later integration only if the project needs complex adaptive music/large-scale audio routing; check current indie/commercial terms first. |

Sonniss license and bundle information: https://sonniss.com/gameaudiogdc/

## 5. Runtime audio design being added

The game should use layered world ambience rather than one looping background track:
- biome beds: forest, open plains, settlement, shoreline and caves;
- weather: wind, rain, thunder and shelter attenuation;
- time: day insects/birds and night ambience;
- localized emitters: engines, wildlife, machinery, gunfire and footsteps;
- surface footsteps selected from the ground PhysicMaterial;
- AI hearing receives gameplay noise events, not the rendered audio waveform.

The new `WorldAudioDirector` provides cross-faded ambience layers. Actual clips must be imported from approved sources and assigned in the Unity Inspector; no placeholder clip is falsely presented as a finished sound library.

## 6. Asset intake and mobile budgets

Every imported asset must have a row in `Docs/ART_ASSET_REGISTER.md` with exact source URL, asset ID, license evidence, modifications, author credit if required, target resolution, LOD/collision status and approval.

Initial Android targets (validate on physical devices; these are budgets, not promises):
- environment textures: 1K–2K by importance; 4K only for exceptional hero assets;
- mobile normal maps and packed masks: use compressed GPU formats supported by the target devices;
- static environment: baked lighting/light probes where appropriate; selective real-time shadows;
- LODs on all repeated foliage, buildings and vehicles; GPU instancing for repeated props;
- avoid transparent overdraw, excessive real-time lights and high-cost post effects;
- audio: mono for non-spatial one-shots where appropriate, streamed/compressed music, sensible loop lengths and voice limits.

## 7. Acquisition order

1. Build a small, coherent test biome: terrain, one road material, grass/dirt/rock, 3–5 trees, rocks, one small building and a sky HDRI.
2. Add one player character with a complete locomotion set and one vehicle with working physics.
3. Add a compact sound set: 4 surface footsteps, wind/forest bed, rain, engine idle/drive, 3 impacts and UI feedback.
4. Integrate, profile and test on Android before expanding the asset count.
5. Replace prototype content with original or license-cleared hero assets; keep a license manifest in the repository.

## 8. Important current limitation

The repository currently contains gameplay source systems and documentation, not a complete art/audio library. A tool list does not mean the tools have been installed, assets downloaded, or the game has been compiled. The next gate is to import approved assets, wire the scene, run Unity compilation and produce a verified Android build.
