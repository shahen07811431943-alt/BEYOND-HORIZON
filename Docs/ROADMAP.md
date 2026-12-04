# Production Roadmap

## Phase 0 — Project foundation (current)
- Unity 6 URP project skeleton.
- Core gameplay scripts and runtime greybox.
- Android build configuration helper.
- CI validation and Android build workflow.
**Exit:** Unity imports cleanly; no compile errors; generated scene plays on desktop and Android test device.

## Phase 1 — Core playable vertical slice
- Fix and verify Input System / UI EventSystem configuration.
- Complete mobile movement, camera, aim, fire, reload and interaction.
- Add vehicle enter/exit and touch driving controls.
- Add enemy state machine, damage feedback and basic navigation.
- Replace PlayerPrefs prototype with versioned save data.
**Exit:** 10–15 minute repeatable gameplay loop with save/load on Android.

## Phase 2 — World foundation
- Terrain and biome pipeline; modular environment kits.
- World chunk streaming and addressable asset groups.
- Navigation, points of interest, spawn and resource systems.
- LODs, occlusion, pooling, baked lighting and mobile shader variants.
**Exit:** One contiguous-feeling region with measured memory and frame budgets.

## Phase 3 — Content and progression
- Inventory, equipment, loot, crafting, quests and mission tracking.
- Wildlife, NPC schedules, enemy archetypes and faction behavior.
- Multiple vehicles, fuel, damage and repair.
- Weather, audio, environmental effects and day/night polish.
**Exit:** Complete vertical slice with a beginning, objectives and progression.

## Phase 4 — Visual and audio production
- Character rigs, animation controller, facial/locomotion polish.
- Licensed environment, vehicle, weapon and sound assets.
- Lighting, VFX, material authoring and cinematic presentation.
- Accessibility, localization and UI polish.
**Exit:** Art direction consistency and performance sign-off.

## Phase 5 — Android optimization and release
- Device matrix testing across low/mid/high tiers.
- CPU/GPU/RAM/thermal/battery profiling.
- Crash recovery, lifecycle, offline behavior and save integrity.
- Store assets, privacy disclosures, signing and release pipeline.
**Exit:** Reproducible signed release build and documented QA report.
