using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class EngineWarningHud
    {
        private const int CanvasSortOrder = 8502;
        private const string RootName = "Speedometer_EngineWarning_v7";
        private const float IconInset = 6f;
        private const float RedBlinkHz = 1.25f;
        private const float RedBlinkOffAlpha = 0.12f;

        private static GameObject _root;
        private static RectTransform _panelRect;
        private static Image _backgroundImage;
        private static Image _iconImage;
        private static float _lastScale = float.NaN;
        private static int _lastScreenWidth;
        private static EngineWarningLevel _lastLevel = (EngineWarningLevel)(-1);
        private static bool _lastVisible;

        internal static void EnsureCreated()
        {
            DestroyIfPresent(RootName);
            DestroyIfPresent("Speedometer_EngineWarning_v3");
            DestroyIfPresent("Speedometer_EngineWarning_v2");
            DestroyIfPresent("Speedometer_EngineWarning_v1");

            _root = new GameObject(RootName);
            Object.DontDestroyOnLoad(_root);

            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;

            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            var canvasGroup = _root.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            _panelRect = CreateRect(_root.transform, "Panel");
            _panelRect.anchorMin = _panelRect.anchorMax = new Vector2(0.5f, 0f);
            _panelRect.pivot = new Vector2(0.5f, 0.5f);
            _panelRect.sizeDelta = new Vector2(SpeedometerHudLayout.EngineWarningSize, SpeedometerHudLayout.EngineWarningSize);

            _backgroundImage = CreateImage(_panelRect, "Background", EngineIconFactory.CreateEngineButtonPlate());
            Stretch(_backgroundImage.rectTransform, 0f, 0f);
            _backgroundImage.color = Color.white;

            var iconRect = CreateRect(_panelRect, "Icon");
            Stretch(iconRect, IconInset, IconInset);
            _iconImage = iconRect.gameObject.AddComponent<Image>();
            _iconImage.sprite = EngineIconFactory.CreateEngineIcon();
            _iconImage.type = Image.Type.Simple;
            _iconImage.preserveAspect = true;
            _iconImage.raycastTarget = false;
            _iconImage.transform.SetAsLastSibling();

            ApplyLayout();
            ApplyIconVisual(EngineWarningLevel.Normal);
            _root.SetActive(false);
            _lastVisible = false;
        }

        internal static void UpdateDisplay()
        {
            if (_root == null)
                return;

            ApplyLayout();

            var visible = SpeedometerState.IsVisible
                && SpeedometerConfig.IsAnalog
                && VehicleConditionState.IsAvailable;
            if (visible != _lastVisible)
            {
                _lastVisible = visible;
                _root.SetActive(visible);
            }

            if (!visible)
                return;

            var level = VehicleConditionState.GetWarningLevel();
            ApplyIconVisual(level);
            if (level != _lastLevel)
                _lastLevel = level;
        }

        internal static void Destroy()
        {
            if (_root != null)
            {
                Object.Destroy(_root);
                _root = null;
            }

            _panelRect = null;
            _backgroundImage = null;
            _iconImage = null;
            _lastScale = float.NaN;
            _lastScreenWidth = 0;
            _lastLevel = (EngineWarningLevel)(-1);
            _lastVisible = false;
            DestroyIfPresent(RootName);
            DestroyIfPresent("Speedometer_EngineWarning_v3");
            DestroyIfPresent("Speedometer_EngineWarning_v2");
            DestroyIfPresent("Speedometer_EngineWarning_v1");
        }

        private static void ApplyLayout()
        {
            if (_panelRect == null)
                return;

            var scale = 1f;
            var screenWidth = Screen.width;
            if (Mathf.Approximately(scale, _lastScale) && screenWidth == _lastScreenWidth)
                return;

            _lastScale = scale;
            _lastScreenWidth = screenWidth;
            _panelRect.localScale = Vector3.one * scale;
            _panelRect.sizeDelta = new Vector2(SpeedometerHudLayout.EngineWarningSize, SpeedometerHudLayout.EngineWarningSize);
            _panelRect.anchoredPosition = SpeedometerHudLayout.EngineWarningPosition;
        }

        private static void ApplyIconVisual(EngineWarningLevel level)
        {
            if (_iconImage == null)
                return;

            var color = level switch
            {
                EngineWarningLevel.Red => EngineIconFactory.RedIconColor,
                EngineWarningLevel.Orange => EngineIconFactory.OrangeIconColor,
                _ => EngineIconFactory.NormalIconColor
            };

            if (level == EngineWarningLevel.Red)
            {
                var on = Mathf.FloorToInt(Time.unscaledTime * RedBlinkHz) % 2 == 0;
                color.a = on ? 1f : RedBlinkOffAlpha;
            }

            _iconImage.color = color;
        }

        private static void DestroyIfPresent(string name)
        {
            var existing = GameObject.Find(name);
            if (existing != null)
                Object.Destroy(existing);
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
