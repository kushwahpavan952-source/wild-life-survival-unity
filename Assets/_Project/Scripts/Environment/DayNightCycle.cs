using UnityEngine;

namespace WildLife.Environment
{
    /// <summary>
    /// Real-time configurable 24-hour Day/Night cycle controlling sun rotation, directional light,
    /// ambient sky color, and distance fog.
    /// </summary>
    public class DayNightCycle : MonoBehaviour
    {
        [Tooltip("Real-time seconds for one complete 24-hour in-game day.")]
        public float DayDurationSeconds = 360f;

        public int CurrentDay { get; private set; } = 1;
        public float TimeOfDay { get; private set; } = 7f / 24f; // Starts at 07:00 Morning

        private Light _sunLight;

        public void InitializeLighting()
        {
            GameObject sunObj = new GameObject("SunDirectionalLight");
            sunObj.transform.SetParent(transform);
            _sunLight = sunObj.AddComponent<Light>();
            _sunLight.type = LightType.Directional;
            _sunLight.shadows = LightShadows.Soft;
            _sunLight.shadowStrength = 0.8f;
            RenderSettings.sun = _sunLight;
        }

        public void SetTime(int day, float normalizedTime)
        {
            CurrentDay = Mathf.Max(1, day);
            TimeOfDay = Mathf.Repeat(normalizedTime, 1f);
        }

        private void Update()
        {
            if (_sunLight == null) return;

            TimeOfDay += Time.deltaTime / Mathf.Max(30f, DayDurationSeconds);
            if (TimeOfDay >= 1f)
            {
                TimeOfDay -= 1f;
                CurrentDay++;
            }

            float sunAngle = (TimeOfDay - 0.25f) * 360f;
            _sunLight.transform.rotation = Quaternion.Euler(sunAngle, 150f, 0f);

            float sunHeight = Mathf.Sin((TimeOfDay - 0.25f) * Mathf.PI * 2f);
            float dayFactor = Mathf.Clamp01((sunHeight + 0.12f) / 0.45f);
            float sunsetFactor = Mathf.Clamp01(1f - Mathf.Abs(sunHeight - 0.04f) * 5.5f);

            _sunLight.intensity = Mathf.Lerp(0.12f, 1.35f, dayFactor);
            _sunLight.color = Color.Lerp(
                new Color(0.55f, 0.65f, 0.92f),
                Color.Lerp(new Color(1f, 0.96f, 0.88f), new Color(1f, 0.56f, 0.28f), sunsetFactor),
                dayFactor);

            Color nightSky = new Color(0.04f, 0.07f, 0.14f);
            Color daySky = new Color(0.48f, 0.74f, 0.94f);
            Color currentSky = Color.Lerp(nightSky, daySky, dayFactor);
            if (sunsetFactor > 0.05f) currentSky = Color.Lerp(currentSky, new Color(0.92f, 0.48f, 0.24f), sunsetFactor * 0.5f);

            RenderSettings.fogColor = currentSky;
            RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.12f, 0.16f, 0.26f), new Color(0.62f, 0.76f, 0.88f), dayFactor);
            if (Camera.main != null)
            {
                Camera.main.clearFlags = CameraClearFlags.SolidColor;
                Camera.main.backgroundColor = currentSky;
            }
        }

        public string GetFormattedClock()
        {
            int hours = Mathf.FloorToInt(TimeOfDay * 24f);
            int mins = Mathf.FloorToInt((TimeOfDay * 24f - hours) * 60f);
            return $"Day {CurrentDay}  {hours:00}:{mins:00}";
        }
    }
}
