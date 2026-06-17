using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class AnalogHudStripBackground
    {
        private const string RootName = "Speedometer_AnalogStripBg_v5";

        private static GameObject _root;
        private static RectTransform _stripRect;
        private static Image _stripImage;
        private static Canvas _targetCanvas;
        private static float _lastScale = float.NaN;
        private static int _lastScreenWidth;
        private static int _lastLightBandPx = -1;
        private static int _lastDarkBandPx = -1;
        private static bool _lastVisible;

        internal static void EnsureCreated()
        {
            if (_root != null)
                return;

            _root = new GameObject(RootName);
            _stripRect = _root.AddComponent<RectTransform>();
            _stripImage = _root.AddComponent<Image>();
            _stripImage.type = Image.Type.Sliced;
            _stripImage.raycastTarget = false;

            TryAttachToVanillaHud();
            ApplyLayout();
            _root.SetActive(false);
            _lastVisible = false;
            ModLog.Info("Analog HUD strip background created.");
        }

        internal static void UpdateDisplay()
        {
            if (_root == null)
                return;

            TryAttachToVanillaHud();
            ApplyLayout();

            var visible = SpeedometerState.IsVisible
                && SpeedometerConfig.IsAnalog
                && _targetCanvas != null;
            if (visible != _lastVisible)
            {
                _lastVisible = visible;
                _root.SetActive(visible);
            }
        }

        internal static void Destroy()
        {
            if (_root == null)
                return;

            Object.Destroy(_root);
            _root = null;
            _stripRect = null;
            _stripImage = null;
            _targetCanvas = null;
            _lastScale = float.NaN;
            _lastScreenWidth = 0;
            _lastLightBandPx = -1;
            _lastDarkBandPx = -1;
            _lastVisible = false;
        }

        private static void TryAttachToVanillaHud()
        {
            var canvas = VanillaHudAnchor.GetItemPanelCanvas(out var insertIndex);
            if (canvas == null)
                return;

            if (_targetCanvas == canvas && _stripRect.parent == canvas.transform)
                return;

            _stripRect.SetParent(canvas.transform, false);
            _stripRect.SetSiblingIndex(Mathf.Max(0, insertIndex));
            _targetCanvas = canvas;
            _lastScale = float.NaN;
            _lastScreenWidth = 0;
            ModLog.Info("Analog HUD strip attached behind vanilla item panel.");
        }

        private static void ApplyLayout()
        {
            if (_stripRect == null || _stripImage == null || _targetCanvas == null)
                return;

            var scale = SpeedometerConfig.HudScale;
            var screenWidth = Screen.width;
            var lightBandPx = Mathf.Max(1, Mathf.RoundToInt(SpeedometerHudLayout.ChromeLightBand));
            var darkBandPx = Mathf.Max(1, Mathf.RoundToInt(SpeedometerHudLayout.ChromeDarkBand));

            if (Mathf.Approximately(scale, _lastScale) &&
                screenWidth == _lastScreenWidth &&
                lightBandPx == _lastLightBandPx &&
                darkBandPx == _lastDarkBandPx)
                return;

            _lastScale = scale;
            _lastScreenWidth = screenWidth;
            _lastLightBandPx = lightBandPx;
            _lastDarkBandPx = darkBandPx;

            _stripImage.sprite = StripTextureFactory.CreateStripSliceSprite(lightBandPx, darkBandPx);
            HudScreenLayout.ApplyScreenRect(_stripRect, _targetCanvas, HudScreenLayout.GetStripScreenRect());
        }
    }
}
