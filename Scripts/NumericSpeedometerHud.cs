using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class NumericSpeedometerHud
    {
        private const string RootName = "Speedometer_NumericHud_v1";
        private const float PanelWidth = 200f;
        private const float PanelHeight = 88f;

        private static readonly Color SpeedColor = new Color(0.22f, 0.95f, 0.42f, 1f);
        private static readonly Color SpeedWarnColor = new Color(1f, 0.35f, 0.28f, 1f);
        private static readonly Color UnitColor = new Color(0.55f, 0.9f, 0.62f, 0.85f);

        private static GameObject _root;
        private static RectTransform _panelRect;
        private static TextMeshProUGUI _speedLabel;
        private static TextMeshProUGUI _unitLabel;
        private static float _lastScale = float.NaN;
        private static float _lastOffsetX = float.NaN;
        private static float _lastOffsetY = float.NaN;
        private static int _lastScreenWidth;
        private static bool _lastVisible;

        internal static void EnsureCreated()
        {
            if (_root != null)
                return;

            _root = new GameObject(RootName);
            Object.DontDestroyOnLoad(_root);

            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 8501;

            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            var canvasGroup = _root.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            _panelRect = CreateRect(_root.transform, "Panel");
            _panelRect.anchorMin = _panelRect.anchorMax = new Vector2(1f, 0f);
            _panelRect.pivot = new Vector2(1f, 0f);
            _panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);

            var bezel = CreateImage(_panelRect, "Bezel", PanelTextureFactory.CreateBezelSprite());
            Stretch(bezel.rectTransform, 0f, 0f);

            var speedGo = CreateRect(_panelRect, "Speed");
            speedGo.anchorMin = new Vector2(0f, 0.35f);
            speedGo.anchorMax = new Vector2(1f, 1f);
            speedGo.offsetMin = new Vector2(12f, 0f);
            speedGo.offsetMax = new Vector2(-12f, -10f);
            _speedLabel = speedGo.gameObject.AddComponent<TextMeshProUGUI>();
            _speedLabel.fontSize = 52f;
            _speedLabel.fontStyle = FontStyles.Bold;
            _speedLabel.alignment = TextAlignmentOptions.Center;
            _speedLabel.characterSpacing = 4f;
            _speedLabel.color = SpeedColor;
            _speedLabel.raycastTarget = false;

            var unitGo = CreateRect(_panelRect, "Unit");
            unitGo.anchorMin = new Vector2(0f, 0f);
            unitGo.anchorMax = new Vector2(1f, 0.35f);
            unitGo.offsetMin = new Vector2(12f, 8f);
            unitGo.offsetMax = new Vector2(-12f, 0f);
            _unitLabel = unitGo.gameObject.AddComponent<TextMeshProUGUI>();
            _unitLabel.fontSize = 14f;
            _unitLabel.fontStyle = FontStyles.Bold;
            _unitLabel.alignment = TextAlignmentOptions.Center;
            _unitLabel.color = UnitColor;
            _unitLabel.raycastTarget = false;

            ApplyLayout();
            _root.SetActive(false);
            _lastVisible = false;
            ModLog.Info("Numeric speedometer HUD created.");
        }

        internal static void UpdateDisplay()
        {
            if (_root == null)
                return;

            ApplyLayout();

            var visible = SpeedometerState.IsVisible && SpeedometerConfig.IsNumeric;
            if (visible != _lastVisible)
            {
                _lastVisible = visible;
                _root.SetActive(visible);
            }

            if (!visible)
                return;

            var speed = SpeedometerState.GetRoundedDisplaySpeed();
            var speedText = speed.ToString("000");
            if (_speedLabel.text != speedText)
                _speedLabel.text = speedText;

            var max = Mathf.Max(1f, SpeedometerState.DialMaxSpeed);
            var warn = speed >= max * 0.85f;
            var targetColor = warn ? SpeedWarnColor : SpeedColor;
            if (_speedLabel.color != targetColor)
                _speedLabel.color = targetColor;

            var unit = SpeedometerConfig.SpeedUnitLabel;
            if (_unitLabel.text != unit)
                _unitLabel.text = unit;
        }

        internal static void Destroy()
        {
            if (_root == null)
                return;

            Object.Destroy(_root);
            _root = null;
            _panelRect = null;
            _speedLabel = null;
            _unitLabel = null;
            _lastScale = float.NaN;
            _lastOffsetX = float.NaN;
            _lastOffsetY = float.NaN;
            _lastScreenWidth = 0;
            _lastVisible = false;
        }

        private static void ApplyLayout()
        {
            if (_panelRect == null)
                return;

            var scale = SpeedometerConfig.HudScale;
            var offsetX = SpeedometerConfig.OffsetX;
            var offsetY = SpeedometerConfig.OffsetY;
            var screenWidth = Screen.width;

            if (Mathf.Approximately(scale, _lastScale)
                && Mathf.Approximately(offsetX, _lastOffsetX)
                && Mathf.Approximately(offsetY, _lastOffsetY)
                && screenWidth == _lastScreenWidth)
                return;

            _lastScale = scale;
            _lastOffsetX = offsetX;
            _lastOffsetY = offsetY;
            _lastScreenWidth = screenWidth;

            _panelRect.localScale = Vector3.one * scale;
            _panelRect.anchoredPosition = new Vector2(-offsetX, offsetY);
            _panelRect.sizeDelta = new Vector2(PanelWidth, PanelHeight);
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
