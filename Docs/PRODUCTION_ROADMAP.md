# Production Roadmap

## Milestone 1 — Playable vertical slice
- Integrate Unity 6 source and confirm clean import/compile.
- Build one polished biome with a hub, roads, settlement and hostile zone.
- Wire movement, camera, vehicle, combat, pickups, survival HUD and save/load.
- Add tutorial and one complete mission loop.
- Produce a development Android APK and test low/mid/high tier devices.

## Milestone 2 — World simulation
- Stream deterministic world cells around the player and persist changed state.
- Add terrain blending, vegetation rules, wildlife schedules and ambient audio zones.
- Couple temperature, wetness, wind exposure and shelter to survival.
- Add vehicle damage, fuel, tire grip changes on wet/loose surfaces and repairs.

## Milestone 3 — Content and presentation
- Replace greybox assets with original or properly licensed PBR assets.
- Implement animation state machines, IK, facial/audio feedback and accessibility.
- Add mission chains, factions, dialogue, crafting, economy and world events.
- Optimize GPU/CPU/memory, LODs and thermal behavior for Android.

## Milestone 4 — Release quality
- Automated Unity batch build and static validation.
- Functional test matrix, save migration, long-session and device compatibility tests.
- Privacy policy, store assets, localization, crash reporting and release signing.
- Multiplayer only after authoritative server, replication, abuse prevention and reconnect design.

## Acceptance gates
A milestone is complete only when its scene is playable, tests pass, build artifact exists and target-device results are recorded. A source commit alone is not a release.
