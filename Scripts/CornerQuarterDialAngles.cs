using UnityEngine;

namespace Speedometer
{
    internal static class CornerQuarterDialAngles
    {
        internal static float ValueToNeedleZ(float value, float maxValue, CornerQuarterDialSide side)
        {
            var t = Mathf.Clamp01(value / Mathf.Max(0.001f, maxValue));
            return side == CornerQuarterDialSide.BottomLeft
                ? Mathf.Lerp(0f, 90f, t)
                : Mathf.Lerp(180f, 90f, t);
        }

        /// <summary>Fuel semicircle: 0% at east, 100% at north (Unity Z for radial needle).</summary>
        internal static float FuelSemiNeedleZ(float value, float maxValue)
        {
            var t = Mathf.Clamp01(value / Mathf.Max(0.001f, maxValue));
            return Mathf.Lerp(-90f, 0f, t);
        }
    }
}
