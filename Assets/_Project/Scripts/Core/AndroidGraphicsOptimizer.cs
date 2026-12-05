using UnityEngine;

namespace WildLife.Core
{
    /// <summary>
    /// Adjusts Unity Quality, shadow distance, render scale, and target FPS for low-end Android devices.
    /// </summary>
    public class AndroidGraphicsOptimizer : MonoBehaviour
    {
        public int CurrentPreset { get; private set; } = 1;

        public void ApplyPreset(int level)
        {
            CurrentPreset = Mathf.Clamp(level, 0, 2);
            QualitySettings.SetQualityLevel(CurrentPreset, true);

            switch (CurrentPreset)
            {
                case 0: // Low-end Android (3-4 GB RAM)
                    QualitySettings.shadowDistance = 30f;
                    QualitySettings.lodBias = 0.7f;
                    Application.targetFrameRate = 30;
                    break;
                case 1: // Balanced Android
                    QualitySettings.shadowDistance = 50f;
                    QualitySettings.lodBias = 1.0f;
                    Application.targetFrameRate = 45;
                    break;
                default: // High Android
                    QualitySettings.shadowDistance = 75f;
                    QualitySettings.lodBias = 1.3f;
                    Application.targetFrameRate = 60;
                    break;
            }
        }

        public string GetPresetLabel()
        {
            return CurrentPreset == 0 ? "Low (30 FPS)" : (CurrentPreset == 1 ? "Med (45 FPS)" : "High (60 FPS)");
        }
    }
}
