using UnityEngine;
using UnityEngine.UI;
using WildLife.Core;
using WildLife.Environment;
using WildLife.Player;

namespace WildLife.UI
{
    /// <summary>
    /// Builds the native Unity uGUI HUD: Health/Hunger/Thirst/Stamina bars, Day/Night clock,
    /// Virtual Joystick, Touch Look Pad, Jump/Sprint/Camera/Save/Load/Quality buttons.
    /// </summary>
    public class SurvivalHUDController : MonoBehaviour
    {
        private PlayerController _player;
        private PlayerCameraRig _camRig;
        private SurvivalStats _stats;
        private DayNightCycle _dayNight;
        private OfflineSaveSystem _save;
        private AndroidGraphicsOptimizer _optimizer;
        private MobileVirtualJoystick _joystick;

        private Image _hpBar, _hungerBar, _thirstBar, _staminaBar;
        private Text _clockText, _statusToast, _qualityBtnText;
        private bool _sprintToggle;

        public void BuildHUD(PlayerController player, PlayerCameraRig camRig, SurvivalStats stats,
                             DayNightCycle dayNight, OfflineSaveSystem save, AndroidGraphicsOptimizer optimizer)
        {
            _player = player;
            _camRig = camRig;
            _stats = stats;
            _dayNight = dayNight;
            _save = save;
            _optimizer = optimizer;

            var canvasObj = new GameObject("HUDCanvas");
            canvasObj.transform.SetParent(transform);
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            canvasObj.AddComponent<GraphicRaycaster>();

            // Right-half invisible touch drag pad for camera rotation
            var lookPadObj = CreatePanel("TouchLookPad", canvasObj.transform, new Vector2(0.5f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0));
            var lookPad = lookPadObj.AddComponent<TouchCameraLookPad>();
            lookPad.CameraRig = _camRig;

            // Top-Left Survival Bars Panel
            var statsPanel = CreatePanel("StatsPanel", canvasObj.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(145f, -85f), new Vector2(250f, 140f), new Color(0.05f, 0.08f, 0.12f, 0.72f));
            _hpBar      = CreateStatBar(statsPanel.transform, "Health",  new Vector2(0f, 45f),  new Color(0.88f, 0.22f, 0.28f));
            _hungerBar  = CreateStatBar(statsPanel.transform, "Hunger",  new Vector2(0f, 15f),  new Color(0.95f, 0.62f, 0.12f));
            _thirstBar  = CreateStatBar(statsPanel.transform, "Thirst",  new Vector2(0f, -15f), new Color(0.22f, 0.72f, 0.96f));
            _staminaBar = CreateStatBar(statsPanel.transform, "Stamina", new Vector2(0f, -45f), new Color(0.20f, 0.82f, 0.48f));

            // Top-Center Day/Night Clock
            var clockPanel = CreatePanel("ClockPanel", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -34f), new Vector2(240f, 44f), new Color(0.05f, 0.08f, 0.12f, 0.72f));
            _clockText = CreateLabel(clockPanel.transform, "Day 1  07:00", 18, TextAnchor.MiddleCenter);

            // Top-Right Action Buttons (Camera, Save, Load, Graphics Quality)
            CreateButton(canvasObj.transform, "Cam (1P/3P)", new Vector2(1f, 1f), new Vector2(-80f, -34f), new Vector2(128f, 40f), () => _camRig.TogglePerspective());
            CreateButton(canvasObj.transform, "Save",        new Vector2(1f, 1f), new Vector2(-215f, -34f), new Vector2(88f, 40f), () => ShowToast(_save.SaveGame()));
            CreateButton(canvasObj.transform, "Load",        new Vector2(1f, 1f), new Vector2(-310f, -34f), new Vector2(88f, 40f), () => ShowToast(_save.LoadGame()));
            var qBtn = CreateButton(canvasObj.transform, _optimizer.GetPresetLabel(), new Vector2(1f, 1f), new Vector2(-80f, -82f), new Vector2(128f, 36f), () =>
            {
                _optimizer.ApplyPreset((_optimizer.CurrentPreset + 1) % 3);
                _qualityBtnText.text = _optimizer.GetPresetLabel();
                ShowToast("Graphics: " + _optimizer.GetPresetLabel());
            });
            _qualityBtnText = qBtn.GetComponentInChildren<Text>();

            // Status Toast Banner
            var toastPanel = CreatePanel("Toast", canvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -82f), new Vector2(360f, 34f), new Color(0f, 0f, 0f, 0.5f));
            _statusToast = CreateLabel(toastPanel.transform, "Phase 1 Vertical Slice (Placeholder Assets)", 14, TextAnchor.MiddleCenter);

            // Bottom-Left Mobile Virtual Joystick
            var joyBg = CreatePanel("JoystickBG", canvasObj.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(120f, 120f), new Vector2(160f, 160f), new Color(1f, 1f, 1f, 0.16f));
            var joyKnob = CreatePanel("JoystickKnob", joyBg.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(68f, 68f), new Color(0.96f, 0.62f, 0.10f, 0.8f));
            _joystick = joyBg.AddComponent<MobileVirtualJoystick>();
            _joystick.Background = joyBg.GetComponent<RectTransform>();
            _joystick.Handle = joyKnob.GetComponent<RectTransform>();

            // Bottom-Right Mobile Jump & Sprint Buttons
            CreateButton(canvasObj.transform, "JUMP", new Vector2(1f, 0f), new Vector2(-95f, 95f), new Vector2(104f, 104f), () => _player.RequestJump());
            CreateButton(canvasObj.transform, "RUN",  new Vector2(1f, 0f), new Vector2(-215f, 95f), new Vector2(92f, 92f), () =>
            {
                _sprintToggle = !_sprintToggle;
                _player.SetMobileSprint(_sprintToggle);
                ShowToast(_sprintToggle ? "Sprint: ON" : "Sprint: OFF");
            });
        }

        private void Update()
        {
            if (_joystick != null && _player != null) _player.SetMobileMove(_joystick.Value);
            if (_stats != null)
            {
                _hpBar.fillAmount = _stats.Health / 100f;
                _hungerBar.fillAmount = _stats.Hunger / 100f;
                _thirstBar.fillAmount = _stats.Thirst / 100f;
                _staminaBar.fillAmount = _stats.Stamina / 100f;
            }
            if (_dayNight != null && _clockText != null) _clockText.text = _dayNight.GetFormattedClock();
        }

        private void ShowToast(string msg)
        {
            if (_statusToast != null) _statusToast.text = msg;
        }

        private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return go;
        }

        private Image CreateStatBar(Transform parent, string label, Vector2 pos, Color fillColor)
        {
            var row = CreatePanel(label + "Row", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(220f, 20f), new Color(1, 1, 1, 0.14f));
            var fillObj = new GameObject(label + "Fill");
            fillObj.transform.SetParent(row.transform, false);
            var img = fillObj.AddComponent<Image>();
            img.color = fillColor;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            var rt = fillObj.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

            var txt = CreateLabel(row.transform, label, 12, TextAnchor.MiddleLeft);
            txt.rectTransform.offsetMin = new Vector2(8f, 0f);
            return img;
        }

        private Text CreateLabel(Transform parent, string text, int fontSize, TextAnchor align)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = Color.white;
            var rt = t.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            return t;
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            var go = CreatePanel("Btn_" + label, parent, anchor, anchor, pos, size, new Color(0.12f, 0.18f, 0.26f, 0.85f));
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(onClick);
            CreateLabel(go.transform, label, 15, TextAnchor.MiddleCenter);
            return btn;
        }
    }
}
