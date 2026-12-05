using UnityEngine;
using UnityEngine.EventSystems;
using WildLife.Environment;
using WildLife.Player;
using WildLife.UI;

namespace WildLife.Core
{
    /// <summary>
    /// Phase 1 Vertical Slice bootstrapper.
    /// Assembles the playable 3D Unity Terrain, forest placeholders, humanoid placeholder rig,
    /// 1st/3rd person camera rig, day/night cycle, survival stats, mobile touch HUD, and offline save system.
    /// </summary>
    public class WildLifeBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            var optimizer = gameObject.AddComponent<AndroidGraphicsOptimizer>();
            optimizer.ApplyPreset(1);

            EnsureEventSystem();

            // 1. Real Unity Terrain + Forest Environment (with clearly marked placeholder meshes)
            var envObj = new GameObject("WildernessEnvironment");
            var terrainBuilder = envObj.AddComponent<ProceduralTerrainBuilder>();
            Terrain terrain = terrainBuilder.BuildWorld();

            // 2. Day/Night Cycle & Directional Sun/Moon Lighting
            var timeObj = new GameObject("DayNightSystem");
            var dayNight = timeObj.AddComponent<DayNightCycle>();
            dayNight.InitializeLighting();

            // 3. Playable Humanoid Player (CharacterController + Placeholder Articulated Rig)
            var playerObj = new GameObject("Player");
            playerObj.tag = "Player";
            float spawnX = terrainBuilder.WorldSize * 0.5f;
            float spawnZ = terrainBuilder.WorldSize * 0.5f;
            float spawnY = terrain.SampleHeight(new Vector3(spawnX, 0f, spawnZ)) + 0.5f;
            playerObj.transform.position = new Vector3(spawnX, spawnY, spawnZ);

            var controller = playerObj.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.34f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            var rig = playerObj.AddComponent<PlaceholderHumanoidRig>();
            rig.BuildPlaceholderAvatar();

            var stats = playerObj.AddComponent<SurvivalStats>();
            var playerMovement = playerObj.AddComponent<PlayerController>();

            // 4. Camera Rig (Over-the-Shoulder 3rd Person default + 1st Person toggle)
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 320f;
            cam.fieldOfView = 65f;
            camObj.AddComponent<AudioListener>();

            var cameraRig = camObj.AddComponent<PlayerCameraRig>();
            cameraRig.Initialize(playerObj.transform, rig, terrain);

            playerMovement.Initialize(controller, cameraRig, rig, stats);

            // 5. Offline Save / Load System
            var saveSystem = gameObject.AddComponent<OfflineSaveSystem>();
            saveSystem.Initialize(playerObj.transform, stats, dayNight);

            // 6. Native Unity uGUI Mobile Controls & Survival HUD
            var hudObj = new GameObject("SurvivalHUD");
            var hud = hudObj.AddComponent<SurvivalHUDController>();
            hud.BuildHUD(playerMovement, cameraRig, stats, dayNight, saveSystem, optimizer);

            // Auto-load previous offline save if present
            if (saveSystem.HasSaveFile())
            {
                saveSystem.LoadGame();
            }
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }
    }
}
