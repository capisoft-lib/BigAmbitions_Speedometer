using UnityEngine;

namespace Speedometer
{
    internal static class HudScreenLayout
    {
        /// <summary>
        /// Maps a screen-space rect (bottom-left origin) onto a canvas-local RectTransform.
        /// Uses the same pixel coordinates as the overlay dials.
        /// </summary>
        internal static void ApplyScreenRect(RectTransform target, Canvas canvas, Rect screenRect)
        {
            var canvasRect = canvas.transform as RectTransform;
            var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            var screenBottomLeft = new Vector2(screenRect.xMin, screenRect.yMin);
            var screenTopRight = new Vector2(screenRect.xMax, screenRect.yMax);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenBottomLeft, cam, out var localBottomLeft);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenTopRight, cam, out var localTopRight);

            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f);
            target.pivot = new Vector2(0.5f, 0f);
            target.sizeDelta = new Vector2(
                Mathf.Abs(localTopRight.x - localBottomLeft.x),
                Mathf.Abs(localTopRight.y - localBottomLeft.y));
            target.anchoredPosition = new Vector2(
                (localBottomLeft.x + localTopRight.x) * 0.5f,
                localBottomLeft.y);
        }

        internal static void ApplyScreenRectBottomLeft(RectTransform target, Canvas canvas, Rect screenRect)
        {
            var canvasRect = canvas.transform as RectTransform;
            var cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

            var screenBottomLeft = new Vector2(screenRect.xMin, screenRect.yMin);
            var screenTopRight = new Vector2(screenRect.xMax, screenRect.yMax);

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenBottomLeft, cam, out var localBottomLeft);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenTopRight, cam, out var localTopRight);

            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f);
            target.pivot = Vector2.zero;
            target.sizeDelta = new Vector2(
                Mathf.Abs(localTopRight.x - localBottomLeft.x),
                Mathf.Abs(localTopRight.y - localBottomLeft.y));
            target.anchoredPosition = localBottomLeft;
        }

        internal static Rect GetFuelGaugeScreenRect()
        {
            var left = SpeedometerHudLayout.LeftDialRightScreenX;
            var bottom = SpeedometerHudLayout.FuelGaugeScreenBottomY;
            var width = SpeedometerHudLayout.FuelGaugeWidthScaled;
            var height = SpeedometerHudLayout.FuelGaugeHeightScaled;
            return Rect.MinMaxRect(left, bottom, left + width, bottom + height);
        }

        internal static Rect GetStripScreenRect()
        {
            var halfWidth = SpeedometerHudLayout.HalfSpanFromCenter;
            var bottom = SpeedometerHudLayout.StripBottomY;
            var top = bottom + SpeedometerHudLayout.StripHeight;
            var centerX = Screen.width * 0.5f;

            return Rect.MinMaxRect(centerX - halfWidth, bottom, centerX + halfWidth, top);
        }
    }
}
