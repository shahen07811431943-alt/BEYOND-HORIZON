# BEYOND HORIZON — Realism Architecture

This commit adds systemic simulation foundations. Realism must come from consistent simulation rules, not visual effects alone.

## Runtime systems
- Vehicle physics: WheelCollider suspension and tire contact, torque and gear ratios, front/rear torque split, braking, handbrake, downforce and anti-roll forces. Configure four WheelColliders and four wheel mesh transforms.
- Weather/time: continuous day/night lighting, ambient color, fog, rain particles and weather audio. Assign scene references and tune the gradient and curve.
- Survival: health, hunger, thirst, stamina and body temperature. Connect the Changed event to the HUD.
- Enemy perception: field of view, raycast occlusion, hearing stimulus, last-known-position search, NavMesh patrol and attack cooldown. Bake navigation and assign patrol points.
- Ballistics: gravity, continuous collision, drag, range falloff and impact-based damage. Projectile prefab needs Rigidbody and Collider.
- Persistence: versioned JSON save data in Application.persistentDataPath.

## Scene integration
1. Add WeatherAndTimeSystem to a scene manager and assign sun/rain/audio.
2. Configure vehicle Rigidbody and four WheelColliders, tune suspension and friction, then assign meshes.
3. Add SurvivalVitals to the player and connect HUD to Changed.
4. Add NavMeshAgent and EnemyPerceptionAI to enemy prefabs, bake NavMesh and configure obstruction layers.
5. Add ProjectileBallistics to projectile prefabs and call Launch(direction).
6. Add WorldSaveService and assign player, vitals and weather.

## Production gap
These systems are not a finished commercial game. A global-quality release still needs authored terrain and biomes, original or licensed PBR assets, animation/IK, sound design, missions, streaming/LOD, accessibility, localization, QA, profiling and Android device testing. No APK or finished assets are claimed unless they exist and pass a build.
