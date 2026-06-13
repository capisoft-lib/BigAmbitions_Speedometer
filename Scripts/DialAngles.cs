using UnityEngine;

namespace Speedometer
{
    /// <summary>
    /// 0 speed at ~7:30, max at ~4:30, 270° clockwise arc through 12 o'clock.
    /// </summary>
    internal static class DialAngles
    {
        private const float StartClockwiseFrom12 = 225f;
        private const float ArcClockwise = 270f;

        internal static float SpeedToUnityNeedleZ(float speedKmh, float maxSpeedKmh)
        {
            var clockwise = ClockwiseFrom12(speedKmh, maxSpeedKmh);
            return -clockwise;
        }

        internal static float SpeedToTextureAngleRad(float speedKmh, float maxSpeedKmh)
        {
            var clockwise = ClockwiseFrom12(speedKmh, maxSpeedKmh);
            return (90f - clockwise) * Mathf.Deg2Rad;
        }

        internal static Vector2 DirectionOnDial(float speedKmh, float maxSpeedKmh)
        {
            var angleRad = SpeedToTextureAngleRad(speedKmh, maxSpeedKmh);
            return new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
        }

        private static float ClockwiseFrom12(float speedKmh, float maxSpeedKmh)
        {
            var t = Mathf.Clamp01(speedKmh / Mathf.Max(1f, maxSpeedKmh));
            var clockwise = StartClockwiseFrom12 + ArcClockwise * t;
            if (clockwise >= 360f)
                clockwise -= 360f;
            return clockwise;
        }
    }
}
