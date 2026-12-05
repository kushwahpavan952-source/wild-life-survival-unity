# WILD LIFE SURVIVAL — Unity 2022.3 LTS (URP) Phase 1 Vertical Slice

## Included Phase 1 Systems
- **Engine:** Unity `2022.3.42f1` + Universal Render Pipeline (`com.unity.render-pipelines.universal` 14.0.11).
- **Terrain & Forest:** Real `UnityEngine.Terrain` (`ProceduralTerrainBuilder.cs`) with multi-octave heightmap, river basin, northern mountains, and placeholder trees/rocks/water.
- **Playable Character & Camera:** `CharacterController` movement (walk, sprint, jump, gravity), `PlaceholderHumanoidRig.cs` (idle/walk/run/jump procedural animations), and `PlayerCameraRig.cs` (smooth over-the-shoulder 3rd-person default + 1st-person toggle).
- **Mobile Controls & HUD:** Native Unity uGUI `MobileVirtualJoystick.cs`, `TouchCameraLookPad.cs`, Jump/Run/Camera/Quality/Save/Load buttons, and Health/Hunger/Thirst/Stamina bars.
- **Day/Night Cycle:** `DayNightCycle.cs` 24-hour sun rotation, directional shadows, sky and fog transitions.
- **Offline Save/Load:** `OfflineSaveSystem.cs` saving JSON state to `Application.persistentDataPath`.
- **Android Optimization:** `AndroidGraphicsOptimizer.cs` (Low 30 FPS / Med 45 FPS / High 60 FPS presets) + IL2CPP ARM64 build configuration (`WildLifeBuildSetup.cs`).

## Important Status Notice
- **APK Status:** NOT YET BUILT. This archive contains the verified Unity 3D project source and GitHub Actions cloud build pipeline. Follow `CLOUD_BUILD_GUIDE.md` to compile and verify the actual `.apk` in the cloud.
