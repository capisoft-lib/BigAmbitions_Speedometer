using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class AnalogTachometerHud
    {
        private const string RootName = "Speedometer_AnalogTachHud_v3";
        private const int DialSize = 240;

        private static GameObject _root;
        private static RectTransform _panelRect;
        private static Image _dialImage;
        private static RectTransform _needleRect;
        private static TextMeshProUGUI _gearLabel;
        private static TextMeshProUGUI _unitLabel;
        private static float _lastScale = float.NaN;
        private static int _lastScreenWidth;
        private static float _lastMaxRpm = float.NaN;
        private static bool _lastVisible;

        internal static void EnsureCreated()
        {
            if (_root != null)
                return;

            _root = new GameObject(RootName);
            Object.DontDestroyOnLoad(_root);

            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 8499;

            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            var canvasGroup = _root.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            _panelRect = CreateRect(_root.transform, "Panel");
            _panelRect.anchorMin = _panelRect.anchorMax = new Vector2(0.5f, 0f);
            _panelRect.pivot = new Vector2(0.5f, 0f);
            _panelRect.sizeDelta = new Vector2(DialSize, DialSize);

            _dialImage = CreateImage(_panelRect, "Dial", DialTextureFactory.CreateRpmDial(VehiclePowertrainState.MaxRpm));
            Stretch(_dialImage.rectTransform, 0f, 0f);
            _lastMaxRpm = VehiclePowertrainState.MaxRpm;

            RpmDialScaleLabels.Ensure(_panelRect, DialSize);

            var recess = CreateImage(_panelRect, "DigitalRecess", DialTextureFactory.CreateDigitalRecessSprite());
            var recessRect = recess.rectTransform;
            recessRect.anchorMin = recessRect.anchorMax = new Vector2(0.5f, 0.5f);
            recessRect.pivot = new Vector2(0.5f, 0.5f);
            recessRect.anchoredPosition = new Vector2(0f, -52f);
            recessRect.sizeDelta = new Vector2(78f, 40f);

            var gearGo = CreateRect(_panelRect, "Gear");
            gearGo.anchorMin = gearGo.anchorMax = new Vector2(0.5f, 0.5f);
            gearGo.pivot = new Vector2(0.5f, 0.5f);
            gearGo.anchoredPosition = new Vector2(0f, -46f);
            gearGo.sizeDelta = new Vector2(72f, 22f);
            _gearLabel = gearGo.gameObject.AddComponent<TextMeshProUGUI>();
            _gearLabel.fontSize = 22f;
            _gearLabel.fontStyle = FontStyles.Bold;
            _gearLabel.alignment = TextAlignmentOptions.Center;
            _gearLabel.characterSpacing = 2f;
            _gearLabel.color = Color.white;
            _gearLabel.raycastTarget = false;

            var unitGo = CreateRect(_panelRect, "Unit");
            unitGo.anchorMin = unitGo.anchorMax = new Vector2(0.5f, 0.5f);
            unitGo.pivot = new Vector2(0.5f, 0.5f);
            unitGo.anchoredPosition = new Vector2(0f, -60f);
            unitGo.sizeDelta = new Vector2(64f, 12f);
            _unitLabel = unitGo.gameObject.AddComponent<TextMeshProUGUI>();
            _unitLabel.fontSize = 9f;
            _unitLabel.alignment = TextAlignmentOptions.Center;
            _unitLabel.color = new Color(0.82f, 0.85f, 0.90f, 0.95f);
            _unitLabel.raycastTarget = false;

            var needlePivot = CreateRect(_panelRect, "NeedlePivot");
            Stretch(needlePivot, 0f, 0f);
            _needleRect = CreateRect(needlePivot, "Needle");
            _needleRect.anchorMin = _needleRect.anchorMax = new Vector2(0.5f, 0.5f);
            _needleRect.pivot = new Vector2(0.5f, 0.1f);
            _needleRect.sizeDelta = new Vector2(12f, 86f);
            _needleRect.anchoredPosition = Vector2.zero;

            var needleImage = _needleRect.gameObject.AddComponent<Image>();
            needleImage.sprite = DialTextureFactory.CreateNeedleSprite();
            needleImage.color = Color.white;
            needleImage.raycastTarget = false;

            var hub = CreateImage(_panelRect, "Hub", DialTextureFactory.CreateHubSprite());
            var hubRect = hub.rectTransform;
            hubRect.anchorMin = hubRect.anchorMax = new Vector2(0.5f, 0.5f);
            hubRect.sizeDelta = new Vector2(20f, 20f);
            hubRect.anchoredPosition = Vector2.zero;
            hub.color = Color.white;

            ApplyLayout();
            _root.SetActive(false);
            _lastVisible = false;
            ModLog.Info("Analog tachometer HUD created.");
        }

        internal static void UpdateDisplay()
        {
            if (_root == null)
                return;

            ApplyLayout();
            RefreshDialIfNeeded();

            var visible = SpeedometerState.IsVisible
                && SpeedometerConfig.IsAnalog
                && SpeedometerConfig.ShowTachometer
                && VehiclePowertrainState.IsAvailable;
            if (visible != _lastVisible)
            {
                _lastVisible = visible;
                _root.SetActive(visible);
            }

            if (!visible)
                return;

            var max = Mathf.Max(1000f, VehiclePowertrainState.MaxRpm);
            var angle = DialAngles.SpeedToUnityNeedleZ(VehiclePowertrainState.DisplayRpm, max);
            _needleRect.localRotation = Quaternion.Euler(0f, 0f, angle);

            var gearText = VehiclePowertrainState.GearLabel;
            if (_gearLabel.text != gearText)
                _gearLabel.text = gearText;

            var unit = SpeedometerConfig.TachometerUnitLabel;
            if (_unitLabel.text != unit)
                _unitLabel.text = unit;
        }

        internal static void Destroy()
        {
            if (_root == null)
                return;

            RpmDialScaleLabels.Destroy();
            Object.Destroy(_root);
            _root = null;
            _panelRect = null;
            _dialImage = null;
            _needleRect = null;
            _gearLabel = null;
            _unitLabel = null;
            _lastScale = float.NaN;
            _lastScreenWidth = 0;
            _lastMaxRpm = float.NaN;
            _lastVisible = false;
        }

        private static void RefreshDialIfNeeded()
        {
            if (_dialImage == null)
                return;

            var max = VehiclePowertrainState.MaxRpm;
            if (Mathf.Approximately(max, _lastMaxRpm))
                return;

            _lastMaxRpm = max;
            _dialImage.sprite = DialTextureFactory.CreateRpmDial(max);
            RpmDialScaleLabels.RebuildIfNeeded(DialSize);
        }

        private static void ApplyLayout()
        {
            if (_panelRect == null)
                return;

            var scale = SpeedometerConfig.HudScale;
            var screenWidth = Screen.width;

            if (Mathf.Approximately(scale, _lastScale) && screenWidth == _lastScreenWidth)
                return;

            _lastScale = scale;
            _lastScreenWidth = screenWidth;

            _panelRect.localScale = Vector3.one * scale;
            _panelRect.anchoredPosition = SpeedometerHudLayout.LeftDialPosition;
            _panelRect.sizeDelta = new Vector2(DialSize, DialSize);
            RpmDialScaleLabels.RebuildIfNeeded(DialSize);
        }

        private static RectTransform CreateRect(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.AddComponent<RectTransform>();
        }

        private static Image CreateImage(RectTransform parent, string name, Sprite sprite)
        {
            var rect = CreateRect(parent, name);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private static void Stretch(RectTransform rect, float padX, float padY)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padX, padY);
            rect.offsetMax = new Vector2(-padX, -padY);
        }
    }
}
