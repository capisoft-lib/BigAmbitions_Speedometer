using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Speedometer
{
    internal static class DialScaleLabels
    {
        private const float LabelRadiusRatio = 0.54f;

        private static RectTransform _container;
        private static readonly List<TextMeshProUGUI> _labels = new List<TextMeshProUGUI>();
        private static float _lastMaxSpeed = float.NaN;
        private static float _lastDialSize;

        internal static void Ensure(RectTransform panel, float dialSize)
        {
            if (_container == null)
            {
                var go = new GameObject("ScaleLabels");
                go.transform.SetParent(panel, false);
                _container = go.AddComponent<RectTransform>();
                _container.anchorMin = _container.anchorMax = new Vector2(0.5f, 0.5f);
                _container.pivot = new Vector2(0.5f, 0.5f);
                _container.sizeDelta = Vector2.zero;
                _container.anchoredPosition = Vector2.zero;
            }

            RebuildIfNeeded(dialSize);
        }

        internal static void RebuildIfNeeded(float dialSize)
        {
            var max = SpeedometerState.DialMaxSpeed;
            if (Mathf.Approximately(max, _lastMaxSpeed) && Mathf.Approximately(dialSize, _lastDialSize))
                return;

            _lastMaxSpeed = max;
            _lastDialSize = dialSize;
            Clear();

            var majorStep = DialTextureFactory.PickMajorStep(max);
            var labelRadius = dialSize * 0.5f * LabelRadiusRatio;
            var count = Mathf.CeilToInt(max / majorStep);

            for (var i = 0; i <= count; i++)
            {
                var speed = i * majorStep;
                if (speed > max + 0.01f)
                    break;

                var label = CreateLabel(speed);
                var dir = DialAngles.DirectionOnDial(speed, max);
                label.rectTransform.anchoredPosition = dir * labelRadius;
            }
        }

        internal static void Destroy()
        {
            Clear();
            if (_container != null)
            {
                Object.Destroy(_container.gameObject);
                _container = null;
            }

            _lastMaxSpeed = float.NaN;
            _lastDialSize = float.NaN;
        }

        private static TextMeshProUGUI CreateLabel(float speed)
        {
            var go = new GameObject("Label_" + Mathf.RoundToInt(speed));
            go.transform.SetParent(_container, false);

            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(36f, 18f);

            var label = go.AddComponent<TextMeshProUGUI>();
            label.text = Mathf.RoundToInt(speed).ToString();
            label.fontSize = 13f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.color = speed >= SpeedometerState.DialMaxSpeed * 0.75f - 0.01f
                ? new Color(1f, 0.55f, 0.50f, 1f)
                : Color.white;
            label.raycastTarget = false;

            _labels.Add(label);
            return label;
        }

        private static void Clear()
        {
            foreach (var label in _labels)
            {
                if (label != null)
                    Object.Destroy(label.gameObject);
            }

            _labels.Clear();
        }
    }
}
