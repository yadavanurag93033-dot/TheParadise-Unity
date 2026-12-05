# THE PARADISE — Game Design Document (v0.1)

## 1. High Concept
**THE PARADISE** is an original 3D open-world action-adventure game set in **Aurelia Bay**, a sun-soaked tropical coastal metropolis ruled from the shadows by a corrupt syndicate. Framed as a getaway driver, the player starts from nothing and rises through high-speed heists, street networks, and citywide missions to expose the syndicate and reclaim the bay.

## 2. World Architecture: Aurelia Bay
- **Neon Beachfront (South):** Palm-lined boardwalk, vibrant coastal strip, oceanfront skyline, and beachfront nightspots.
- **Aurelia Downtown (Center):** Dense commercial district with high-rise towers, wide avenues, and major intersections.
- **Bayview Central Park (Core):** Open green oasis in the heart of the city for chases, meetups, and shortcuts.
- **Palm Hills (North):** Elevated residential district with villas and winding neighborhood streets.
- **Aurelia Harbor & Docks (East):** Industrial warehouses, shipping zones, and smuggling routes.

## 3. Target Platform & Technical Pillars
- **Engine:** Unity 6 LTS (`6000.0.x`), Universal Render Pipeline (URP), C#.
- **Target Device:** Android Smartphones (ARM64, Landscape orientation, Touchscreen controls).
- **Performance Philosophy:** 60 FPS target with GPU Instancing, modular LOD-ready blocks, and Low/Medium/High graphics presets.

## 4. Milestone Roadmap
- **v0.1 (Current):** Playable 3D Aurelia Bay city prototype, road grid, districts, coastal environment, and one-click Editor scene builder.
- **v0.2:** Third-person player controller, mobile touch joystick, camera swipe/collision, sprint/jump.
- **v0.3:** Cars & motorcycles, physics/suspension, vehicle entry/exit, mobile driving HUD.
- **v0.4:** Expanded city detail, shops, interiors, and modular prop packs.
- **v0.5:** Pedestrian AI, traffic AI, and optimized AI tick scheduler.
- **v0.6:** Story & side missions, checkpoints, economy, minimap, wanted/police system, save/load.
- **v0.7:** Cutscenes, Cinemachine transitions, subtitles, audio & music.
- **v0.8:** Graphics presets (Low/Med/High), day/night cycle, weather, LODs & occlusion culling.
- **v0.9:** Full QA pass, profiling, and bug fixes.
- **v1.0:** Release Android ARM64 APK via free cloud CI/CD (GitHub Actions + GameCI).
