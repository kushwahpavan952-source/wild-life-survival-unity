# Placeholder Assets Disclosure (Phase 1)

Because this project was authored in an offline cloud sandbox without Unity Editor or Blender binary asset downloads, the following visuals are **explicit procedural Unity placeholders** (NOT final AAA art assets):

1. **Character (`PlaceholderHumanoidRig.cs`):** Built from Unity primitive capsules/spheres with procedural joint rotation (Idle, Walk, Run, Jump).
   - *Replacement Plan:* Import a rigged Humanoid `.fbx` (e.g., from Mixamo or Unity Asset Store), assign an `AnimatorController` with a 2D locomotion Blend Tree, and replace `PlaceholderHumanoidRig` calls in `PlayerController.cs`.
2. **Forest Trees & Rocks (`ProceduralTerrainBuilder.cs`):** Primitive cylinder trunks + sphere crowns and scaled rock spheres.
   - *Replacement Plan:* Replace with LOD0–LOD2 URP forest prefabs (e.g., Unity Standard/URP Nature Starter Kit or Conifer BotD mobile pack) painted via Unity Terrain Tree Painter with GPU Instancing.
3. **Terrain Texture & Water Plane:** Procedural 64x64 Perlin grass texture and flat URP-compatible blue plane.
   - *Replacement Plan:* Assign 4 PBR `TerrainLayer` assets (Grass, Dirt, Rock, Snow) and a mobile URP depth-fade water shader.
