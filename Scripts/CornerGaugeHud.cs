using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class CornerGaugeHud
    {
        // Above vanilla HUD strip, below engine warning (8502) and main dials chrome (8500).
        private const int CanvasSortOrder = 8501;
        private const string FuelRootName = "Speedometer_FuelCornerGauge_v13";
        private const float FuelNeedleWidth = 10f * 0.67f;
        private const float FuelNeedleHeight = 104f * 0.67f;

        private static GaugeView _fuel;

        internal static void EnsureCreated()
        {
            DestroyOrphans();
            _fuel = null;
            _fuel = CreateFuelGauge();
        }

        internal static void UpdateDisplay()
        {
            if (_fuel == null)
                return;

            ApplyLayout(_fuel);

            var showFuel = SpeedometerState.IsVisible
                && SpeedometerConfig.IsAnalog
                && VehicleFuelState.IsAvailable;
            SetVisible(_fuel, showFuel);

            if (!showFuel)
                return;

            UpdateGauge(
                _fuel,
                VehicleFuelState.FillRatio * 100f,
                VehicleFuelState.FillPercent.ToString(),
                "%");
        }

        internal static void Destroy()
        {
            DestroyGauge(ref _fuel);
            DestroyOrphans();
        }

        private static void DestroyOrphans()
        {
            DestroyIfPresent("Speedometer_FuelCornerGauge_v1");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v2");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v3");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v6");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v7");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v8");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v9");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v11");
            DestroyIfPresent("Speedometer_FuelCornerGauge_v10");
            DestroyIfPresent(FuelRootName);
            DestroyIfPresent("Speedometer_ConsumptionCornerGauge_v1");
            DestroyIfPresent("Speedometer_ConsumptionCornerGauge_v3");
        }

        private static void DestroyIfPresent(string name)
        {
            var existing = GameObject.Find(name);
            if (existing != null)
                Object.Destroy(existing);
        }

        private static GaugeView CreateFuelGauge()
        {
            const float maxValue = 100f;
            const float majorStep = 25f;

            var view = new GaugeView
            {
                MaxValue = maxValue,
                MajorStep = majorStep
            };

            view.Root = new GameObject(FuelRootName);
            Object.DontDestroyOnLoad(view.Root);

            var canvas = view.Root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;

            var scaler = view.Root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            var canvasGroup = view.Root.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            view.PanelRect = CreateRect(view.Root.transform, "Panel");
            view.PanelRect.anchorMin = view.PanelRect.anchorMax = new Vector2(0.5f, 0f);
            view.PanelRect.pivot = new Vector2(0f, 0f);

            view.DialImage = CreateImage(
                view.PanelRect,
                "Dial",
                DialTextureFactory.CreateCornerFuelSemiDial(maxValue, majorStep));
            Stretch(view.DialImage.rectTransform, 0f, 0f);

            var needlePivot = CreateRect(view.PanelRect, "NeedlePivot");
            needlePivot.anchorMin = needlePivot.anchorMax =
                new Vector2(DialTextureFactory.FuelSemiPivotXNorm, DialTextureFactory.FuelSemiPivotYNorm);
            needlePivot.pivot = new Vector2(0.5f, 0.5f);
            needlePivot.anchoredPosition = Vector2.zero;
            needlePivot.sizeDelta = Vector2.zero;

            view.NeedleRect = CreateRect(needlePivot, "Needle");
            view.NeedleRect.anchorMin = view.NeedleRect.anchorMax = new Vector2(0.5f, 0.5f);
            view.NeedleRect.pivot = new Vector2(0.5f, 0.1f);
            view.NeedleRect.sizeDelta = new Vector2(FuelNeedleWidth, FuelNeedleHeight);
            view.NeedleRect.anchoredPosition = Vector2.zero;

            var needleImage = view.NeedleRect.gameObject.AddComponent<Image>();
            needleImage.sprite = DialTextureFactory.CreateFuelSemiNeedleSprite();
            needleImage.color = Color.white;
            needleImage.raycastTarget = false;

            var hub = CreateImage(view.PanelRect, "Hub", DialTextureFactory.CreateHubSprite());
            var hubRect = hub.rectTransform;
            hubRect.anchorMin = hubRect.anchorMax =
                new Vector2(DialTextureFactory.FuelSemiPivotXNorm, DialTextureFactory.FuelSemiPivotYNorm);
            hubRect.pivot = new Vector2(0.5f, 0.5f);
            hubRect.sizeDelta = new Vector2(14f, 14f);
            hubRect.anchoredPosition = Vector2.zero;

            var titleGo = CreateRect(view.PanelRect, "FuelLabel");
            titleGo.anchorMin = new Vector2(0.14f, 0.20f);
            titleGo.anchorMax = new Vector2(0.44f, 0.30f);
            titleGo.offsetMin = Vector2.zero;
            titleGo.offsetMax = Vector2.zero;
            view.TitleLabel = titleGo.gameObject.AddComponent<TextMeshProUGUI>();
            view.TitleLabel.text = "fuel";
            view.TitleLabel.fontSize = 8f;
            view.TitleLabel.fontStyle = FontStyles.Bold;
            view.TitleLabel.alignment = TextAlignmentOptions.Center;
            view.TitleLabel.color = new Color(0.82f, 0.85f, 0.90f, 0.95f);
            view.TitleLabel.raycastTarget = false;

            var valueGo = CreateRect(view.PanelRect, "Value");
            valueGo.anchorMin = new Vector2(0.38f, 0.30f);
            valueGo.anchorMax = new Vector2(0.72f, 0.56f);
            valueGo.offsetMin = Vector2.zero;
            valueGo.offsetMax = Vector2.zero;
            view.ValueLabel = valueGo.gameObject.AddComponent<TextMeshProUGUI>();
            view.ValueLabel.fontSize = 13f;
            view.ValueLabel.fontStyle = FontStyles.Bold;
            view.ValueLabel.alignment = TextAlignmentOptions.Center;
            view.ValueLabel.color = Color.white;
            view.ValueLabel.raycastTarget = false;

            var unitGo = CreateRect(view.PanelRect, "Unit");
            unitGo.anchorMin = new Vector2(0.38f, 0.14f);
            unitGo.anchorMax = new Vector2(0.72f, 0.30f);
            unitGo.offsetMin = Vector2.zero;
            unitGo.offsetMax = Vector2.zero;
            view.UnitLabel = unitGo.gameObject.AddComponent<TextMeshProUGUI>();
            view.UnitLabel.text = "%";
            view.UnitLabel.fontSize = 7f;
            view.UnitLabel.alignment = TextAlignmentOptions.Center;
            view.UnitLabel.color = new Color(0.72f, 0.75f, 0.80f, 0.9f);
            view.UnitLabel.raycastTarget = false;

            ApplyLayout(view);
            view.Root.SetActive(false);
            return view;
        }

        private static void UpdateGauge(GaugeView view, float value, string valueText, string unitText)
        {
            var angle = CornerQuarterDialAngles.FuelSemiNeedleZ(value, view.MaxValue);
            view.NeedleRect.localRotation = Quaternion.Euler(0f, 0f, angle);

            if (view.ValueLabel.text != valueText)
                view.ValueLabel.text = valueText;
            if (view.UnitLabel.text != unitText)
                view.UnitLabel.text = unitText;
        }

        private static void ApplyLayout(GaugeView view)
        {
            if (view?.PanelRect == null)
                return;

            var scale = SpeedometerConfig.HudScale;
            var screenWidth = Screen.width;
            if (Mathf.Approximately(scale, view.LastScale) && screenWidth == view.LastScreenWidth)
                return;

            view.LastScale = scale;
            view.LastScreenWidth = screenWidth;
            view.PanelRect.localScale = Vector3.one * scale;
            view.PanelRect.sizeDelta = new Vector2(SpeedometerHudLayout.FuelGaugeWidth, SpeedometerHudLayout.FuelGaugeHeight);
            view.PanelRect.anchoredPosition = SpeedometerHudLayout.FuelCornerGaugePosition;
        }

        private static void SetVisible(GaugeView view, bool visible)
        {
            if (view.LastVisible == visible)
                return;

            view.LastVisible = visible;
            view.Root.SetActive(visible);
            if (visible)
                ApplyLayout(view);
        }

        private static void DestroyGauge(ref GaugeView view)
        {
            if (view?.Root == null)
            {
                view = null;
                return;
            }

            Object.Destroy(view.Root);
            view = null;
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

        private sealed class GaugeView
        {
            internal GameObject Root;
            internal RectTransform PanelRect;
            internal RectTransform NeedleRect;
            internal Image DialImage;
            internal TextMeshProUGUI TitleLabel;
            internal TextMeshProUGUI ValueLabel;
            internal TextMeshProUGUI UnitLabel;
            internal float MaxValue;
            internal float MajorStep;
            internal float LastScale = float.NaN;
            internal int LastScreenWidth;
            internal bool LastVisible;
        }
    }
}
