# Scene & Prefab Setup Notes

- `Assets/_Project/Scenes/Phase1_Wilderness.unity` is pre-configured with a single `WildLifeBootstrap` object so it compiles and runs immediately in headless Cloud CI (`game-ci/unity-builder`) without manual Unity Editor scene wiring.
- When you later open the project in Unity Editor or add real FBX prefabs, save customized Player, Tree, Rock, and HUD prefabs in this folder and reference them from `WildLifeBootstrap.cs`.
