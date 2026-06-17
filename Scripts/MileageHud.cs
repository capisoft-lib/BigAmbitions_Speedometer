using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Speedometer
{
    internal static class MileageHud
    {
        private const int CanvasSortOrder = 8502;
        private const string RootName = "Speedometer_MileageHud_v2";
        private const float ResetButtonSize = 18f;
        private const float RowGap = 4f;

        private static GameObject _root;
        private static RectTransform _panelRect;
        private static TextMeshProUGUI _totalLabel;
        private static TextMeshProUGUI _tripLabel;
        private static Button _resetButton;
        private static int _lastScreenWidth;
        private static bool _lastVisible;
        private static string _lastVehicleId;
        private static string _lastTotalText;
        private static string _lastTripText;

        internal static void EnsureCreated()
        {
            DestroyIfPresent("Speedometer_MileageHud_v1");
            if (_root != null)
                return;

            _root = new GameObject(RootName);
            Object.DontDestroyOnLoad(_root);

            var canvas = _root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = CanvasSortOrder;

            var scaler = _root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.scaleFactor = 1f;

            _root.AddComponent<GraphicRaycaster>();

            _panelRect = CreateRect(_root.transform, "Panel");
            _panelRect.anchorMin = _panelRect.anchorMax = new Vector2(0.5f, 0f);
            _panelRect.pivot = new Vector2(0.5f, 0.5f);
            _panelRect.sizeDelta = new Vector2(
                SpeedometerHudLayout.MileagePanelWidth,
                SpeedometerHudLayout.MileagePanelHeight);

            var rowHeight = SpeedometerHudLayout.MileageRowHeight;
            CreateRowFrame(_panelRect, "TotalRow", rowHeight, RowGap * 0.5f + rowHeight, out _totalLabel);

            var tripRow = CreateRect(_panelRect, "TripRow");
            tripRow.anchorMin = new Vector2(0f, 0f);
            tripRow.anchorMax = new Vector2(1f, 0f);
            tripRow.pivot = new Vector2(0.5f, 0f);
            tripRow.sizeDelta = new Vector2(0f, rowHeight);
            tripRow.anchoredPosition = new Vector2(0f, RowGap * 0.5f);

            var tripFrameWidth = SpeedometerHudLayout.MileagePanelWidth - ResetButtonSize - 4f;
            CreateFrameBackground(tripRow, "Frame", tripFrameWidth, rowHeight);
            _tripLabel = CreateFrameLabel(tripRow, "Value", tripFrameWidth, rowHeight);

            var buttonGo = CreateRect(tripRow, "Reset");
            var buttonRect = buttonGo;
            buttonRect.anchorMin = new Vector2(1f, 0.5f);
            buttonRect.anchorMax = new Vector2(1f, 0.5f);
            buttonRect.pivot = new Vector2(1f, 0.5f);
            buttonRect.sizeDelta = new Vector2(ResetButtonSize, ResetButtonSize);
            buttonRect.anchoredPosition = Vector2.zero;

            var buttonImage = buttonGo.gameObject.AddComponent<Image>();
            buttonImage.sprite = EngineIconFactory.CreateEngineButtonPlate();
            buttonImage.color = new Color(0.12f, 0.14f, 0.18f, 0.92f);
            _resetButton = buttonGo.gameObject.AddComponent<Button>();
            _resetButton.targetGraphic = buttonImage;
            _resetButton.onClick.AddListener(OnResetTripClicked);

            var resetLabelGo = CreateRect(buttonGo, "Label");
            Stretch(resetLabelGo, 0f, 0f);
            var resetLabel = resetLabelGo.gameObject.AddComponent<TextMeshProUGUI>();
            resetLabel.text = "R";
            resetLabel.fontSize = 11f;
            resetLabel.fontStyle = FontStyles.Bold;
            resetLabel.alignment = TextAlignmentOptions.Center;
            resetLabel.color = new Color(0.82f, 0.88f, 0.95f, 1f);
            resetLabel.raycastTarget = false;

            ApplyLayout();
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
                && !string.IsNullOrEmpty(VehicleMileageTracker.ActiveVehicleId);
            if (visible != _lastVisible)
            {
                _lastVisible = visible;
                _root.SetActive(visible);
            }

            if (!visible)
                return;

            var vehicleId = VehicleMileageTracker.ActiveVehicleId;
            if (vehicleId != _lastVehicleId)
            {
                _lastVehicleId = vehicleId;
                _lastTotalText = null;
                _lastTripText = null;
            }

            var totalText = FormatDistanceKm(VehicleMileageStore.GetTotalKm(vehicleId));
            var tripText = FormatDistanceKm(VehicleMileageStore.GetTripKm(vehicleId));

            if (totalText != _lastTotalText)
            {
                _lastTotalText = totalText;
                _totalLabel.text = totalText;
            }

            if (tripText != _lastTripText)
            {
                _lastTripText = tripText;
                _tripLabel.text = tripText;
            }
        }

        internal static void Destroy()
        {
            if (_resetButton != null)
                _resetButton.onClick.RemoveListener(OnResetTripClicked);

            if (_root != null)
                Object.Destroy(_root);

            _root = null;
            _panelRect = null;
            _totalLabel = null;
            _tripLabel = null;
            _resetButton = null;
            _lastScreenWidth = 0;
            _lastVisible = false;
            _lastVehicleId = null;
            _lastTotalText = null;
            _lastTripText = null;
            DestroyIfPresent(RootName);
            DestroyIfPresent("Speedometer_MileageHud_v1");
        }

        private static void OnResetTripClicked()
        {
            var vehicleId = VehicleMileageTracker.ActiveVehicleId;
            if (string.IsNullOrEmpty(vehicleId))
                return;

            VehicleMileageStore.ResetTrip(vehicleId);
            _lastTripText = null;
        }

        internal static string FormatDistanceKm(float km)
        {
            km = Mathf.Max(0f, km);
            var clamped = Mathf.Min(km, 999.9f);
            var tenths = Mathf.FloorToInt(clamped * 10f + 0.0001f);
            var whole = tenths / 10;
            var frac = tenths % 10;
            return whole.ToString("000") + "." + frac + " km";
        }

        private static RectTransform CreateRowFrame(
            RectTransform parent,
            string name,
            float height,
            float bottomOffset,
            out TextMeshProUGUI label)
        {
            var row = CreateRect(parent, name);
            row.anchorMin = new Vector2(0f, 0f);
            row.anchorMax = new Vector2(1f, 0f);
            row.pivot = new Vector2(0.5f, 0f);
            row.sizeDelta = new Vector2(0f, height);
            row.anchoredPosition = new Vector2(0f, bottomOffset);

            var width = SpeedometerHudLayout.MileagePanelWidth;
            CreateFrameBackground(row, "Frame", width, height);
            label = CreateFrameLabel(row, "Value", width, height);
            return row;
        }

        private static void CreateFrameBackground(RectTransform parent, string name, float width, float height)
        {
            var frameGo = CreateRect(parent, name);
            frameGo.anchorMin = new Vector2(0f, 0.5f);
            frameGo.anchorMax = new Vector2(0f, 0.5f);
            frameGo.pivot = new Vector2(0f, 0.5f);
            frameGo.sizeDelta = new Vector2(width, height);
            frameGo.anchoredPosition = Vector2.zero;

            var image = frameGo.gameObject.AddComponent<Image>();
            image.sprite = PanelTextureFactory.CreateMileageFrameSprite();
            image.type = Image.Type.Simple;
            image.color = Color.white;
            image.raycastTarget = false;
        }

        private static TextMeshProUGUI CreateFrameLabel(RectTransform parent, string name, float width, float height)
        {
            var labelGo = CreateRect(parent, name);
            labelGo.anchorMin = new Vector2(0f, 0.5f);
            labelGo.anchorMax = new Vector2(0f, 0.5f);
            labelGo.pivot = new Vector2(0f, 0.5f);
            labelGo.sizeDelta = new Vector2(width, height - 4f);
            labelGo.anchoredPosition = new Vector2(0f, 0f);

            var label = labelGo.gameObject.AddComponent<TextMeshProUGUI>();
            label.fontSize = 11f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = new Color(0.92f, 0.94f, 0.97f, 1f);
            label.raycastTarget = false;
            label.enableWordWrapping = false;
            label.characterSpacing = 1f;
            return label;
        }

        private static void ApplyLayout()
        {
            if (_panelRect == null)
                return;

            var screenWidth = Screen.width;
            if (screenWidth == _lastScreenWidth)
                return;

            _lastScreenWidth = screenWidth;
            _panelRect.localScale = Vector3.one;
            _panelRect.anchoredPosition = SpeedometerHudLayout.MileagePanelPosition;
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

        private static void Stretch(RectTransform rect, float padX, float padY)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padX, padY);
            rect.offsetMax = new Vector2(-padX, -padY);
        }
    }
}
