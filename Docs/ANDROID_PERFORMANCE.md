# Android Visual Quality and Performance Profile

The project is configured as a scalable Android-first game. Maximum quality is hardware-dependent; forcing desktop-level settings on every phone causes overheating, frame drops and crashes.

## Intended device tiers
- **Performance:** 30 FPS target, reduced shadow distance, fewer effects and shorter view distance.
- **Balanced:** 40–45 FPS target, medium shadows and effects.
- **Quality:** 60 FPS target on capable devices, higher render scale, longer view distance and improved shadows.

## Production settings still required
1. Create and assign a URP Pipeline Asset and renderer in Unity 6.
2. Configure Android quality tiers, texture compression (ASTC where supported), shadow cascades and render scale.
3. Add LOD Groups to imported meshes and occlusion culling to dense settlements.
4. Replace runtime primitive materials with authored PBR materials and texture sets.
5. Profile CPU, GPU, memory, thermals and battery on physical low-, mid- and high-tier phones.

The procedural environment is a playable placeholder world. It is not a photorealistic asset pack. High-end visual quality requires original/licensed models, textures, animations, VFX, audio and lighting work.
