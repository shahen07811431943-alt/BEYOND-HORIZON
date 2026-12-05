# BEYOND HORIZON — Realistic Visual Production Gate

This document defines what "realistic like the approved reference images" means for the shipped Android game. A concept render is not a game asset and a procedural greybox is not a finished environment.

## Visual target

Grounded cinematic realism, authored as one coherent world:
- Natural terrain silhouettes with broad mountain forms, erosion detail, believable slopes, valleys, riverbeds and shoreline transitions.
- Physically based ground surfaces: grass, soil, gravel, wet mud, rock, asphalt and weathered concrete. Use licensed or original albedo, normal, roughness/smoothness and ambient-occlusion maps.
- Dense but performance-aware vegetation with varied species, age, scale, wind response, collision and distance LODs. Avoid repeated primitive trees.
- Buildings and props with real proportions, modular interiors where gameplay requires them, bevels, decals, wear, dirt and coherent material response.
- Hero character and vehicle must be authored 3D assets with production topology, UVs, PBR maps, rigging/animations, collision and multiple LODs. Primitive placeholders are not acceptable for the visual milestone.
- Atmosphere: physically coherent sun direction, baked indirect light, contact shadows, volumetric-style fog where affordable, sky/ambient color transitions, cloud and rain layers, wet-surface response, and day/night adaptation.
- Audio must be spatially placed and reactive: wind through foliage, biome ambience, surface-specific footsteps, engine load, tire/ground contact, weather and indoor/outdoor attenuation.

## Android quality tiers

| Tier | Intended device class | Required behavior |
|---|---|---|
| Performance | entry-level / thermally constrained | lower render scale, short shadow distance, reduced foliage density, aggressive LOD and capped effects |
| Balanced | mid-range | stable resolution, selective realtime shadows, medium foliage and ambient effects |
| High | capable devices | higher texture/LOD budgets, improved shadows, denser foliage and richer post-processing |

All tiers must preserve gameplay correctness. The game must not require internet access and all shipped runtime assets must be packaged locally.

## Asset acceptance checklist

An asset is accepted only when:
1. It is a real mesh/texture/audio asset, not a screenshot or a marketing image.
2. Its exact source and redistribution/commercial license are recorded in `ART_ASSET_REGISTER.md`.
3. It has correct scale, pivots, UVs, collision and LODs appropriate to its role.
4. It uses URP-compatible materials and is tested on Android hardware.
5. It does not introduce an online dependency or runtime download.
6. It is visually consistent with the same biome and art direction.

## Milestones and honest release gates

- **M0 — Source integration:** complete Unity project, package manifest, project settings and scene generator are in the repository.
- **M1 — First playable slice:** one polished small biome, third-person player, one vehicle, one enemy encounter, one objective, touch UI and local save.
- **M2 — Realistic art pass:** replace all primitive hero/environment placeholders with licensed or original PBR assets; add animation, foliage, lighting, VFX and spatial audio.
- **M3 — Android optimization:** profile GPU, CPU, memory, battery and thermals on physical devices; tune quality tiers.
- **M4 — Release:** clean Unity import, zero compile errors, automated tests, offline permission audit, on-device gameplay QA and verified APK.

The repository's current gameplay code and visual pipeline documentation do not yet satisfy M1–M4. Do not call the project photorealistic or release-ready until the relevant gate is demonstrated by a Unity build and device capture.
