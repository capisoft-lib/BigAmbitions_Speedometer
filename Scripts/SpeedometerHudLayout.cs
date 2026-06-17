using UnityEngine;



namespace Speedometer

{

    /// <summary>

    /// Strip: horizontally from left-dial center to right-dial center;

    /// vertically from dial bottom to 3/4 dial height.

    /// </summary>

    internal static class SpeedometerHudLayout

    {

        private const float AnalogHudScale = 1f;

        internal const float BottomInset = 8f;

        internal const float StripHeightRatio = 0.75f;

        internal const int DialSize = 240;

        internal const int DialTextureSize = 512;



        internal const int CornerGaugeSize = 112;
        internal const int FuelGaugeBaseWidth = 220;
        internal const int FuelGaugeBaseHeight = 114;
        internal const float FuelGaugeSizeScale = 0.8f;
        internal const float FuelVerticalOffset = -5f;

        internal static int FuelGaugeWidth => Mathf.RoundToInt(FuelGaugeBaseWidth * FuelGaugeSizeScale);
        internal static int FuelGaugeHeight => Mathf.RoundToInt(FuelGaugeBaseHeight * FuelGaugeSizeScale);

        internal const int EngineWarningSize = 44;



        internal static float DialScaled => DialSize * AnalogHudScale;

        internal static float CornerGaugeScaled => CornerGaugeSize * AnalogHudScale;
        internal static float FuelGaugeWidthScaled => FuelGaugeWidth * AnalogHudScale;
        internal static float FuelGaugeHeightScaled => FuelGaugeHeight * AnalogHudScale;

        internal static float EngineWarningScaled => EngineWarningSize * AnalogHudScale;



        internal static float ChromeLightBand => DialScaled * 4f / DialTextureSize;

        internal static float ChromeDarkBand => DialScaled * 8f / DialTextureSize;

        internal static float ChromeEdgeBand => ChromeLightBand + ChromeDarkBand;



        internal static float StripBottomY => BottomInset + ChromeEdgeBand;



        internal static float HalfSpanFromCenter =>

            Screen.width * 0.5f - AnalogEdgeInset - DialScaled * 0.5f;

        private const float AnalogEdgeInset = 400f;



        internal static Vector2 LeftDialPosition => new Vector2(-HalfSpanFromCenter, BottomInset);

        internal static Vector2 RightDialPosition => new Vector2(HalfSpanFromCenter, BottomInset);



        internal static float StripWidth => HalfSpanFromCenter * 2f;

        internal static float StripHeight => DialScaled * StripHeightRatio;

        internal static Vector2 StripPosition => new Vector2(0f, BottomInset);

        internal static Vector2 StripSize => new Vector2(StripWidth, StripHeight);



        /// <summary>Left RPM dial center in screen pixels.</summary>

        internal static float LeftDialCenterScreenX => Screen.width * 0.5f - HalfSpanFromCenter;



        /// <summary>Right speedo dial center in screen pixels.</summary>

        internal static float RightDialCenterScreenX => Screen.width * 0.5f + HalfSpanFromCenter;



        /// <summary>Right edge of the RPM dial circle.</summary>

        internal static float LeftDialRightScreenX => LeftDialCenterScreenX + DialScaled * 0.5f;



        /// <summary>Left edge of the speedometer dial circle.</summary>

        internal static float RightDialLeftScreenX => RightDialCenterScreenX - DialScaled * 0.5f;



        internal static float FuelGaugeScreenBottomY =>
            StripBottomY + FuelVerticalOffset * AnalogHudScale;

        /// <summary>Fuel gauge: left edge flush with RPM dial right edge (pivot bottom-left).</summary>
        internal static Vector2 FuelCornerGaugePosition =>
            new Vector2(LeftDialRightScreenX - Screen.width * 0.5f, FuelGaugeScreenBottomY);

        /// <summary>Engine icon — left of center in the strip pocket.</summary>
        internal static Vector2 EngineWarningPosition
        {
            get
            {
                var zoneLeft = Screen.width * 0.5f;
                var zoneRight = RightDialLeftScreenX;
                var pocketCenter = (zoneLeft + zoneRight) * 0.5f;
                var centerX = pocketCenter - EngineWarningScaled * 0.55f - 14f;

                var zoneTopY = StripBottomY + StripHeight * 0.42f;
                var zoneBottomY = StripBottomY + 6f * AnalogHudScale;
                var centerY = (zoneTopY + zoneBottomY) * 0.5f;

                return new Vector2(centerX - Screen.width * 0.5f, centerY);
            }
        }

        internal const int MileagePanelWidth = 132;
        internal const int MileagePanelHeight = 46;
        internal const int MileageRowHeight = 20;

        /// <summary>Mileage readout to the right of the engine icon.</summary>
        internal static Vector2 MileagePanelPosition
        {
            get
            {
                var engine = EngineWarningPosition;
                var engineCenterX = Screen.width * 0.5f + engine.x;
                var panelCenterX = engineCenterX + EngineWarningScaled * 0.52f + MileagePanelWidth * 0.5f;
                return new Vector2(panelCenterX - Screen.width * 0.5f, engine.y);
            }
        }

    }

}


